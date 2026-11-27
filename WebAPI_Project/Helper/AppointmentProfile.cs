using AutoMapper;
using WebAPI_Project.Dtos.AppointmentDtos;
using WebAPI_Project.Entities;

namespace WebAPI_Project.Helper
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<Appointment, GetAppointmentResponse>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.Name))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.Name))
                .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Doctor.Specialization));

            CreateMap<CreateAppointmentRequest, Appointment>();
        }
    }
}
