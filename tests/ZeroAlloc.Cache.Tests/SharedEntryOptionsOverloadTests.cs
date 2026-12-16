using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;

namespace ZeroAlloc.Cache.Tests;

/// <summary>
/// The proxy of <see cref="IOverloadedService"/> compiles only if every overload gets its own
/// options field. The ids differ per overload because overloads of one name share a key for the
/// same id text, which is a separate matter.
/// </summary>
public sealed class SharedEntryOptionsOverloadTests
{
    [Fact]
    public async Task OverloadsCacheIndependently()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var services = new ServiceCollection();
        services.AddHybridCache();
        using var provider = services.BuildServiceProvider();
        var impl = new CountingOverloadedService();
        var proxy = new IOverloadedServiceCacheProxy(impl, cache, provider.GetRequiredService<HybridCache>());

        for (var i = 0; i < 2; i++)
        {
            (await proxy.GetAsync(1, CancellationToken.None).ConfigureAwait(true)).Should().Be("int-1");
            (await proxy.GetAsync("2", CancellationToken.None).ConfigureAwait(true)).Should().Be("string-2");
            (await proxy.getAsync(3L, CancellationToken.None).ConfigureAwait(true)).Should().Be("long-3");
            (await proxy.FindAsync(4, CancellationToken.None).ConfigureAwait(true)).Should().Be("find-int-4");
            (await proxy.FindAsync("5", CancellationToken.None).ConfigureAwait(true)).Should().Be("find-string-5");
        }

        impl.Calls.Should().Be(5, "each overload misses once and then hits");
    }

    private sealed class CountingOverloadedService : IOverloadedService
    {
        public int Calls { get; private set; }

        public ValueTask<string> GetAsync(int id, CancellationToken ct) => Reply($"int-{id}");

        public ValueTask<string> GetAsync(string id, CancellationToken ct) => Reply($"string-{id}");

        public ValueTask<string> getAsync(long id, CancellationToken ct) => Reply($"long-{id}");

        public ValueTask<string> FindAsync(int id, CancellationToken ct) => Reply($"find-int-{id}");

        public ValueTask<string> FindAsync(string id, CancellationToken ct) => Reply($"find-string-{id}");

        private ValueTask<string> Reply(string value)
        {
            Calls++;
            return ValueTask.FromResult(value);
        }
    }
}
