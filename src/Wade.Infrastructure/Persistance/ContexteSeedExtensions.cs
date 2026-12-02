using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Wade.SharedKernel.Seeding;

namespace Wade.Infrastructure.Persistance;

public static class ContexteSeedExtensions
{
    /// <summary>
    /// Ouvre le DbContext d'un module sur la connexion du seeder et l'inscrit dans sa transaction :
    /// toutes les écritures du seeder sont validées ou annulées ensemble.
    /// </summary>
    public static async Task<T> OuvrirAsync<T>(this ContexteSeed contexte, Func<DbConnection, T> creer, CancellationToken annulation)
        where T : DbContext
    {
        var db = creer(contexte.Connexion);
        await db.Database.UseTransactionAsync(contexte.Transaction, annulation);
        return db;
    }
}
