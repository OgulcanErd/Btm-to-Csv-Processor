using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Mapping.Services;
using Mapping.Models;

namespace Mapping.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly AccountProcessor _processor;

        public AccountController(AccountProcessor processor)
        {
            _processor = processor;
        }

        [HttpPost("processXml")]
        [Consumes("application/xml")]
        public async Task<IActionResult> ProcessXml()
        {
            string xmlContent;
            using (var reader = new StreamReader(Request.Body))
            {
                xmlContent = await reader.ReadToEndAsync();
            }

            XDocument xml;
            try
            {
                xml = XDocument.Parse(xmlContent);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = "Geçersiz XML formatı: " + ex.Message });
            }

            var root = xml.Root;
            if (root == null)
                return BadRequest(new { Error = "Geçersiz XML: Root bulunamadı." });

            object parametersResult = null;
            object headerResult = null;
            List<object> ibanResults = new List<object>();
            List<object> detailsResults = new List<object>();

            // Parameters işlemi
            var paramEl = root.Element("Parameters");
            if (paramEl != null)
            {
                var channel = paramEl.Element("Channel")?.Value.Trim();
                var orderFileId = paramEl.Element("OrderFileId")?.Value.Trim();
                var productId = paramEl.Element("ProductId")?.Value.Trim();
                var subProductId = paramEl.Element("SubProductId")?.Value.Trim();
                var operationCode = paramEl.Element("OperationCode")?.Value.Trim();
                var statusId = paramEl.Element("StatusId")?.Value.Trim();
                var corporateId = paramEl.Element("CorporateId")?.Value.Trim();
                var orderDate = paramEl.Element("OrderDate")?.Value.Trim();
                var vpUserId = paramEl.Element("VPUserId")?.Value.Trim();
                var corporateProductId = paramEl.Element("CorporateProductId")?.Value.Trim();
                var operationCodeId = paramEl.Element("OperationCodeId")?.Value.Trim();
                var explanation = paramEl.Element("Explanation")?.Value.Trim();

                var r = _processor.ProcessParameters(
                    channel, orderFileId, productId, subProductId, operationCode,
                    statusId, corporateId, orderDate, vpUserId, corporateProductId,
                    operationCodeId, explanation
                );

                parametersResult = new
                {
                    r.Channel,
                    r.OrderFileId,
                    r.ProductId,
                    r.SubProductId,
                    r.OperationCode,
                    r.StatusId,
                    r.CorporateId,
                    r.OrderDate,
                    r.VPUserId,
                    r.CorporateProductId,
                    r.OperationCodeId,
                    r.Explanation,
                    r.ErrorMessage
                };
            }

            // Header işlemi
            var headerEl = root.Element("Header");
            if (headerEl != null)
            {
                var kurum = headerEl.Element("kurumKodu")?.Value.Trim() ?? string.Empty;
                var sube = headerEl.Element("subeKodu")?.Value.Trim() ?? string.Empty;
                var odemeTarihi = headerEl.Element("odemeTarihi")?.Value.Trim() ?? string.Empty;
                var ayKod = headerEl.Element("ayKodu")?.Value.Trim() ?? string.Empty;
                var doviz = headerEl.Element("dovizCinsi")?.Value.Trim() ?? string.Empty;
                var toplamKisi = headerEl.Element("toplamKisi")?.Value.Trim() ?? string.Empty;
                var toplamMiktar = headerEl.Element("toplamMiktar")?.Value.Trim() ?? string.Empty;
                var odemeTur = headerEl.Element("odemeTuru")?.Value.Trim() ?? string.Empty;

                var r = _processor.ProcessHeader(
                    kurum, sube, odemeTarihi,
                    ayKod, doviz, toplamKisi,
                    toplamMiktar, odemeTur
                );

                headerResult = new
                {
                    r.CorporateCode,
                    r.DestinationBranchCode,
                    r.SourceBranchCode,
                    r.FormattedDate,
                    r.MonthCode,
                    r.TransferCurrencyCode,
                    r.FooterTotalCount,
                    r.RoundedAmount,
                    r.OperationCode,
                    r.ErrorMessage
                };
            }

            // Çoklu IbanHesap işlemi (tümünü döngüyle işliyoruz)
            var ibanHesapEls = root.Elements("IbanHesap");
            foreach (var ibanHesapEl in ibanHesapEls)
            {
                var iban = ibanHesapEl.Element("Iban")?.Value.Trim() ?? string.Empty;
                var hesapNo = ibanHesapEl.Element("HesapNo")?.Value.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(iban) || string.IsNullOrWhiteSpace(hesapNo))
                {
                    ibanResults.Add(new { Error = "IBAN veya HesapNo boş olamaz." });
                }
                else
                {
                    var r = _processor.ProcessIbanHesap(hesapNo, iban);
                    ibanResults.Add(new
                    {
                        r.DestinationIban,
                        r.DestinationAccountNo,
                        r.DestinationAccountNo2,
                        r.FinalAccountNo,
                        r.IbanError
                    });
                }
            }

            // Çoklu Details işlemi (tüm Details bloklarını döngüyle işliyoruz)
            var detailsEls = root.Elements("Details");
            foreach (var detailsEl in detailsEls)
            {
                var detailText = detailsEl.Element("Detail")?.Value.Trim() ?? string.Empty;
                var miktarStr = detailsEl.Element("Miktar")?.Value.Trim() ?? "0";
                var sicilStr = detailsEl.Element("Sicil")?.Value.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(detailText))
                    continue;

                decimal miktar = 0;
                if (!decimal.TryParse(miktarStr, out miktar))
                {
                    miktar = 0;
                }

                var r = _processor.ProcessDetail(detailText, miktar, sicilStr);

                detailsResults.Add(new
                {
                    r.TotalCount,
                    r.OrderDetails,
                    r.TransferAmount,
                    r.TotalAmount,
                    r.RegisterId,
                    r.ErrorMessage
                });
            }

            // CSV oluşturma
            var csvLines = new List<string> { "Type,Key,Value" };

            if (parametersResult != null)
            {
                foreach (var prop in parametersResult.GetType().GetProperties())
                {
                    var val = prop.GetValue(parametersResult)?.ToString()?.Replace(",", " ");
                    csvLines.Add($"Parameters,{prop.Name},{val}");
                }
            }

            if (headerResult != null)
            {
                foreach (var prop in headerResult.GetType().GetProperties())
                {
                    var val = prop.GetValue(headerResult)?.ToString()?.Replace(",", " ");
                    csvLines.Add($"Header,{prop.Name},{val}");
                }
            }

            foreach (var ibanRes in ibanResults)
            {
                foreach (var prop in ibanRes.GetType().GetProperties())
                {
                    var val = prop.GetValue(ibanRes)?.ToString()?.Replace(",", " ");
                    csvLines.Add($"IbanHesap,{prop.Name},{val}");
                }
            }

            foreach (var detailRes in detailsResults)
            {
                foreach (var prop in detailRes.GetType().GetProperties())
                {
                    var val = prop.GetValue(detailRes)?.ToString()?.Replace(",", " ");
                    csvLines.Add($"Details,{prop.Name},{val}");
                }
            }

            var csv = string.Join(Environment.NewLine, csvLines);
            return new ContentResult
            {
                Content = csv,
                ContentType = "text/csv",
                StatusCode = 200
            };
        }
    }
}