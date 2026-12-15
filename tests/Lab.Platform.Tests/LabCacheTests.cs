using Lab.Platform.Caching;
using Microsoft.Extensions.DependencyInjection;
namespace Lab.Platform.Tests;
public class LabCacheTests
{
[Fact]
public async Task GetOrSetAsync_appelle_la_fabrique_une_seule_fois()
{
var provider = new ServiceCollection().AddLabDistributedCache().BuildServiceProvider();
var cache = provider.GetRequiredService<ILabCache>();
var calls = 0;
Task<int> Factory(CancellationToken _)
{
calls++;
return Task.FromResult(42);
}
var first = await cache.GetOrSetAsync("cle", Factory, TimeSpan.FromMinutes(1));
var second = await cache.GetOrSetAsync("cle", Factory, TimeSpan.FromMinutes(1));
Assert.Equal(42, first);
Assert.Equal(42, second);
Assert.Equal(1, calls);
}
}