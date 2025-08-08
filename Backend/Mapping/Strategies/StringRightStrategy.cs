using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class StringRightStrategy : IAccountStrategy
    {
        private const int DefaultLength = 17;

        public string Process(params string[] inputs)
        {
            if (inputs == null || inputs.Length == 0 || string.IsNullOrEmpty(inputs[0]))
                return string.Empty;

            var input = inputs[0];
            int length = DefaultLength;

            if (inputs.Length > 1 && int.TryParse(inputs[1], out int parsedLength))
            {
                length = parsedLength;
            }

            if (input.Length <= length)
                return input;

            return input.Substring(input.Length - length);
        }
    }
}
