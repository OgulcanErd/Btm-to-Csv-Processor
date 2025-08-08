using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class LogicalNotStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs == null || inputs.Length == 0 || string.IsNullOrWhiteSpace(inputs[0]))
                return "false";

            var trimmed = inputs[0].Trim().ToLower();

            if (trimmed == "true")
                return "false";

            if (trimmed == "false")
                return "true";

            return "false";
        }
    }
}
