using StackExchange.Redis;

namespace NetOcr.Services.Imports;

public interface IFunctionAggregationCache
{
    Task CacheAsync(IEnumerable<FunctionAggregationItem> items, CancellationToken cancellationToken);
}

public record FunctionAggregationItem(string OrganizationCode, string StructuralUnitCode, string FunctionDescription);

public class FunctionAggregationCache : IFunctionAggregationCache
{
    private readonly IConnectionMultiplexer _redis;

    public FunctionAggregationCache(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task CacheAsync(IEnumerable<FunctionAggregationItem> items, CancellationToken cancellationToken)
    {
        var database = _redis.GetDatabase();

        var grouped = items
            .Where(item => !string.IsNullOrWhiteSpace(item.OrganizationCode))
            .Where(item => !string.IsNullOrWhiteSpace(item.StructuralUnitCode))
            .Where(item => !string.IsNullOrWhiteSpace(item.FunctionDescription))
            .GroupBy(item => new { item.OrganizationCode, item.StructuralUnitCode });

        foreach (var group in grouped)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var key = BuildKey(group.Key.OrganizationCode, group.Key.StructuralUnitCode);
            var values = group
                .Select(item => (RedisValue)item.FunctionDescription)
                .Distinct()
                .ToArray();

            if (values.Length == 0)
            {
                continue;
            }

            await database.SetAddAsync(key, values);
        }
    }

    private static RedisKey BuildKey(string organizationCode, string structuralUnitCode)
    {
        return $"rsmv:org:{organizationCode}:unit:{structuralUnitCode}:functions";
    }
}
