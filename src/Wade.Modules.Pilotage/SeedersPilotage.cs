using Wade.Modules.Pilotage.Seeding;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Pilotage;

/// <summary>Les seeders du module, dans leur ordre.</summary>
public static class SeedersPilotage
{
    public static IEnumerable<ISeeder> Tous() => [new AlertesSeeder(), new ParametresSeeder()];
}
