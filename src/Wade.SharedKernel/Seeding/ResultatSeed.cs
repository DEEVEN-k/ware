namespace Wade.SharedKernel.Seeding;

/// <summary>Bilan d'un seeder : lignes créées, modifiées, inchangées, et avertissements.</summary>
public sealed class ResultatSeed
{
    public int Crees { get; private set; }
    public int Modifies { get; private set; }
    public int Inchanges { get; private set; }
    public List<string> Avertissements { get; } = [];

    public void Cree(int n = 1) => Crees += n;
    public void Modifie(int n = 1) => Modifies += n;
    public void Inchange(int n = 1) => Inchanges += n;
    public void Avertir(string message) => Avertissements.Add(message);

    public void Cumuler(ResultatSeed autre)
    {
        Crees += autre.Crees;
        Modifies += autre.Modifies;
        Inchanges += autre.Inchanges;
        Avertissements.AddRange(autre.Avertissements);
    }

    public override string ToString() => $"{Crees} créé(s), {Modifies} modifié(s), {Inchanges} inchangé(s)";
}
