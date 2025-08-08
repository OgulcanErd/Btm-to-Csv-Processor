using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class StringConcatenateStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            return string.Concat(inputs);
        }
    }

}
