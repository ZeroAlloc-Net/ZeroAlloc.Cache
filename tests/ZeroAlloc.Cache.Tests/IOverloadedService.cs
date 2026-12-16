using System.Threading;
using System.Threading.Tasks;

namespace ZeroAlloc.Cache.Tests;

/// <summary>
/// Overloads, and a method named like another except for the case of its first letter, each
/// get their own entry options in the proxy, for the shared cache and for HybridCache.
/// </summary>
[Cache(TtlMs = 60_000)]
public interface IOverloadedService
{
    ValueTask<string> GetAsync(int id, CancellationToken ct);

    ValueTask<string> GetAsync(string id, CancellationToken ct);

    ValueTask<string> getAsync(long id, CancellationToken ct);

    [Cache(TtlMs = 30_000, UseHybridCache = true)]
    ValueTask<string> FindAsync(int id, CancellationToken ct);

    [Cache(TtlMs = 30_000, UseHybridCache = true)]
    ValueTask<string> FindAsync(string id, CancellationToken ct);
}
