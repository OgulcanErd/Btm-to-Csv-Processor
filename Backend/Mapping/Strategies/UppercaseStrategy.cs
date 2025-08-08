using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class UppercaseStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            return inputs.Length > 0 ? inputs[0].ToUpperInvariant() : string.Empty;
        }
    }

}
