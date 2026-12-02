using Wade.Modules.Acces.Seeding;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Acces;

/// <summary>Les seeders du module. Le module Accès n'a pas de données de référence : seulement la démonstration.</summary>
public static class SeedersAcces
{
    public static IEnumerable<ISeeder> Tous() => [new DemonstrationAccesSeeder()];
}
