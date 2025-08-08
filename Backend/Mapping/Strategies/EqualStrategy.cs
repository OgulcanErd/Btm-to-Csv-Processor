using System;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class EqualStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs == null || inputs.Length < 2)
                return "false";

            return string.Equals(inputs[0], inputs[1]) ? "true" : "false";
        }
    }
}
