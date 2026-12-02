namespace Wade.Modules.Referentiels.Domaine;

/// <summary>Cycle de vie d'une version de référentiel (C15, G03).</summary>
public enum StatutReferentiel
{
    Brouillon,
    EnSimulation,
    Publie,
    Remplace,
}

/// <summary>Niveau d'un champ du registre (colonne « niveau » de registre-champs.csv).</summary>
public enum NiveauChamp
{
    Organisation,
    Traitement,
}

/// <summary>Les 12 types de champ de registre-champs.csv.</summary>
public enum TypeChamp
{
    Texte,
    TexteLong,
    Booleen,
    Date,
    Liste,
    ListeMultiple,
    Tranche,
    Tableau,
    Fichier,
    Fichiers,
    Courriel,
    Telephone,
}

/// <summary>Caractère d'un champ par juridiction : O, R ou C (registre-champs.csv).</summary>
public enum Exigence
{
    Obligatoire,
    Recommande,
    Conditionnel,
}
