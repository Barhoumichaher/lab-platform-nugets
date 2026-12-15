using Lab.Platform.Hosting;
using Microsoft.Extensions.DependencyInjection;
namespace Lab.Platform.Tests;
public interface IFakeRepository;
public class FakeRepository : IFakeRepository;
public class HostingTests
{
[Fact]
public void AddLabRepositories_enregistre_les_repositories_du_projet_appelant()
{
var provider = new ServiceCollection().AddLabRepositories().BuildServiceProvider();
Assert.IsType<FakeRepository>(provider.GetService<IFakeRepository>());
}
[Theory]
[InlineData("Production", true)]
[InlineData("production", true)]
[InlineData("Recette", false)]
public void IsProduction_ne_depend_pas_des_majuscules(string name, bool expected)
{
Assert.Equal(expected, new LabEnvironment(name).IsProduction);
}
}