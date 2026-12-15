using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
namespace Lab.Platform.Hosting;
/// <summary>Transforme une exception métier en réponse d'erreur ProblemDetails.</summary>
public interface ILabExceptionHandler<in TException> where TException : Exception
{
ProblemDetails Handle(TException exception);
}
public static class ExceptionHandlingExtensions
{
/// <summary>
/// Associe un type d'exception à son gestionnaire. Une ligne par type d'exception métier.
/// Activer ensuite le middleware avec <see cref="UseLabExceptionHandling"/>.
/// </summary>
public static IServiceCollection AddLabExceptionHandler<TException, THandler>(
this IServiceCollection services)
where TException : Exception
where THandler : class, ILabExceptionHandler<TException>
{
services.AddProblemDetails();
services.AddSingleton<THandler>();
services.AddExceptionHandler<LabExceptionHandler<TException, THandler>>();
return services;
}
/// <summary>Active la gestion des exceptions. À appeler juste après builder.Build().</summary>
public static IApplicationBuilder UseLabExceptionHandling(this IApplicationBuilder app) =>
app.UseExceptionHandler();
}
internal sealed class LabExceptionHandler<TException, THandler>(THandler handler)
: IExceptionHandler
where TException : Exception
where THandler : class, ILabExceptionHandler<TException>
{
public async ValueTask<bool> TryHandleAsync(
HttpContext context, Exception exception, CancellationToken cancellationToken)
{
if (exception is not TException typed) return false;
var problem = handler.Handle(typed);
await Results.Problem(problem).ExecuteAsync(context);
return true;
}
}