using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class StringExtractStrategy : IAccountStrategy
    {
        // inputs[0] = source string, inputs[1] = startIndex, inputs[2] = length
        public string Process(params string[] inputs)
        {
            if (inputs.Length < 3) return string.Empty;

            var source = inputs[0];
            if (!int.TryParse(inputs[1], out int start)) return string.Empty;
            if (!int.TryParse(inputs[2], out int length)) return string.Empty;

            if (start < 0 || length < 0 || start >= source.Length)
                return string.Empty;

            return source.Substring(start, Math.Min(length, source.Length - start));
        }
    }

}
