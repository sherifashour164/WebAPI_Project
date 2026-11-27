using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.DoctorDtos;
using WebAPI_Project.Entities;
using WebAPI_Project.Results;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController(ApplicationDbContext dbContext, ILogger<DoctorsController> logger, IMapper mapper) : ControllerBase
    {
        // CRUD (Create, Get All, Get By ID, Update, Delete)

        [HttpGet("GetAllDoctors")]
        public async Task<IActionResult> GetAllDoctors(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = dbContext.Doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(d => d.Name.Contains(searchTerm));

            var totalCount = await query.CountAsync();

            var paginatedList = new PaginatedList<GetDoctorResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize, // clamped to the max page size by PaginatedList
                TotalRecords = totalCount
            };
            paginatedList.TotalPage = (int)Math.Ceiling(totalCount / (double)paginatedList.PageSize);

            var items = await query
                .OrderBy(d => d.Id)
                .Skip((pageNumber - 1) * paginatedList.PageSize)
                .Take(paginatedList.PageSize)
                .ToListAsync();

            logger.LogInformation("Get All Doctors endpoint: returned {Count} of {Total} records", items.Count, totalCount);

            paginatedList.Data = mapper.Map<List<GetDoctorResponse>>(items);

            return Ok(GenericResult<PaginatedList<GetDoctorResponse>>.Success(paginatedList));
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == id);

            if (doctor is null)
            {
                logger.LogWarning("Doctor with ID = {Id} is not found.", id);
                return NotFound($"Doctor with ID = {id} is not found.");
            }

            return Ok(mapper.Map<GetDoctorResponse>(doctor));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorRequest request)
        {
            var doctor = mapper.Map<Doctor>(request);

            await dbContext.Doctors.AddAsync(doctor);
            await dbContext.SaveChangesAsync();

            return Created();
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateDoctorRequest request)
        {
            var doctor = await dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == request.Id);

            if (doctor is null)
                return NotFound();

            doctor.Name = request.Name;
            doctor.Specialization = request.Specialization;

            await dbContext.SaveChangesAsync();

            return Ok("Doctor Updated Successfully!");
        }

        // Soft delete: the row stays in the database, the global query filter hides it
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == id);

            if (doctor is null)
                return NotFound();

            doctor.IsDeleted = true;
            await dbContext.SaveChangesAsync();

            return Ok("Doctor Deleted Successfully!");
        }
    }
}
