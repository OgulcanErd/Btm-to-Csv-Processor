using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    /// <summary>
    /// Kayıt sayısını hesaplayan strategy.
    /// inputs[0]: elemanların birleştirilmiş hali, örn "A,B,C"
    /// inputs[1] (opsiyonel): delimiter, default ","
    /// return: "3"
    /// </summary>
    public class RecordCountStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs == null || inputs.Length == 0 || string.IsNullOrEmpty(inputs[0]))
                return "0";

            var value = inputs[0];
            var delimiter = inputs.Length > 1 && !string.IsNullOrEmpty(inputs[1])
                ? inputs[1]
                : ",";

            var count = value.Split(delimiter, StringSplitOptions.RemoveEmptyEntries).Length;
            return count.ToString();
        }
    }
}
