using WebAPI_Project.Dtos.DoctorDtos;
using WebAPI_Project.Entities;
using WebAPI_Project.Results;

namespace WebAPI_Project.Services
{
    public interface IDoctorService
    {
        Task<IEnumerable<Doctor>> GetAllAsync();
        Task<GenericResult<GetDoctorResponse>> GetByIdAsync(int id);
        Task<Doctor> CreateAsync(Doctor entity);
        Task<bool> UpdateAsync(Doctor entity);
        Task<bool> DeleteAsync(int id);
    }
}
