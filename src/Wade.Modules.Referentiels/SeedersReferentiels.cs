using Wade.Modules.Referentiels.Seeding;
using Wade.SharedKernel.Seeding;

namespace Wade.Modules.Referentiels;

/// <summary>Les seeders du module, dans leur ordre.</summary>
public static class SeedersReferentiels
{
    public static IEnumerable<ISeeder> Tous() =>
    [
        new JuridictionsSeeder(),
        new ReferentielsSeeder(),
        new DefinitionsChampsSeeder(),
        new BullesSeeder(),
        new CasRecetteSeeder(),
    ];
}
