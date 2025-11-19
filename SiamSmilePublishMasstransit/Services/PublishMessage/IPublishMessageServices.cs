using SiamSmilePublishMasstransit.DTOs.Claim.SMIReq;
using SiamSmilePublishMasstransit.DTOs.Claim.TpaRes;
using SmilesInsurance_api.Contract;

namespace SiamSmilePublishMasstransit.Services.PublishMessage
{
    public interface IPublishMessageServices
    {
        Task AddClaimApproveTransactionTest();
        Task PayListResultAsync();
        Task PremiumMessageAsync();
        Task SMICancelClaimAsync(CancelRequest req);
        Task SMICancelClaimResponseAsync(CancelResponse req);
        Task SMIJsonMessageAsync();
        Task SMIJsonMessageAsync(SMIRequest req);

        /// <summary>
        /// ส่งข้อมูลไปยัง SMIMessage
        /// </summary>
        /// <param name="moduleId"></param>
        /// <param name="prefix"></param>
        /// <param name="claimCode"></param>
        /// <returns></returns>
        Task SMIMessageAsync(int moduleId, string prefix, string? claimCode);
        /// <summary>
        /// ส่งข้อมูลไปยัง SMIMessage
        /// </summary>
        /// <param name="req"></param>
        /// <param name="prefixClaimCode"></param>
        /// <returns></returns>
        Task SMIMessageAsync(SMIClaimApprovalRequest req, string? prefixClaimCode);
        Task SMIUpdateDocumentAsync(DocRequest req);
        Task SSSMessageAsync();
    }
}
