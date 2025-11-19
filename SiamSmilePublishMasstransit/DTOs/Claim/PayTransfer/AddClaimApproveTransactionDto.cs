namespace SiamSmilePublishMasstransit.DTOs.Claim.PayTransfer
{
    public class AddClaimApproveTransactionDto
    {
        public AddClaimApproveTransactionDto()
        {
            SilenceUpsertDataRequests = new List<AddClaimApproveTransactionRequestDetailDto>();
        }

        public List<AddClaimApproveTransactionRequestDetailDto> SilenceUpsertDataRequests { get; set; }
    }

    public class AddClaimApproveTransactionRequestDetailDto
    {
        public Guid? ClaimApproveHeaderId { get; set; }

    }
}
