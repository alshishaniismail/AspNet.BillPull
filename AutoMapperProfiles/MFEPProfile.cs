using AutoMapper;
using BillPull.Api.DTOs.Contracts;
using BillPull.Api.DTOs.MFEP;
using BillPull.Data;

namespace AutoMapperProfiles
{
    public class MFEPProfile : Profile
    {
        public MFEPProfile()
        {
            CreateMap<BillRec, BillRecDto>()
                .ForMember(d => d.ServiceType,
                    opt => opt.MapFrom(src => src.ServiceType.ToString()))
                .ForMember(d => d.BillType,
                    opt => opt.MapFrom(src => src.BillType.ToString()))
                .ForMember(d => d.AcctInfo,
                    opt => opt.MapFrom(src => src.AcctInfo))
                .ForMember(d => d.AdditionalInfo,
                    opt => opt.MapFrom(src => src.AdditionalInfo));

            CreateMap<AcctInfo, AcctInfoDto>();

            CreateMap<AdditionalInfo, AdditionalInfoDto>()
                .ForMember(d => d.CustName,
                    opt => opt.MapFrom(src => src.Customer.CustName));
        }
    }
}
