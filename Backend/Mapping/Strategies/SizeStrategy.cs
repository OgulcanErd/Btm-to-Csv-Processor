using System;
using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class SizeStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs == null || inputs.Length == 0 || inputs[0] == null)
                return "0";

            return inputs[0].Length.ToString();
        }
    }
}
