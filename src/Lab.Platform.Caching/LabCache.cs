using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
namespace Lab.Platform.Caching;
/// <summary>Cache partagé par toutes les API de la plateforme.</summary>
public interface ILabCache
{
/// <summary>
/// Renvoie la valeur en cache, ou l'obtient avec <paramref name="factory"/> et la stocke.
/// </summary>
Task<T> GetOrSetAsync<T>(
string key,
Func<CancellationToken, Task<T>> factory,
TimeSpan duration,
CancellationToken cancellationToken = default);
}
internal sealed class LabCache(IDistributedCache cache) : ILabCache
{
public async Task<T> GetOrSetAsync<T>(
string key,
Func<CancellationToken, Task<T>> factory,
TimeSpan duration,
CancellationToken cancellationToken = default)
{
var cached = await cache.GetStringAsync(key, cancellationToken);
if (cached is not null) return JsonSerializer.Deserialize<T>(cached)!;
var value = await factory(cancellationToken);
var options = new DistributedCacheEntryOptions
{
AbsoluteExpirationRelativeToNow = duration
};
var json = JsonSerializer.Serialize(value);
await cache.SetStringAsync(key, json, options, cancellationToken);
return value;
}
}
public static class CachingExtensions
{
/// <summary>Enregistre <see cref="ILabCache"/> (cache en mémoire dans cette version).</summary>
public static IServiceCollection AddLabDistributedCache(this IServiceCollection services)
{
services.AddDistributedMemoryCache();
services.AddSingleton<ILabCache, LabCache>();
return services;
}
}