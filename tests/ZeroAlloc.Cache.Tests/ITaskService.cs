using System.Threading;
using System.Threading.Tasks;

namespace ZeroAlloc.Cache.Tests;

/// <summary>A <c>Task&lt;T&gt;</c> method, whose cache hit allocates the returned task.</summary>
[Cache(TtlMs = 60_000)]
public interface ITaskService
{
    Task<string> GetAsync(string id, CancellationToken ct);
}
