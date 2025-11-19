namespace SiamSmilePublishMasstransit.DTOs.Claim.SMIReq
{
    public class CancelRequest
    {
        public string? ClaimCodeFirst { get; set; }
        public string? ClaimCodeSecond { get; set; }
        public string? CancelCauseDetail { get; set; }
        public int? ClaimDataSourceId { get; set; }
    }
}
