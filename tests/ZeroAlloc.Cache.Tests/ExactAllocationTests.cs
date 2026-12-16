using System;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using ZeroAlloc.TestHelpers;

namespace ZeroAlloc.Cache.Tests;

/// <summary>
/// Exact allocation figures for the paths <see cref="HitAllocationTests"/> does not pin at zero:
/// the miss path, <c>Task&lt;T&gt;</c> hits, nullable and long keys, a decorated cache, HybridCache,
/// and a hit with a listener attached. docs/performance.md quotes these. Each figure is measured
/// against the generated proxy and compared for equality, so a change in either direction fails.
/// </summary>
[Collection("cache-telemetry-non-parallel")]
public sealed class ExactAllocationTests : IDisposable
{
    private const int Iterations = 1_000;
    private const int PoolSize = 400_000; // more calls than the gate makes on any run seen: warmup plus a few windows

    private readonly MemoryCache _cache = new(new MemoryCacheOptions());

    public void Dispose() => _cache.Dispose();

    // The miss figure is the proxy's work around a completed inner call: the interpolated key
    // string, the entry, and its storage. The inner service returns a completed ValueTask.
    [Fact]
    public void Miss_InnerCompletesSynchronously()
    {
        var proxy = new ITestServiceCacheProxy(new TestServiceImpl(), _cache);
        var keys = MakeKeys();
        var next = 0;

        var bytes = AllocationGate.MeasureBytesPerCallValueTask(Iterations, () => proxy.GetAsync(keys[next++], CancellationToken.None));

        Pin(ExpectedMissSync, bytes, "miss, inner completes synchronously");
    }

    // The inner call is pending when the proxy returns, so the proxy boxes its state machine. The
    // tasks are completed after the measurement, so the store after the await is not in this figure.
    [Fact]
    public async Task Miss_InnerPending_UpToTheAwait()
    {
        var inner = new PendingTestService(PoolSize);
        var proxy = new ITestServiceCacheProxy(inner, _cache);
        var keys = MakeKeys();
        var results = new ValueTask<string>[PoolSize];
        var next = 0;

        var bytes = AllocationGate.MeasureBytesPerCall(Iterations, () =>
        {
            results[next] = proxy.GetAsync(keys[next], CancellationToken.None);
            next++;
        });

        Pin(ExpectedMissPending, bytes, "miss, inner pending, up to the await");
        inner.CompleteAll(next);
        for (var i = 0; i < next; i++)
            (await results[i].ConfigureAwait(true)).Should().Be("pending-" + keys[i]);
    }

    [Fact]
    public async Task TaskReturn_HitAllocatesTheTask()
    {
        var proxy = new ITaskServiceCacheProxy(new TaskServiceImpl(), _cache);
        (await proxy.GetAsync("abc", CancellationToken.None).ConfigureAwait(true)).Should().Be("task-abc");

        var bytes = AllocationGate.MeasureBytesPerCall(Iterations, () => _ = proxy.GetAsync("abc", CancellationToken.None));

        Pin(ExpectedTaskHit, bytes, "Task<string> hit");
    }

    [Fact]
    public void NullableKey_HitAllocatesTheBoxedValue()
    {
        var proxy = new IKeyTextServiceCacheProxy(new KeyTextServiceImpl(), _cache);
        Complete(proxy.ByNullableAsync(5, CancellationToken.None));

        var bytes = AllocationGate.MeasureBytesPerCallValueTask(Iterations, () => proxy.ByNullableAsync(5, CancellationToken.None));

        Pin(ExpectedNullableKeyHit, bytes, "int? key hit");
    }

    [Fact]
    public void LongKey_HitAllocatesTheKeyString()
    {
        var proxy = new ITestServiceCacheProxy(new TestServiceImpl(), _cache);
        var id = new string('x', 300);
        Complete(proxy.GetAsync(id, CancellationToken.None));

        var bytes = AllocationGate.MeasureBytesPerCallValueTask(Iterations, () => proxy.GetAsync(id, CancellationToken.None));

        Pin(ExpectedLongKeyHit, bytes, "300 char key hit");
    }

    [Fact]
    public void DecoratedCache_HitAllocatesTheKeyString()
    {
        using var decorator = new DecoratingMemoryCache(new MemoryCache(new MemoryCacheOptions()));
        var proxy = new ITestServiceCacheProxy(new TestServiceImpl(), decorator);
        var id = new string('d', 10); // 'ITestService.GetAsync:' is 22 chars, so the key is 32
        Complete(proxy.GetAsync(id, CancellationToken.None));

        var bytes = AllocationGate.MeasureBytesPerCallValueTask(Iterations, () => proxy.GetAsync(id, CancellationToken.None));

        Pin(ExpectedDecoratedHit, bytes, "decorated IMemoryCache hit");
    }

    [Fact]
    public async Task HybridCache_Hit()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();
        var proxy = new IHybridTestServiceCacheProxy(new HybridTestServiceImpl(), provider.GetRequiredService<HybridCache>());
        _ = await proxy.GetAsync("abc", CancellationToken.None).ConfigureAwait(true);

        var bytes = await AllocationGate.MeasureBytesPerCallAsync(Iterations, () => proxy.GetAsync("abc", CancellationToken.None)).ConfigureAwait(true);

