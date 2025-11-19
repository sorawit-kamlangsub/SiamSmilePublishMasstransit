namespace SiamSmilePublishMasstransit.DTOs.Claim.SMIReq
{
    public class CancelResponse
    {
        public string ClaimCodeFirst { get; set; }
        public string ClaimCodeSecond { get; set; }
        public string ClaimNoFirst { get; set; }
        public string ClaimNoSecond { get; set; }
        public int? ClaimStatusId { get; set; }
        public string? CauseDetail { get; set; }
        public int? CauseId { get; set; }
        public string? Remark { get; set; }
    }
}
