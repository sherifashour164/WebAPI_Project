using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using WebAPI_Project.Data;
using WebAPI_Project.Dtos.DoctorDtos;
using WebAPI_Project.Entities;
using WebAPI_Project.Filters;
using WebAPI_Project.Results;
using WebAPI_Project.Services;

namespace WebAPI_Project.Controllers
{
    /// <summary>
    /// CRUD endpoints for doctors.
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
    public class DoctorsController(ApplicationDbContext dbContext, IDoctorService service, ILogger<DoctorsController> logger, IMapper mapper) : ControllerBase
    {
        /// <summary>
        /// Returns a page of doctors, optionally filtered by name.
        /// </summary>
        /// <param name="pageNumber">One-based page number. Defaults to 1.</param>
        /// <param name="pageSize">Records per page. Clamped to 20 by <see cref="PaginatedList{T}"/>.</param>
        /// <param name="searchTerm">Optional text matched against the doctor's name.</param>
        /// <returns>A paginated list wrapped in a result envelope.</returns>
        /// <response code="200">The page was returned, possibly empty.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetAllDoctors")]
        [ServiceFilter(typeof(ActionExecutionLoggingFilter))]
        [ProducesResponseType(typeof(GenericResult<PaginatedList<GetDoctorResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllDoctors(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null)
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

        /// <summary>
        /// Retrieves a doctor by its identifier, through the service layer.
        /// </summary>
        /// <param name="id">The identifier of the doctor to retrieve.</param>
        /// <returns>The doctor wrapped in a result envelope, or the same envelope carrying the error.</returns>
        /// <response code="200">The doctor was found.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="404">No doctor exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpGet("GetById")]
        [ServiceFilter(typeof(ActionTimingFilter))]
        [ProducesResponseType(typeof(GenericResult<GetDoctorResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(GenericResult<GetDoctorResponse>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromQuery, BindRequired] int id)
        {
            var result = await service.GetByIdAsync(id);

            if (result.IsFailure)
                logger.LogWarning("{Error}", result.Error);

            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// Creates a doctor.
        /// </summary>
        /// <param name="request">The doctor to create.</param>
        /// <returns>201 when the doctor was stored.</returns>
        /// <response code="201">The doctor was created.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateDoctorRequest request)
        {
            var doctor = mapper.Map<Doctor>(request);

            await dbContext.Doctors.AddAsync(doctor);
            await dbContext.SaveChangesAsync();

            return Created();
        }

        /// <summary>
        /// Updates an existing doctor's name and specialization.
        /// </summary>
        /// <param name="request">The doctor to update, including its identifier.</param>
        /// <returns>200 when the doctor was updated.</returns>
        /// <response code="200">The doctor was updated.</response>
        /// <response code="400">The request body is missing or invalid.</response>
        /// <response code="404">No doctor exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] UpdateDoctorRequest request)
        {
            var doctor = await dbContext.Doctors.FirstOrDefaultAsync(d => d.Id == request.Id);

            if (doctor is null)
                return NotFound();

            doctor.Name = request.Name;
            doctor.Specialization = request.Specialization;

            await dbContext.SaveChangesAsync();

            return Ok("Doctor Updated Successfully!");
        }

        /// <summary>
        /// Soft-deletes a doctor. The row stays in the database and the global query filter hides it.
        /// </summary>
        /// <param name="id">The identifier of the doctor to delete.</param>
        /// <returns>200 when the doctor was marked as deleted.</returns>
        /// <response code="200">The doctor was soft-deleted.</response>
        /// <response code="400">The identifier is missing or invalid.</response>
        /// <response code="404">No doctor exists with the specified identifier.</response>
        /// <response code="500">An unexpected server error occurred.</response>
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery, BindRequired] int id)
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
