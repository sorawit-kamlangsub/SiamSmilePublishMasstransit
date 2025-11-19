using Microsoft.AspNetCore.Mvc;
using SiamSmilePublishMasstransit.DTOs.Claim.SMIReq;
using SiamSmilePublishMasstransit.DTOs.Claim.TpaRes;
using SiamSmilePublishMasstransit.Services.PublishMessage;
using SmilesInsurance_api.Contract;

namespace SiamSmilePublishMasstransit.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublishMessageController : ControllerBase
    {
        private readonly IPublishMessageServices _publishMessageServices;

        public PublishMessageController(IPublishMessageServices publishMessageServices)
        {
            _publishMessageServices = publishMessageServices;
        }

        /// <summary>
        /// ส่งข้อมูล SMIMessage
        /// </summary>
        /// <param name="moduleId"></param>
        /// <param name="prefix"></param>
        /// <param name="claimCode"></param>
        /// <returns></returns>
        [HttpGet("SMIMessage")]
        public async Task SMIMessage(int moduleId, string prefix, string? claimCode)
        {
            await _publishMessageServices.SMIMessageAsync(moduleId, prefix, claimCode);
        }

        /// <summary>
        /// ส่งข้อมูล SMIMessage
        /// </summary>
        /// <param name="req"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        [HttpPost("SMIMessage")]
        public async Task SMIMessage([FromBody] SMIClaimApprovalRequest req, [FromQuery] string? prefix)
        {
            await _publishMessageServices.SMIMessageAsync(req, prefix);
        }

        [HttpGet("SSSMessage")]
        public async Task SSSMessage()
        {
            await _publishMessageServices.SSSMessageAsync();
        }

        [HttpGet("SMIJsonMessage")]
        public async Task SMIJsonMessage()
        {
            await _publishMessageServices.SMIJsonMessageAsync();
        }

        [HttpPost("SMIJsonMessage")]
        public async Task SMIJsonMessage(SMIRequest req)
        {
            await _publishMessageServices.SMIJsonMessageAsync(req);
        }

        [HttpGet("PremiumMessage")]
        public async Task PremiumMessage()
        {
            await _publishMessageServices.PremiumMessageAsync();
        }

        [HttpGet("AddClaimApproveTransactionTest")]
        public async Task AddClaimApproveTransactionTest()
        {
            await _publishMessageServices.AddClaimApproveTransactionTest();
        }

        /// <summary>
        /// ส่งข้อมูล SMIMessage PayListResult
        /// </summary>
        /// <returns></returns>
        [HttpGet("PayListResult")]
        public async Task PayListResult()
        {
            await _publishMessageServices.PayListResultAsync();
        }

        /// <summary>
        /// ส่งข้อมูล SMIMessage Cancel
        /// </summary>
        /// <param name="req"></param>
        /// <returns></returns>
        [HttpPost("SMICancelMessage")]
        public async Task SMICancelMessage(CancelRequest req)
        {
            await _publishMessageServices.SMICancelClaimAsync(req);
        }

        [HttpPost("SMICancelResMessage")]
        public async Task SMICancelResMessage(CancelResponse req)
        {
            await _publishMessageServices.SMICancelClaimResponseAsync(req);
        }

        [HttpPost("SMIDocUpdate")]
        public async Task SMIDocUpdate(DocRequest req)
        {
            await _publishMessageServices.SMIUpdateDocumentAsync(req);
        }
    }
}
