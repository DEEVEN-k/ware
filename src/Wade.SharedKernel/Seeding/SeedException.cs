namespace Wade.SharedKernel.Seeding;

/// <summary>Donnée source invalide ou incohérente. Arrête le seeder et annule sa transaction.</summary>
public sealed class SeedException : Exception
{
    public SeedException(string message) : base(message) { }
    public SeedException(string message, Exception interne) : base(message, interne) { }
    public SeedException() { }
}
