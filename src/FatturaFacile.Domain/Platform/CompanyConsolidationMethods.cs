// <copyright file="CompanyConsolidationMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>How a company enters the consolidation of its group (column "companies.consolidation_method").</summary>
public static class CompanyConsolidationMethods
{
    /// <summary>Line by line consolidation, the default.</summary>
    public const string Full = "full";

    /// <summary>Consolidation in proportion to the ownership.</summary>
    public const string Proportional = "proportional";

    /// <summary>Equity method.</summary>
    public const string Equity = "equity";

    /// <summary>Gets every method.</summary>
    public static IReadOnlyList<string> All { get; } = [Full, Proportional, Equity];
}
