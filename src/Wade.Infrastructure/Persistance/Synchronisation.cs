using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Wade.SharedKernel.Seeding;

namespace Wade.Infrastructure.Persistance;

/// <summary>
/// Aligne une table sur une liste attendue, par clé : insère ce qui manque, met à jour ce qui diffère,
/// ne touche pas au reste. Rien n'est supprimé : une ligne absente de la source est seulement signalée.
/// </summary>
public static class Synchronisation
{
    private static readonly JsonSerializerOptions OptionsSignature = new() { WriteIndented = false };

    /// <param name="ensemble">La table.</param>
    /// <param name="attendus">Les lignes construites depuis la source.</param>
    /// <param name="cle">La clé naturelle de comparaison.</param>
    /// <param name="signature">Projection des valeurs comparées (la ligne est mise à jour si elle diffère).</param>
    /// <param name="libelle">Nom de la donnée, pour les messages.</param>
    /// <param name="conserver">Si vrai pour une ligne existante, elle est laissée telle quelle (ex. modifiée par un administrateur).</param>
    public static async Task SynchroniserAsync<T, TCle>(
        DbContext db,
        DbSet<T> ensemble,
        IReadOnlyCollection<T> attendus,
        Func<T, TCle> cle,
        Func<T, object> signature,
        ResultatSeed resultat,
        string libelle,
        CancellationToken annulation,
        Func<T, bool>? conserver = null)
        where T : class
        where TCle : notnull
    {
        var doublons = attendus.GroupBy(cle).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (doublons.Count > 0)
        {
            throw new SeedException($"{libelle} : clés en double dans la source : {string.Join(", ", doublons)}");
        }

        var existants = (await ensemble.ToListAsync(annulation)).ToDictionary(cle);
        foreach (var attendu in attendus)
        {
            if (!existants.Remove(cle(attendu), out var existant))
            {
                ensemble.Add(attendu);
                resultat.Cree();
            }
            else if (conserver?.Invoke(existant) == true)
            {
                resultat.Inchange();
                resultat.Avertir($"{libelle} {cle(existant)} : modifié depuis l'application, conservé.");
            }
            else if (Signer(signature(existant)) == Signer(signature(attendu)))
            {
                resultat.Inchange();
            }
            else
            {
                db.Entry(existant).CurrentValues.SetValues(attendu);
                resultat.Modifie();
            }
        }

        foreach (var orphelin in existants.Keys)
        {
            resultat.Avertir($"{libelle} {orphelin} : présent en base mais absent de la source. Conservé (aucune suppression).");
        }
    }

    private static string Signer(object valeur) => JsonSerializer.Serialize(valeur, OptionsSignature);
}
