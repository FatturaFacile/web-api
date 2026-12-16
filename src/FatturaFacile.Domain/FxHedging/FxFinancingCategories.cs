// <copyright file="FxFinancingCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The categories of financing a safe harbour rate is published for.</summary>
public static class FxFinancingCategories
{
    /// <summary>Operational financing.</summary>
    public const string Operational = "operational";

    /// <summary>Real estate financing.</summary>
    public const string RealEstate = "real_estate";

    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = [Operational, RealEstate];
}
