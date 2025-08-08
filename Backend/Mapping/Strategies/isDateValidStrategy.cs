using System;
using System.Globalization;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class isDateValidStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs.Length == 0 || string.IsNullOrEmpty(inputs[0]))
                return "Geçersiz Tarih";

            var formattedDate = inputs[0];

            // Sadece rakam ve '-' karakteri kontrolü
            foreach (var c in formattedDate)
            {
                if (!char.IsDigit(c) && c != '-')
                {
                    return "Geçersiz Tarih";
                }
            }

            // Format yyyy-MM-dd mi diye kontrol et
            if (!DateTime.TryParseExact(formattedDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var _))
            {
                return "Geçersiz Tarih";
            }

            return formattedDate;
        }
    }
}
