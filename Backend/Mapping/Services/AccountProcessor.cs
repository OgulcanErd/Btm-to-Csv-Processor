using System;
using Mapping.Interfaces;
using Mapping.Factory;

namespace Mapping.Services
{
    public class AccountProcessor
    {
        private readonly IAccountStrategyFactory _factory;

        public AccountProcessor(IAccountStrategyFactory factory)
        {
            _factory = factory;
        }

        public (string? Channel, string? OrderFileId, string? ProductId, string? SubProductId, string? OperationCode, string? StatusId, string? CorporateId, string? OrderDate, string? VPUserId, string? CorporateProductId, string? OperationCodeId, string? Explanation, string? ErrorMessage) ProcessParameters(
           string channel, string orderFileId, string productId, string subProductId, string operationCode,
           string statusId, string corporateId, string orderDate, string vpUserId, string corporateProductId,
           string operationCodeId, string explanation)
        {
            string? processedChannel = null;
            string? processedOrderFileId = null;
            string? processedProductId = null;
            string? processedSubProductId = null;
            string? processedOperationCode = null;
            string? processedStatusId = null;
            string? processedCorporateId = null;
            string? processedOrderDate = null;
            string? processedVPUserId = null;
            string? processedCorporateProductId = null;
            string? processedOperationCodeId = null;
            string? processedExplanation = null;
            string? errorMessage = null;

            try
            {
                processedChannel = channel;
                processedOrderFileId = orderFileId;
                processedProductId = productId;
                processedSubProductId = subProductId;
                processedOperationCode = operationCode;
                processedStatusId = statusId;
                processedCorporateId = corporateId;
                processedOrderDate = orderDate;
                processedVPUserId = vpUserId;
                processedCorporateProductId = corporateProductId;
                processedOperationCodeId = operationCodeId;
                processedExplanation = explanation;
            }
            catch (Exception ex)
            {
                errorMessage = $"Parametre işlemi sırasında hata: {ex.Message}";
            }

            return (
                Channel: processedChannel,
                OrderFileId: processedOrderFileId,
                ProductId: processedProductId,
                SubProductId: processedSubProductId,
                OperationCode: processedOperationCode,
                StatusId: processedStatusId,
                CorporateId: processedCorporateId,
                OrderDate: processedOrderDate,
                VPUserId: processedVPUserId,
                CorporateProductId: processedCorporateProductId,
                OperationCodeId: processedOperationCodeId,
                Explanation: processedExplanation,
                ErrorMessage: errorMessage
            );
        }
        

