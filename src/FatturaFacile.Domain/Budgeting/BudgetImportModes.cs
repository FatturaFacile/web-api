// <copyright file="BudgetImportModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>How an import writes into the version.</summary>
public static class BudgetImportModes
{
    /// <summary>Empties the version first.</summary>
    public const string Replace = "replace";

    /// <summary>Overwrites only the cells of the file.</summary>
    public const string Merge = "merge";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [Replace, Merge];
}
