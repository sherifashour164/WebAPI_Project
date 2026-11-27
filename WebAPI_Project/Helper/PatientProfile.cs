using AutoMapper;
using WebAPI_Project.Dtos.PatientDtos;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Helper
{
    public class PatientProfile : Profile
    {
        public PatientProfile()
        {
            CreateMap<Patient, GetPatientResponse>();
            CreateMap<CreatePatientRequest, Patient>();
        }
    }
}
