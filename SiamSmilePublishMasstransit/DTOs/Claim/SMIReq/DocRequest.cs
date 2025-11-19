namespace SiamSmilePublishMasstransit.DTOs.Claim.SMIReq
{
    public class DocRequest
    {
        public Guid? ClaimOnLineItemId { get; set; }

        public string ClaimCode { get; set; }

        public Guid? DocumentId { get; set; }
    }
}
