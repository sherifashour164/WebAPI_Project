using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.PatientDtos;
using WebAPI_Project.Entities;
using WebAPI_Project.Filters;
using WebAPI_Project.Results;

namespace WebAPI_Project.Controllers
{
    /// <summary>
    /// CRUD endpoints for patients.
    /// </summary>
    /// <remarks>
    /// Every action returns JSON. Failures are either a validation problem, a not-found result or
    /// a problem-details payload produced by the exception handling filter.
    /// </remarks>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    [ServiceFilter(typeof(ExceptionHandlingFilter))]
    public class PatientsController(ApplicationDbContext dbContext, ILogger<PatientsController> logger, IMapper mapper) : ControllerBase
    {
        /// <summary>
        /// Returns a page of patients, optionally filtered by name.
        /// </summary>
        /// <param name="pageNumber">One-based page number. Defaults to 1.</param>
        /// <param name="pageSize">Records per page. Clamped to 20 by <see cref="PaginatedList{T}"/>.</param>
        /// <param name="searchTerm">Optional text matched against the patient's name.</param>
        /// <returns>A paginated list wrapped in a result envelope.</returns>
        /// <response code="200">The page was returned, possibly empty.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetAllPatients")]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        [ProducesResponseType(typeof(GenericResult<PaginatedList<GetPatientResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllPatients(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null)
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

        /// <summary>
        /// Retrieves a patient by its identifier.
        /// </summary>
        /// <param name="id">The identifier of the patient to retrieve.</param>
        /// <returns>The patient, or a message describing why it was not found.</returns>
        /// <response code="200">The patient was found.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="404">No patient exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetById")]
        [ServiceFilter(typeof(ActionTimingFilter))]
        [ProducesResponseType(typeof(GetPatientResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromQuery, BindRequired] int id)
        {
            var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == id);

            if (patient is null)
            {
                logger.LogWarning("Patient with ID = {Id} is not found.", id);
                return NotFound($"Patient with ID = {id} is not found.");
            }

            return Ok(mapper.Map<GetPatientResponse>(patient));
        }

        /// <summary>
        /// Creates a patient.
        /// </summary>
        /// <param name="request">The patient to create.</param>
        /// <returns>201 when the patient was stored.</returns>
        /// <response code="201">The patient was created.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreatePatientRequest request)
        {
            var patient = mapper.Map<Patient>(request);

            await dbContext.Patients.AddAsync(patient);
            await dbContext.SaveChangesAsync();

            return Created();
        }

        /// <summary>
        /// Updates an existing patient's name and date of birth.
        /// </summary>
        /// <param name="request">The patient to update, including its identifier.</param>
        /// <returns>200 when the patient was updated.</returns>
        /// <response code="200">The patient was updated.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        /// <response code="404">No patient exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] UpdatePatientRequest request)
        {
            var patient = await dbContext.Patients.FirstOrDefaultAsync(p => p.Id == request.Id);

            if (patient is null)
                return NotFound();

            patient.Name = request.Name;
            patient.DateOfBirth = request.DateOfBirth;

            await dbContext.SaveChangesAsync();

            return Ok("Patient Updated Successfully!");
        }

        /// <summary>
        /// Soft-deletes a patient. The row stays in the database and the global query filter hides it.
        /// </summary>
        /// <param name="id">The identifier of the patient to delete.</param>
        /// <returns>200 when the patient was marked as deleted.</returns>
        /// <response code="200">The patient was soft-deleted.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="404">No patient exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery, BindRequired] int id)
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
