using System;
using System.Linq;
using Mapping.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Mapping.Strategies
{
    /// <summary>
    /// Kümülatif toplamı hesaplayan strategy.
    /// inputs[0]: sayısal değerlerin birleştirilmiş hali, örn "100,150,200"
    /// inputs[1] (opsiyonel): delimiter, default ","
    /// return: "100,250,450"
    /// </summary>
    public class CumulativeSumStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs == null || inputs.Length == 0 || string.IsNullOrWhiteSpace(inputs[0]))
                return string.Empty;

            var value = inputs[0];
            var delimiter = inputs.Length > 1 && !string.IsNullOrEmpty(inputs[1])
                ? inputs[1]
                : ",";

            var parts = value.Split(delimiter, StringSplitOptions.RemoveEmptyEntries);
            decimal sum = 0;
            var accum = parts.Select(part =>
            {
                if (decimal.TryParse(part, out var num))
                    sum += num;
                return sum.ToString();
            });

            return string.Join(delimiter, accum);
        }
    }
}