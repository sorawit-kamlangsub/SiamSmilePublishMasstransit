using AutoMapper;
using MassTransit;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using PayTransferAPI.Contract;
//using Premium.Contract;
using SiamSmilePublishMasstransit.DTOs;
using SiamSmilePublishMasstransit.DTOs.Claim.PayTransfer;
using SiamSmilePublishMasstransit.DTOs.Claim.SMIReq;
using SiamSmilePublishMasstransit.DTOs.Claim.TpaRes;
using SmilesInsurance_api.Contract;
using sss.Contract;

namespace SiamSmilePublishMasstransit.Services.PublishMessage
{
    public class PublishMessageServices : IPublishMessageServices
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IMapper _mapper;

        public PublishMessageServices(IPublishEndpoint publishEndpoint, IMapper mapper)
        {
            _publishEndpoint = publishEndpoint;
            _mapper = mapper;
        }

        /// <summary>
        /// ส่งข้อมูล SMIMessage
        /// </summary>
        /// <param name="moduleId"></param>
        /// <param name="prefix"></param>
        /// <param name="claimCode"></param>
        /// <returns></returns>
        public async Task SMIMessageAsync(int moduleId, string prefix, string? claimCode)
        {

            try
            {
                var publishDatas = new SMIClaimApprovalGroupRequest();

                Random random = new Random();
                int[] options = { 1, 4 };
                int[] options2 = { 2, 3, 4 };

                for (int i = 0; i < 1; i++)
                {
                    int randomNumber = options[random.Next(0, options.Length)];
                    int randomNumber2 = options2[random.Next(0, options2.Length)];

                    var publishData = new SMIClaimApprovalRequest()
                    {
                        SMIClaimTypeId = 2,//randomNumber2,
                        ClaimDataSourceId = 1,
                        ClaimCode = claimCode ?? GenerateRandomClaimCode(prefix),
                        ClaimOnLineItemId = Guid.NewGuid(),
                        ClaimOnLineId = Guid.NewGuid(),
                        ClaimHeaderGroupCode = "CGC000" + i,
                        ProvinceName = "ปทุมธานี",
                        IdentityCard = GenerateRandomIdentityCard(13),
                        CustName = "ผู้ที่ไม่มีหมาบเลขบัญชี",
                        DateHappen = new DateTime(2025, 05, 13), //2025-05-13 00:00:00.0000000
                        Pay = 10000.00m,
                        HospitalCode = "HC00020",
                        HospitalName = "โรงพยาบาลภูมิพล",
                        DateIn = new DateTime(2023, 12, 1),
                        DateOut = new DateTime(2023, 12, 1),
                        ApplicationCode = "67860263",//"AC0000" + i,
                        AcademicYear = 2567,
                        StartCoverDate = new DateTime(2023, 1, 1),
                        EndCoverDate = null,
                        SMIClaimAdmitTypeId = 16,
                        ICD101Code = "ICD101000" + i,
                        ICD10 = "ICD1000" + i,
                        Net = 14000.44m,
                        CompensateInclude = 1650.22m,
                        PayTotal = 12433.55m,
                        DiscountSS = 200.00m,
                        PaySSTotal = 32123.76m,
                        PolicyNo = "PL00032",
                        SchoolName = null,
                        SchoolLevel = null,
                        Accident = "บาดเจ็บแขนหัก",
                        ChiefComplain = "กระดูกหัก",
                        AmountOrgen = 1000.45m,
                        AmountCompeasateIn = 432.66m,
                        AmountCompeasateOut = 5674.09m,
                        AmountPay = 123322.77m,
                        AmountDead = 0,
                        Remark = "ประกันนักเรียน",
                        ReceivingBankId = null,
                        ReceivingBankName = null,
                        ReceivingBankAccountNo = null,//"1-234-56-7891",
                        ReceivingName = null,
                        ReceivingPhoneNumber = null,//i % 2 == 0 ? "093244333,0932443443,023144333,0232445553" : null,
                        ReceivingEmail = null,//"ritya@ritya.com",
                        SendToSMIDate = DateTime.Now,
                        AccidentDetail = "กระดูกแขนท่อนบนหัก 1 ชิ้น เข้ารับการรักษาด้วยการดามเหล็ก และกายภาพบำบัด 45 วัน",
                        PassportCardId = null,
                        SMIModuleId = moduleId,
                        ClaimOnLineItemAmount = 10.00m,
                        SMIProductId = 2,
                        ClaimExportTransactionId = Guid.NewGuid(),
                        DocumentId = Guid.NewGuid(),
                        CustomerDetailCode = "CD67860263000009" //CD67860263000009
                    };

                    publishDatas.SMIClaimApprovalRequests.Add(publishData);
                }

                await _publishEndpoint.Publish(publishDatas);
            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex.InnerException.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task SSSMessageAsync()
        {
            try
            {
                var publishDatas = new SMIClaimApprovalRequested()
                {
                    ClaimCode = "CL00001",
                    ClaimDataSourceId = 1,
                    ClaimExportTransactionId = Guid.NewGuid(),
                    ClaimHeaderGroupCode = "CGC00001",
                    ClaimOnLineId = Guid.NewGuid(),
                    ClaimOnLineItemId = Guid.NewGuid(),
                    SMIResponseByUserCode = "SMI00001",
                    SMIPaidAmount = 10000.00m,
                    SMIResponseDate = new DateTime(2023, 1, 1),
                    SMIStatusId = 1,
                };


                await _publishEndpoint.Publish(publishDatas);
            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex.InnerException.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task SMIJsonMessageAsync(SMIRequest req)
        {

            try
            {


                var publishDatas = new SMIClaimApprovalGroupRequest();

                var map = _mapper.Map<SMIClaimApprovalRequest>(req);

                publishDatas.SMIClaimApprovalRequests.Add(map);

                await _publishEndpoint.Publish(publishDatas);


            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex?.InnerException?.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task SMICancelClaimAsync(CancelRequest req)
        {

            try
            {
                var map = _mapper.Map<SMICancelRequest>(req);
                await _publishEndpoint.Publish(map);
            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex?.InnerException?.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task SMICancelClaimResponseAsync(CancelResponse req)
        {

            try
            {
                var map = _mapper.Map<SMICancelResponse>(req);
                await _publishEndpoint.Publish(map);
            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex?.InnerException?.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task SMIUpdateDocumentAsync(DocRequest req)
        {

            try
            {
                var map = _mapper.Map<SMIClaimDocumentRequest>(req);
                await _publishEndpoint.Publish(map);
            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex?.InnerException?.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task SMIJsonMessageAsync()
        {

            var _jsonDatas = @"
            {
             ""SMIClaimTypeId"": 3,
             ""ClaimDataSourceId"": 2,
             ""ClaimCode"": ""CLPA671000004553"",
             ""ClaimOnLineItemId"": null,
             ""ClaimOnLineId"": null,
             ""ClaimHeaderGroupCode"": ""SIAH-888-67111007-0"",
             ""SMIClaimAdmitTypeId"": 16,
             ""SendToSMIDate"": ""02/05/2025 20:33:15"",
             ""ApplicationCode"": ""67800306"",
             ""PolicyNo"": ""PAST2406Y-003165"",
             ""SMIProductId"": 2,
             ""IdentityCard"": ""1809902754725"",
             ""PassportCardId"": """",
             ""CustName"": ""ด.ช. ชยภัทร พลประดิษฐ"",
             ""StartCoverDate"": ""05/20/2024 00:00:00"",
             ""EndCoverDate"": ""05/20/2025 00:00:00"",
             ""AcademicYear"": 2567,
             ""SchoolName"": ""โรงเรียนเทศบาลวัดศาลามีชัย"",
             ""SchoolLevel"": ""ป.6/3"",
             ""ProvinceName"": ""นครศรีธรรมราช"",
             ""DateHappen"": ""10/02/2024 00:00:00"",
             ""HospitalCode"": ""200080010003"",
             ""HospitalName"": ""โรงพยาบาลนครพัฒน์อินเตอร์"",
             ""DateIn"": ""10/02/2024 00:00:00"",
             ""DateOut"": ""10/04/2024 00:00:00"",
             ""ICD101Code"": ""T140"",
             ""ICD10"": ""การบาดเจ็บที่ชั้นผิว ที่ไม่ระบุตำแหน่ง"",
             ""Accident"": ""อุบัติเหตุทางรถจักรยานยนต์"",
             ""AccidentDetail"": ""อุบัติเหตุขับรถจักรยานยนต์ชนสุนัข ล้ม ปวดและมีแผลถลอกที่ข้อศอก 2 ข้าง หัวเข่าซ้ายและเท้าซ้าย เกิดเหตุวันที่ 2/10/67 เวลา 13.30 น. Dx.abrasion wound, superficial injury of left knee & left elbow"",
             ""ChiefComplain"": ""แผลถลอก"",
             ""ClaimOnLineItemAmount"": null,
             ""CompensateInclude"": null,
             ""Pay"": 31761.00,
             ""Net"": null,
             ""PayTotal"": 6000.00,
             ""DiscountSS"": 0.00,
             ""PaySSTotal"": 6000.00,
             ""AmountOrgen"": null,
             ""AmountCompeasateIn"": 0.00,
             ""AmountCompeasateOut"": 0.00,
             ""AmountPay"": 6000.00,
             ""AmountDead"": 0.00,
             ""ReceivingBankId"": 4,
             ""ReceivingBankName"": ""ไทยพาณิชย์"",
             ""ReceivingBankAccountNo"": ""872-2-26521-9"",
             ""ReceivingName"": ""บริษัท นครพัฒน์ จำกัด"",
             ""ReceivingPhoneNumber"": ""075-305999  ต่อ 203"",
             ""ReceivingEmail"": ""ACD.NKP@gmail.com"",
             ""SMIModuleId"": 2,
             ""Remark"": """",
             ""DocumentId"": null,
             ""ClaimExportTransactionId"": ""937dcf5d-f3fe-44c5-a0c4-674478ded613"",
             ""CustomerDetailCode"": ""CD67800306000413"",
             ""ClaimOnLineCode"": """",
             ""ClaimOnLineRefId"": null,
             ""CustomerId"": null,
             ""DocumentTypeId"": null,
             ""DateNotice"": null,
             ""AmountDeadCoverage"": 6000.00,
             ""SMIClaimGroupTypeId"": 2,
             ""HNCode"": null,
             ""ANCode"": null,
             ""HCICode"": """",
             ""EmployeeCode"": ""system""
            }
            ";

            try
            {


                var publishDatas = new SMIClaimApprovalGroupRequest();

                for (int j = 1; j <= 1; j++)
                {
                    var jsonDatas = JsonConvert.DeserializeObject<SmilesInsurance_api.Contract.SMIClaimApprovalRequest>(_jsonDatas);

                    jsonDatas.ClaimCode = jsonDatas.ClaimCode + j.ToString();

                    publishDatas.SMIClaimApprovalRequests.Add(jsonDatas);

                    await _publishEndpoint.Publish(publishDatas);

                }

                //await _publishEndpoint.Publish(publishDatas);


            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex.InnerException.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task PremiumMessageAsync()
        {
            try
            {
                //var publishDatas = new PaymentApproved()
                //{
                //    SummaryDetailId = Guid.Parse("efa26b36-d475-4a25-920a-8cc16d650348"),
                //    DebtHeaderId = Guid.Parse("4AC0438B-F3F4-4C21-AFE8-E06ABD80D775"),
                //    PaymentChannelId = 9,
                //    PaymentChannelName = "BillPayment",
                //    TransactionDatetime = DateTime.Now,
                //    TransferAmount = 1001.00M,
                //    TransactionRef = "635232 70976919",
                //    UpdatedDate = DateTime.Now,
                //    IsSucceed = true,
                //    Description = "",
                //    RefTypeId = 13
                //};


                //await _publishEndpoint.Publish(publishDatas);
            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex.InnerException.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task AddClaimApproveTransactionTest()
        {
            try
            {
                var jsonDatas = new AddClaimApproveTransactionRequestDetailDto() { ClaimApproveHeaderId = new Guid("030B8385-701B-48E5-ACC8-6416B256F536") };

                var publishDatas = new AddClaimApproveTransactionDto();

                publishDatas.SilenceUpsertDataRequests.Add(jsonDatas);

                await _publishEndpoint.Publish(publishDatas);


            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex.InnerException.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        public async Task PayListResultAsync()
        {
            try
            {

                var publishData = new PayListResult()
                {
                    RefCode = new Guid("89F85DA9-1497-4981-A868-0E00058DFC08"),//Fax  //Bill
                    IsSucceed = true,
                    TransferDate = DateTime.Now,
                    PayResultStatusId = 2,
                    TransType = "Transfer",
                    TransRefNo = "TR680100000094",
                    Description = "Payment is Executed Successfully",
                    DescriptionTh = "การทำรายการชำระเงินของท่านเสร็จสมบูรณ์",
                    PayResultDescription = "สำเร็จ",
                    StatusBank = "IC000",
                    UpdatedDate = DateTime.Now,
                };

                await _publishEndpoint.Publish(publishData);


            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex.InnerException.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        static string GenerateRandomIdentityCard(int length)
        {
            Random random = new Random();
            string identityCard = "";

            for (int i = 0; i < length; i++)
            {
                identityCard += random.Next(0, 10).ToString();  // Generate a random digit (0-9)
            }

            return identityCard;
        }

        /// <summary>
        /// ส่งข้อมูล SMIMessage
        /// </summary>
        /// <param name="req"></param>
        /// <param name="prefixClaimCode"></param>
        /// <returns></returns>
        public async Task SMIMessageAsync(SMIClaimApprovalRequest req, string? prefixClaimCode)
        {
            try
            {
                var publishDatas = new SMIClaimApprovalGroupRequest();
                if (!prefixClaimCode.IsNullOrEmpty())
                {
                    req.ClaimCode = GenerateRandomClaimCode(prefixClaimCode ?? "");
                }
                publishDatas.SMIClaimApprovalRequests.Add(req);
                await _publishEndpoint.Publish(publishDatas);
            }
            catch (Exception ex)
            {
                Console.WriteLine("TestPublish error" + ex.Message != null ? ex.Message : ex.InnerException.Message);
            }
            Console.WriteLine("TestPublish Ok");
        }

        static string GenerateRandomClaimCode(string prefix)
        {
            Random random = new Random();
            string chars = "0123456789"; // You can add letters if needed
            char[] result = new char[10];

            for (int i = 0; i < 10; i++)
            {
                result[i] = chars[random.Next(chars.Length)];
            }

            return prefix + "68" + new string(result);
        }

    }
}
