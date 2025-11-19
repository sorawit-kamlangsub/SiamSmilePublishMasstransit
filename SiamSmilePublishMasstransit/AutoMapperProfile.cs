using AutoMapper;
using SiamSmilePublishMasstransit.DTOs.Claim.SMIReq;
using SiamSmilePublishMasstransit.DTOs.Claim.TpaRes;
using SmilesInsurance_api.Contract;

namespace SiamSmilePublishMasstransit
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            /*
             * CreateMap<SampleMessage, ExampleModels>()
             *     .ForMember(_ => _.ExampleName, _ => _.MapFrom(_ => _.Name))
             *     .ReverseMap();
             * 
             * CreateMap<ExampleModels, GetExampleReponseDto>();
             */
            CreateMap<SMIRequest, SMIClaimApprovalRequest>();
            CreateMap<CancelRequest, SMICancelRequest>();
            CreateMap<CancelResponse, SMICancelResponse>();
            CreateMap<DocRequest, SMIClaimDocumentRequest>();
        }
    }
}