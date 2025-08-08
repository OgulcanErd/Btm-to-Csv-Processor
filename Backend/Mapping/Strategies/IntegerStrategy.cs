using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class IntegerStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs.Length == 0) return "0";

            if (double.TryParse(inputs[0], out double value))
                return ((int)value).ToString();

            return "0";
        }
    }

}
