using System.Text.Json;
using Wade.Infrastructure.Persistance;
using Wade.Modules.Referentiels.Seeding;

namespace Wade.Seeding.Tests;

/// <summary>Tests sans base de données.</summary>
public sealed class UnitairesTests
{
    [Theory]
    [InlineData("interne, externe", new[] { "interne", "externe" }, null)]
    [InlineData("1 à 9, 10 à 49, 50 à 249, 250 et plus", new[] { "1 à 9", "10 à 49", "50 à 249", "250 et plus" }, null)]
    [InlineData("moins de 100, 1 000 à 9 999", new[] { "moins de 100", "1 000 à 9 999" }, null)]
    [InlineData("nomenclature Waɖɛ", new string[0], "nomenclature Waɖɛ")]
    [InlineData("par classification : données simples, données sensibles", new[] { "données simples", "données sensibles" }, "par classification")]
    [InlineData("", new string[0], null)]
    public void Les_valeurs_du_CSV_sont_interpretees(string brut, string[] valeurs, string? source)
    {
        var (v, s) = AnalyseValeurs.Analyser(brut);
        Assert.Equal(valeurs, v);
        Assert.Equal(source, s);
    }

    [Fact]
    public void La_forme_canonique_ignore_l_ordre_des_cles_et_les_espaces()
    {
        using var a = JsonDocument.Parse("{\"maximum\": 5, \"blocage\": \"PT15M\"}");
        using var b = JsonDocument.Parse("{\"blocage\":\"PT15M\",\"maximum\":5.0}");
        using var c = JsonDocument.Parse("[0.25, 0.5]");
        using var d = JsonDocument.Parse("[0.25,0.50]");
        Assert.Equal(JsonCanonique.Texte(a), JsonCanonique.Texte(b));
        Assert.Equal(JsonCanonique.Texte(c), JsonCanonique.Texte(d));
    }
}
