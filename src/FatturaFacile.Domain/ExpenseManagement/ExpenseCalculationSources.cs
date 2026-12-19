// <copyright file="ExpenseCalculationSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>Where the rate of a mileage claim comes from.</summary>
public static class ExpenseCalculationSources
{
    /// <summary>The TCS table (Switzerland).</summary>
    public const string ChTcs = "CH_TCS";

    /// <summary>The expense regulation of the company (Switzerland).</summary>
    public const string ChSpesenreglement = "CH_SPESENREGLEMENT";

    /// <summary>The ACI tables (Italy).</summary>
    public const string ItAciTable = "IT_ACI_TABLE";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [ChTcs, ChSpesenreglement, ItAciTable];
}
