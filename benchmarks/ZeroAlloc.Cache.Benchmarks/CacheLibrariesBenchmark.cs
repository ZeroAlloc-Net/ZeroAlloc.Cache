using System.Threading;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.Caching.Memory;
using ZeroAlloc.Cache;
using ZiggyCreatures.Caching.Fusion;

namespace ZeroAlloc.Cache.Benchmarks;

// Compares ZA.Cache's source-generated proxy against the cited
// alternatives for in-process L1 caching in .NET:
//
//   0. A hand-written TryGetValue with a prebuilt string key, the baseline: the floor a
//      hand-rolled cache lookup can reach, returning a ValueTask<string> like the proxy
//   1. Raw IMemoryCache.GetOrCreateAsync (the usual hand-rolled pattern)
//   2. FusionCache GetOrSetAsync (the de-facto third-party L1+L2 library)
//
// All three measure the cache-HIT path — the value is already present
// from a warm-up call in [GlobalSetup]. The miss path is dominated by
// the underlying factory call, which is identical across all three.
//
// FusionCache's L2/distributed-cache and stampede-protection features
// are not exercised here; this is the L1-only fair comparison. The
// FusionCache row includes overhead from those features being available
// even if unused, which is the realistic production cost.
//
// Each row returns the library's own task type directly. An async wrapper
// method would add its own Task<T> to every row and blur the comparison.
[MemoryDiagnoser]
[SimpleJob]
public class CacheLibrariesBenchmark
{
    private MemoryCache _msCache = null!;
    private IFusionCache _fusion = null!;
    private ICustomerService _zaProxy = null!;
    private ICustomerService _zaInner = null!;
    private const string HandWrittenKey = "hand-written:customer-42";

    [GlobalSetup]
    public async Task Setup()
    {
        _msCache = new MemoryCache(new MemoryCacheOptions());
        _zaInner = new CustomerService();
        _zaProxy = new ICustomerServiceCacheProxy(_zaInner, _msCache);

        _fusion = new FusionCache(new FusionCacheOptions
        {
            DefaultEntryOptions = new FusionCacheEntryOptions
            {
                Duration = System.TimeSpan.FromMinutes(1),
            },
        });

        _msCache.Set(HandWrittenKey, "customer-42");

        // Warm everything for key 42 so all rows hit the cache.
        _ = await _zaProxy.GetNameAsync(42, CancellationToken.None).ConfigureAwait(false);
        _ = await _msCache.GetOrCreateAsync(("customer", 42), e =>
        {
            e.AbsoluteExpirationRelativeToNow = System.TimeSpan.FromMinutes(1);
            return Task.FromResult($"customer-42");
        }).ConfigureAwait(false);
        _ = await _fusion.GetOrSetAsync<string>(
            "customer-42",
            (_, _) => Task.FromResult("customer-42"))
            .ConfigureAwait(false);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _msCache.Dispose();
        _fusion.Dispose();
    }

    // --- Raw MS IMemoryCache GetOrCreateAsync (cache hit) ---

    // The baseline: no proxy, no telemetry, no key formatting. The key is built once, so this is
    // the cost of the lookup itself and of returning a ValueTask<string>.
    [Benchmark(Baseline = true, Description = "Hand-written TryGetValue: cache hit")]
    [BenchmarkCategory("Hit")]
    public ValueTask<string> HandWritten_TryGetValue_Hit()
        => _msCache.TryGetValue(HandWrittenKey, out object? value) && value is string name
            ? new ValueTask<string>(name)
            : new ValueTask<string>("customer-42");

    [Benchmark(Description = "Raw IMemoryCache.GetOrCreateAsync: cache hit")]
    [BenchmarkCategory("Hit")]
    public Task<string?> Raw_MemoryCache_Hit()
        => _msCache.GetOrCreateAsync(("customer", 42), e =>
        {
            // Factory only runs on miss; we warmed in Setup so this is dead code.
            return Task.FromResult($"customer-42");
        });

    // --- FusionCache GetOrSetAsync (cache hit) ---

    [Benchmark(Description = "FusionCache: cache hit")]
    [BenchmarkCategory("Hit")]
    public ValueTask<string> Fusion_Hit()
        => _fusion.GetOrSetAsync<string>(
            "customer-42",
            (_, _) => Task.FromResult("customer-42"));

    // --- ZA proxy (cache hit) ---

    [Benchmark(Description = "ZA.Cache proxy: cache hit")]
    [BenchmarkCategory("Hit")]
    public ValueTask<string> Za_Hit()
        => _zaProxy.GetNameAsync(42, CancellationToken.None);
}
