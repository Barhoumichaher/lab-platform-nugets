namespace Lab.Platform.Hosting;
/// <summary>Environnement courant de l'application (Development, Recette, Production…).</summary>
public sealed record LabEnvironment(string Name)
{
public bool IsProduction => Name.Equals("Production", StringComparison.OrdinalIgnoreCase);
}