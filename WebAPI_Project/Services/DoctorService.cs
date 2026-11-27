using AutoMapper;
using WebAPI_Project.Dtos.DoctorDtos;
using WebAPI_Project.Entities;
using WebAPI_Project.Repositories;
using WebAPI_Project.Results;

namespace WebAPI_Project.Services
{
    public class DoctorService(IGenericRepository<Doctor> repository, IMapper mapper) : IDoctorService
    {
        public async Task<Doctor> CreateAsync(Doctor entity)
            => await repository.CreateAsync(entity);

        public async Task<bool> DeleteAsync(int id)
            => await repository.DeleteAsync(id);

        public async Task<IEnumerable<Doctor>> GetAllAsync()
            => await repository.GetAllAsync();

        public async Task<GenericResult<GetDoctorResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<GetDoctorResponse>.Failure($"Doctor with Id = {id} is not found.");

            var response = mapper.Map<GetDoctorResponse>(entity);
            return GenericResult<GetDoctorResponse>.Success(response);
        }

        public async Task<bool> UpdateAsync(Doctor entity)
            => await repository.UpdateAsync(entity);
    }
}