        Pin(ExpectedHybridHit, bytes, "HybridCache hit");
    }

    [Fact]
    public void Hit_WithAMeterListener()
    {
        var proxy = new ITestServiceCacheProxy(new TestServiceImpl(), _cache);
        Complete(proxy.GetAsync("abc", CancellationToken.None));
        var hits = 0L;
        var recorded = 0L;
        using var listener = new MeterListener
        {
            InstrumentPublished = (instrument, l) =>
            {
                // Hits and durations only: a delayed eviction callback of another test would add to
                // the hit count otherwise.
                if (string.Equals(instrument.Meter.Name, "ZeroAlloc.Cache", StringComparison.Ordinal)
                    && (string.Equals(instrument.Name, "cache.hits", StringComparison.Ordinal)
                        || string.Equals(instrument.Name, "cache.lookup_duration_ms", StringComparison.Ordinal)))
                    l.EnableMeasurementEvents(instrument);
            },
        };
        listener.SetMeasurementEventCallback<long>((_, value, _, _) => hits += value);
        listener.SetMeasurementEventCallback<double>((_, _, _, _) => recorded++);
        listener.Start();

        var bytes = AllocationGate.MeasureBytesPerCallValueTask(Iterations, () => proxy.GetAsync("abc", CancellationToken.None));

        Pin(ExpectedMeterListenerHit, bytes, "hit with a MeterListener");
        hits.Should().BeGreaterThan(Iterations);
        recorded.Should().Be(hits);
    }

    [Fact]
    public void Hit_WithAnActivityListener()
    {
        var proxy = new ITestServiceCacheProxy(new TestServiceImpl(), _cache);
        Complete(proxy.GetAsync("abc", CancellationToken.None));
        var stopped = 0L;
        using var listener = new ActivityListener
        {
            ShouldListenTo = s => string.Equals(s.Name, "ZeroAlloc.Cache", StringComparison.Ordinal),
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = _ => stopped++,
        };
        ActivitySource.AddActivityListener(listener);

        var bytes = AllocationGate.MeasureBytesPerCallValueTask(Iterations, () => proxy.GetAsync("abc", CancellationToken.None));

        Pin(ExpectedActivityListenerHit, bytes, "hit with an ActivityListener");
        stopped.Should().BeGreaterThan(Iterations);
    }

    // The measured figures, .NET 10 x64. What each one is:
    //  MissSync 408: key string, the entry and what MemoryCache allocates to store it. It was 640
    //   while each miss built its own MemoryCacheEntryOptions and eviction registration.
    //  MissPending 160: the proxy's boxed state machine and the key string, before the store.
    //  TaskHit 72: the Task<string> a Task-returning method must hand back.
    //  NullableKey 24: string interpolation boxes an int? key.
    //  LongKey 672: the 322 char key string, a 300 char id plus the 22 char prefix.
    //  Decorated 88: the 32 char key string, 22 + 2 * 32 bytes rounded up to 8.
    //  Hybrid 88: the key string HybridCache needs, and nothing of its own on a hit.
    //  MeterListener 0: measurements are delivered without allocating.
    //  ActivityListener 600: the Activity object and its tags.
    private const long ExpectedMissSync = 408;
    private const long ExpectedMissPending = 160;
        private const long ExpectedTaskHit = 72;
    #if NET11_0_OR_GREATER
    // .NET 11 stack allocates the box that interpolating an int? key creates.
    private const long ExpectedNullableKeyHit = 0;
#else
    private const long ExpectedNullableKeyHit = 24;
#endif
    private const long ExpectedLongKeyHit = 672;
    private const long ExpectedDecoratedHit = 88;
    private const long ExpectedHybridHit = 88;
    private const long ExpectedMeterListenerHit = 0;
    private const long ExpectedActivityListenerHit = 600;

    private static void Pin(long expected, long actual, string label) =>
        actual.Should().Be(expected, "{0} must allocate exactly this many bytes per call", label);

    private static string[] MakeKeys()
    {
        var keys = new string[PoolSize];
        for (var i = 0; i < keys.Length; i++)
            keys[i] = "k" + i;
        return keys;
    }

    private static T Complete<T>(ValueTask<T> pending)
    {
        if (!pending.IsCompletedSuccessfully)
            throw new InvalidOperationException("The call did not complete synchronously.");
        return pending.Result;
    }

    /// <summary>An inner service whose calls stay pending until <see cref="CompleteAll"/>.</summary>
    private sealed class PendingTestService : ITestService
    {
        private readonly TaskCompletionSource<string>[] _sources;
        private readonly string[] _ids;
        private int _next;

        public PendingTestService(int size)
        {
            _sources = new TaskCompletionSource<string>[size];
            _ids = new string[size];
            for (var i = 0; i < size; i++)
                _sources[i] = new TaskCompletionSource<string>();
        }

        public ValueTask<string> GetAsync(string id, CancellationToken ct)
        {
            var i = _next++;
            _ids[i] = id;
            return new ValueTask<string>(_sources[i].Task);
        }

        public ValueTask SaveAsync(string data, CancellationToken ct) => ValueTask.CompletedTask;

        public void CompleteAll(int count)
        {
            for (var i = 0; i < count; i++)
                _sources[i].SetResult("pending-" + _ids[i]);
        }
    }
}
