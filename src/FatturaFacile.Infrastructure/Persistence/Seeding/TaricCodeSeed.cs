// <copyright file="TaricCodeSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>A customs tariff code of the embedded file "customs-origin-reference.json".</summary>
public sealed record TaricCodeSeed
{
    /// <summary>Gets the code (6, 8 or 10 digits).</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the descriptions by language.</summary>
    public IReadOnlyDictionary<string, string?> Description { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the supplementary unit.</summary>
    public string? SupplementaryUnit { get; init; }

    /// <summary>Gets the notes on the duty rate.</summary>
    public string? DutyRateNotes { get; init; }

    /// <summary>Gets the ad valorem duty rate in percent, a decimal string.</summary>
    public string? DutyRatePercent { get; init; }

    /// <summary>Gets the tariff measures.</summary>
    public IReadOnlyList<TaricMeasure> Measures { get; init; } = [];
}
