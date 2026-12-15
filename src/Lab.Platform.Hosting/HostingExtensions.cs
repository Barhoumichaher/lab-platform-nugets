using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace Lab.Platform.Hosting;
public static class HostingExtensions
{
/// <summary>
/// Enregistre <see cref="LabEnvironment"/>. Le nom vient de la clé « Lab:Environment »,
/// sinon de l'environnement ASP.NET Core.
/// </summary>
public static IHostApplicationBuilder AddLabEnvironment(this IHostApplicationBuilder builder)
{
var name = builder.Configuration["Lab:Environment"] ?? builder.Environment.EnvironmentName;
builder.Services.AddSingleton(new LabEnvironment(name));
return builder;
}
/// <summary>Ajoute les contrôles de santé (voir <see cref="MapLabHealthChecks"/>).</summary>
public static IServiceCollection AddLabHealthChecks(this IServiceCollection services)
{
services.AddHealthChecks();
return services;
}
/// <summary>Expose les contrôles de santé (par défaut sur /health).</summary>
public static IEndpointConventionBuilder MapLabHealthChecks(
this IEndpointRouteBuilder endpoints, string pattern = "/health") =>
endpoints.MapHealthChecks(pattern);
/// <summary>
/// Enregistre en Scoped chaque classe « XxxRepository » de l'assembly QUI APPELLE
/// cette méthode, avec son interface « IXxxRepository ».
/// Attention : seules les classes du projet appelant sont trouvées.
/// </summary>
[MethodImpl(MethodImplOptions.NoInlining)]
public static IServiceCollection AddLabRepositories(this IServiceCollection services)
{
var assembly = Assembly.GetCallingAssembly();
var repositories = assembly.GetTypes()
.Where(t => t is { IsClass: true, IsAbstract: false } && t.Name.EndsWith("Repository"));
foreach (var implementation in repositories)
{
var contract = implementation.GetInterface("I" + implementation.Name);
if (contract is not null) services.AddScoped(contract, implementation);
}
return services;
}
}