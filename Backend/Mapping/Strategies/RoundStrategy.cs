using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class RoundStrategy : IAccountStrategy
    {
        // inputs[0] = number, inputs[1] (optional) = digits
        public string Process(params string[] inputs)
        {
            if (inputs.Length == 0) return "0";

            if (!double.TryParse(inputs[0], out double number))
                return "0";

            int digits = 0;
            if (inputs.Length > 1)
                int.TryParse(inputs[1], out digits);

            return Math.Round(number, digits).ToString();
        }
    }

}
