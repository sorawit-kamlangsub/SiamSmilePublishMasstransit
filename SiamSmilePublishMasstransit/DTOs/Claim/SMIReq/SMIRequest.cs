namespace SiamSmilePublishMasstransit.DTOs.Claim.TpaRes
{
    public class SMIRequest
    {
        public int SMIClaimTypeId { get; set; }

        public int ClaimDataSourceId { get; set; }

        public string ClaimCode { get; set; }

        public Guid? ClaimOnLineItemId { get; set; }

        public Guid? ClaimOnLineId { get; set; }

        public string? ClaimHeaderGroupCode { get; set; }

        public int SMIClaimAdmitTypeId { get; set; }

        public DateTime SendToSMIDate { get; set; }

        public string ApplicationCode { get; set; }

        public string PolicyNo { get; set; }

        public int SMIProductId { get; set; }

        public string IdentityCard { get; set; }

        public string PassportCardId { get; set; }

        public string CustName { get; set; }

        public DateTime StartCoverDate { get; set; }

        public DateTime? EndCoverDate { get; set; }

        public int? AcademicYear { get; set; }

        public string SchoolName { get; set; }

        public string SchoolLevel { get; set; }

        public string ProvinceName { get; set; }

        public DateTime? DateHappen { get; set; }

        public string? HospitalCode { get; set; }

        public string? HospitalName { get; set; }

        public DateTime? DateIn { get; set; }

        public DateTime? DateOut { get; set; }

        public string ICD101Code { get; set; }

        public string ICD10 { get; set; }

        public string? Accident { get; set; }

        public string? AccidentDetail { get; set; }

        public string? ChiefComplain { get; set; }

        public decimal? ClaimOnLineItemAmount { get; set; }

        public decimal? CompensateInclude { get; set; }

        public decimal? Pay { get; set; }

        public decimal? Net { get; set; }

        public decimal? PayTotal { get; set; }

        public decimal? DiscountSS { get; set; }

        public decimal? PaySSTotal { get; set; }

        public decimal? AmountOrgen { get; set; }

        public decimal? AmountCompeasateIn { get; set; }

        public decimal? AmountCompeasateOut { get; set; }

        public decimal? AmountPay { get; set; }

        public decimal? AmountDead { get; set; }

        public int? ReceivingBankId { get; set; }

        public string ReceivingBankName { get; set; }

        public string ReceivingBankAccountNo { get; set; }

        public string ReceivingName { get; set; }

        public string ReceivingPhoneNumber { get; set; }

        public string ReceivingEmail { get; set; }

        public int? SMIModuleId { get; set; }

        public string? Remark { get; set; }

        public Guid? DocumentId { get; set; }

        public Guid ClaimExportTransactionId { get; set; }

        public string CustomerDetailCode { get; set; }

        public string ClaimOnLineCode { get; set; }

        public int? ClaimOnLineRefId { get; set; }

        public Guid? CustomerId { get; set; }

        public int? DocumentTypeId { get; set; }

        public DateTime? DateNotice { get; set; }

        public decimal? AmountDeadCoverage { get; set; }

        public int? SMIClaimGroupTypeId { get; set; }

        public string? HNCode { get; set; }

        public string? ANCode { get; set; }

        public string? HCICode { get; set; }

        public string? EmployeeCode { get; set; }

        public bool IsContinueClaim { get; set; }

        public string? ContinueFromClaimCode { get; set; }

        public string? MainClaim { get; set; }
    }
}