        public (string? CorporateCode, string? DestinationBranchCode, string? SourceBranchCode, string? FormattedDate, string? MonthCode, string? TransferCurrencyCode, int? FooterTotalCount, decimal? RoundedAmount, string? OperationCode, string? ErrorMessage) ProcessHeader(
        string kurumKodu, string subeKodu, string odemeTarihi, string ayKodu, string dovizCinsi,
        string toplamKisi, string toplamMiktar, string odemeTuru)
        {
            string? corporateCode = null;
            string? destinationBranchCode = null;
            string? sourceBranchCode = null;
            string? formattedDate = null;
            string? monthCode = null;
            string? transferCurrencyCode = null;
            int? footerTotalCount = null;
            decimal? roundedAmount = null;
            string? operationCode = null;
            string? errorMessage = null;

            try
            {
                var kurumUpper = _factory.GetStrategy("uppercase").Process(kurumKodu);

                corporateCode = _factory.GetStrategy("string_concatenate").Process(kurumUpper, subeKodu);
                destinationBranchCode = subeKodu;
                sourceBranchCode = subeKodu;

                var year = _factory.GetStrategy("string_left").Process(odemeTarihi, "4");
                var month = _factory.GetStrategy("string_extract").Process(odemeTarihi, "4", "2");
                var day = _factory.GetStrategy("string_right").Process(odemeTarihi, "2");

                formattedDate = _factory
                    .GetStrategy("string_concatenate")
                    .Process(year, "-", month, "-", day);

                formattedDate = _factory
                    .GetStrategy("is_date_valid")
                    .Process(formattedDate);

                monthCode = ayKodu;
                transferCurrencyCode = dovizCinsi;

                var kisiParsed = _factory.GetStrategy("integer").Process(toplamKisi);
                footerTotalCount = int.TryParse(kisiParsed, out var kisiVal) ? kisiVal : (int?)null;

                var roundedString = _factory.GetStrategy("round").Process(toplamMiktar, "2");
                roundedAmount = decimal.TryParse(roundedString, out var decimalVal) ? decimalVal : (decimal?)null;

                operationCode = _factory.GetStrategy("uppercase").Process(odemeTuru);
            }
            catch (Exception ex)
            {
                errorMessage = $"İşlem sırasında hata: {ex.Message}";
            }

            return (
                CorporateCode: corporateCode,
                DestinationBranchCode: destinationBranchCode,
                SourceBranchCode: sourceBranchCode,
                FormattedDate: formattedDate,
                MonthCode: monthCode,
                TransferCurrencyCode: transferCurrencyCode,
                FooterTotalCount: footerTotalCount,
                RoundedAmount: roundedAmount,
                OperationCode: operationCode,
                ErrorMessage: errorMessage
            );
        }
        public (int? TotalCount, object? OrderDetails, decimal? TransferAmount, decimal? TotalAmount, string? RegisterId, string? ErrorMessage) ProcessDetail(
            string detail, decimal miktar, string sicil)
        {
            int? totalCount = null;
            object? orderDetails = null;
            decimal? transferAmount = null;
            decimal? totalAmount = null;
            string? registerId = null;
            string? errorMessage = null;

            try
            {
                var recordCountStr = _factory.GetStrategy("record_count").Process(detail);
                totalCount = int.TryParse(recordCountStr, out var countVal) ? countVal : (int?)null;

                orderDetails = detail;
                transferAmount = miktar;

                var cumulativeSumStr = _factory.GetStrategy("cumulative_sum").Process(miktar.ToString());
                var roundedTotalAmountStr = _factory.GetStrategy("round").Process(cumulativeSumStr);
                totalAmount = decimal.TryParse(roundedTotalAmountStr, out var totalVal) ? totalVal : (decimal?)null;

                var stringRight = _factory.GetStrategy("string_right").Process(sicil,"15");
                var stringLeftTrim = _factory.GetStrategy("trim_left").Process(stringRight);
                var stringRightTrim = _factory.GetStrategy("trim_right").Process(stringLeftTrim);
                registerId = stringRightTrim;
            }
            catch (Exception ex)
            {
                errorMessage = $"ProcessDetailFlow işlemi sırasında hata: {ex.Message}";
            }

            return (TotalCount: totalCount,
                    OrderDetails: orderDetails,
                    TransferAmount: transferAmount,
                    TotalAmount: totalAmount,
                    RegisterId: registerId,
                    ErrorMessage: errorMessage);
        }

        public (string? DestinationIban, string? DestinationAccountNo, string? DestinationAccountNo2, string? FinalAccountNo, string? IbanError) ProcessIbanHesap(string hesapNo, string iban)
        {
            string? destinationIban = null;
            string? destinationAccountNo = null;
            string? destinationAccountNo2 = null;
            string? finalAccountNo = null;
            string? ibanError = null;

            var ibanTrimmedRight = _factory.GetStrategy("trim_right").Process(iban);
            var ibanTrimmedLeft = _factory.GetStrategy("trim_left").Process(ibanTrimmedRight);

            var ibanSize = _factory.GetStrategy("size").Process(ibanTrimmedLeft);
            var ibanEqual = _factory.GetStrategy("equal").Process(ibanSize, "26");

            if (ibanEqual != "true")
            {
                ibanError = "IBAN 26 haneden oluşmalıdır.";
            }
            else
            {
                destinationIban = _factory.GetValueMapping().Apply(ibanEqual, ibanTrimmedLeft);
            }

            var stringRightPart = destinationIban != null
                ? _factory.GetStrategy("string_right").Process(destinationIban, "17")
                : null;

            var hesapTrimRight = _factory.GetStrategy("trim_right").Process(hesapNo);
            var hesapTrimLeft = _factory.GetStrategy("trim_left").Process(hesapTrimRight);

            var hesapSize = _factory.GetStrategy("size").Process(hesapTrimLeft);
            var hesapEqual = _factory.GetStrategy("equal").Process(hesapSize, "17");

            var logicalNot = _factory.GetStrategy("logical_not").Process(hesapEqual);

            destinationAccountNo = _factory.GetValueMapping().Apply(hesapEqual, hesapTrimLeft);
            destinationAccountNo2 = stringRightPart != null
                ? _factory.GetValueMapping().Apply(logicalNot, stringRightPart)
                : null;

            finalAccountNo = destinationAccountNo ?? destinationAccountNo2;

            return (
                DestinationIban: destinationIban,
                DestinationAccountNo: destinationAccountNo,
                DestinationAccountNo2: destinationAccountNo2,
                FinalAccountNo: finalAccountNo,
                IbanError: ibanError
            );
        }
    }
}