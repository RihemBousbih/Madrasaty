namespace MadrasatyBackend.Mappings;
using AutoMapper;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Application.Common.Models;


    public class AssiduiteProfile : Profile
    {
    public AssiduiteProfile()
    {
        CreateMap<Assiduite, PresenceModel>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Student.FullName));

        CreateMap<PresenceModel, Assiduite>();
    }

}

