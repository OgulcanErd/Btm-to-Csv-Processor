using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mapping.Strategies
{
    public class ValueMappingStrategy
    {
        public string Apply(string conditionResult, string value)
        {
            return conditionResult == "true" ? value : null;
        }
    }

}
