using System;
using System.Diagnostics.Metrics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace ZeroAlloc.Cache.Tests;

/// <summary>
/// Every miss of a method stores its entry with the one options instance the proxy keeps in a
/// static field. These tests show the entries do not interfere: each carries its own eviction
/// callback registration and its own expiry.
/// </summary>
[Collection("cache-telemetry-non-parallel")]
public sealed class SharedEntryOptionsTests
{
    [Fact]
    public async Task EachEntryFiresTheEvictionCallbackOnce()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        // ByTextAsync: no other test evicts entries of this method, and the counter is tagged by
        // method, so evictions of other tests' caches do not count here.
        var proxy = new IKeyTextServiceCacheProxy(new KeyTextServiceImpl(), cache);
        var evictions = 0;
        using var listener = new MeterListener
        {
            InstrumentPublished = (instrument, l) =>
            {
                if (string.Equals(instrument.Meter.Name, "ZeroAlloc.Cache", StringComparison.Ordinal)
                    && string.Equals(instrument.Name, "cache.evictions", StringComparison.Ordinal))
                    l.EnableMeasurementEvents(instrument);
            },
        };
        listener.SetMeasurementEventCallback<long>((_, value, tags, _) =>
        {
            foreach (var tag in tags)
            {
                if (string.Equals(tag.Key, "method", StringComparison.Ordinal)
                    && string.Equals(tag.Value as string, "ByTextAsync", StringComparison.Ordinal))
                    Interlocked.Add(ref evictions, (int)value);
            }
        });
        listener.Start();

        await proxy.ByTextAsync("a", CancellationToken.None).ConfigureAwait(true);
        await proxy.ByTextAsync("b", CancellationToken.None).ConfigureAwait(true);
        await proxy.ByTextAsync("c", CancellationToken.None).ConfigureAwait(true);
        cache.Remove("IKeyTextService.ByTextAsync:a");
        cache.Remove("IKeyTextService.ByTextAsync:b");

        // The callbacks run on the thread pool.
        for (var i = 0; i < 200 && Volatile.Read(ref evictions) < 2; i++)
            await Task.Delay(10).ConfigureAwait(true);
        Volatile.Read(ref evictions).Should().Be(2, "one eviction per removed entry, none for the entry still cached");
    }

    [Fact]
    public async Task EntriesStoredFromTheSameOptions_AreReadableAndIndependent()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var impl = new TestServiceImpl();
        var proxy = new ITestServiceCacheProxy(impl, cache);

        (await proxy.GetAsync("a", CancellationToken.None).ConfigureAwait(true)).Should().Be("result-a");
        (await proxy.GetAsync("b", CancellationToken.None).ConfigureAwait(true)).Should().Be("result-b");
        cache.Remove("ITestService.GetAsync:a");
        (await proxy.GetAsync("b", CancellationToken.None).ConfigureAwait(true)).Should().Be("result-b");
        (await proxy.GetAsync("a", CancellationToken.None).ConfigureAwait(true)).Should().Be("result-a");

        impl.CallCount.Should().Be(3, "a and b miss once each, and a misses again after its removal");
    }
}
