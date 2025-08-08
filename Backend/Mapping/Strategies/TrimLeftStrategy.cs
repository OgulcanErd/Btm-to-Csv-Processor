using Mapping.Interfaces;

namespace Mapping.Strategies
{
    public class TrimLeftStrategy : IAccountStrategy
    {
        public string Process(params string[] inputs)
        {
            if (inputs == null || inputs.Length == 0 || inputs[0] == null)
                return string.Empty;

            return inputs[0].TrimStart();
        }
    }
}
