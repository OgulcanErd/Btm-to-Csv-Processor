using System;
using Microsoft.Extensions.DependencyInjection;
using Mapping.Strategies;
using Mapping.Interfaces;

namespace Mapping.Factory
{
    public interface IAccountStrategyFactory
    {
        IAccountStrategy GetStrategy(string type, string parameter = null);
        ValueMappingStrategy GetValueMapping();
    }

    public class AccountStrategyFactory : IAccountStrategyFactory
    {
        private readonly IServiceProvider _provider;

        public AccountStrategyFactory(IServiceProvider provider)
        {
            _provider = provider;
        }

        public IAccountStrategy GetStrategy(string type, string parameter = null)
        {
            switch (type.ToLower())
            {
                case "trim_left":
                    return _provider.GetRequiredService<TrimLeftStrategy>();

                case "trim_right":
                    return _provider.GetRequiredService<TrimRightStrategy>();

                case "size":
                    return _provider.GetRequiredService<SizeStrategy>();

                case "equal":
                    return new EqualStrategy();

                case "logical_not":
                    return new LogicalNotStrategy();

                case "string_right":
                    return new StringRightStrategy();

                case "string_left":
                    return new StringLeftStrategy();

                case "string_concatenate":
                    return _provider.GetRequiredService<StringConcatenateStrategy>();

                case "uppercase":
                    return _provider.GetRequiredService<UppercaseStrategy>();

                case "string_extract":
                    return _provider.GetRequiredService<StringExtractStrategy>();

                case "integer":
                    return _provider.GetRequiredService<IntegerStrategy>();

                case "round":
                    return _provider.GetRequiredService<RoundStrategy>();

                case "record_count":
                    return _provider.GetRequiredService<RecordCountStrategy>();

                case "cumulative_sum":
                    return _provider.GetRequiredService<CumulativeSumStrategy>();

                case "is_date_valid":
                    return _provider.GetRequiredService<isDateValidStrategy>();
                default:
                    throw new ArgumentException($"Strateji bulunamadı: {type}");
            }
        }

        public ValueMappingStrategy GetValueMapping()
        {
            return new ValueMappingStrategy();
        }
    }

    public class ValueMappingStrategy
    {
        public string Apply(string condition, string value)
        {
            return condition == "true" ? value : null;
        }
    }
}
