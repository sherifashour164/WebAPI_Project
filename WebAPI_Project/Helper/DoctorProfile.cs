using AutoMapper;
using WebAPI_Project.Dtos.DoctorDtos;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Helper
{
    public class DoctorProfile : Profile
    {
        public DoctorProfile()
        {
            CreateMap<Doctor, GetDoctorResponse>();
            CreateMap<CreateDoctorRequest, Doctor>();
        }
    }
}
