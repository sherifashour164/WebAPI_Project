using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.PatientDtos;
using WebAPI_Project.Entities;
using WebAPI_Project.Results;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController(ApplicationDbContext dbContext, ILogger<PatientsController> logger, IMapper mapper) : ControllerBase
    {
        // CRUD (Create, Get All, Get By ID, Update, Delete)

        [HttpGet("GetAllPatients")]
        public async Task<IActionResult> GetAllPatients(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = dbContext.Patients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(p => p.Name.Contains(searchTerm));

            var totalCount = await query.CountAsync();

            var paginatedList = new PaginatedList<GetPatientResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize, // clamped to the max page size by PaginatedList
                TotalRecords = totalCount
            };
            paginatedList.TotalPage = (int)Math.Ceiling(totalCount / (double)paginatedList.PageSize);

            var items = await query
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * paginatedList.PageSize)
                .Take(paginatedList.PageSize)
                .ToListAsync();

            logger.LogInformation("Get All Patients endpoint: returned {Count} of {Total} records", items.Count, totalCount);

            paginatedList.Data = mapper.Map<List<GetPatientResponse>>(items);

            return Ok(GenericResult<PaginatedList<GetPatientResponse>>.Success(paginatedList));
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);

            if (patient is null)
            {
                logger.LogWarning("Patient with ID = {Id} is not found.", id);
                return NotFound($"Patient with ID = {id} is not found.");
            }

            return Ok(mapper.Map<GetPatientResponse>(patient));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePatientRequest request)
        {
            var patient = mapper.Map<Patient>(request);

            await dbContext.Patients.AddAsync(patient);
            await dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdatePatientRequest request)
        {
            var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == request.Id);

            if (patient is null)
                return NotFound();

            patient.Name = request.Name;
            patient.DateOfBirth = request.DateOfBirth;

            await dbContext.SaveChangesAsync();

            return Ok("Patient Updated Successfully!");
        }

        // Soft delete: the row stays in the database, the global query filter hides it
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);

            if (patient is null)
                return NotFound();

            patient.IsDeleted = true;
            await dbContext.SaveChangesAsync();

            return Ok("Patient Deleted Successfully!");
        }
    }
}
