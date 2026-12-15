using System.Threading;
using System.Threading.Tasks;

namespace ZeroAlloc.Cache.Tests;

public sealed class TaskServiceImpl : ITaskService
{
    public Task<string> GetAsync(string id, CancellationToken ct) => Task.FromResult($"task-{id}");
}
