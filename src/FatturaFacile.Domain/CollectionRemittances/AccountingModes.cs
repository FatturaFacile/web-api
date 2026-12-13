// <copyright file="AccountingModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>When a remittance is booked and who keeps the risk.</summary>
public static class AccountingModes
{
    /// <summary>Booked when collected.</summary>
    public const string AfterCollection = "AFTER_COLLECTION";

    /// <summary>"Salvo buon fine".</summary>
    public const string SubjectToCollection = "SUBJECT_TO_COLLECTION";

    /// <summary>Cession without recourse.</summary>
    public const string ProSoluto = "PRO_SOLUTO";

    /// <summary>Cession with recourse.</summary>
    public const string ProSolvendo = "PRO_SOLVENDO";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [AfterCollection, SubjectToCollection, ProSoluto, ProSolvendo];
}
