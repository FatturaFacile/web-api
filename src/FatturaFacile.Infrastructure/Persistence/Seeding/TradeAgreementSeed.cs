// <copyright file="TradeAgreementSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>A free trade agreement of the embedded file "customs-origin-reference.json".</summary>
public sealed record TradeAgreementSeed
{
    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the names by language.</summary>
    public IReadOnlyDictionary<string, string?> Name { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the partner countries.</summary>
    public IReadOnlyList<string> PartnerCountries { get; init; } = [];

    /// <summary>Gets the value threshold in euro.</summary>
    public decimal? ValueThresholdEur { get; init; }

    /// <summary>Gets the value threshold in Swiss francs.</summary>
    public decimal? ValueThresholdChf { get; init; }

    /// <summary>Gets the accepted proofs of origin.</summary>
    public IReadOnlyList<string> ProofTypes { get; init; } = [];

    /// <summary>Gets a value indicating whether approved exporters are recognized.</summary>
    public bool SupportsApprovedExporter { get; init; }

    /// <summary>Gets a value indicating whether REX registered exporters are recognized.</summary>
    public bool SupportsRex { get; init; }

    /// <summary>Gets the declaration texts by language for exporters with an authorization.</summary>
    public IReadOnlyDictionary<string, string?> DeclarationTemplates { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the declaration texts by language for exporters without an authorization.</summary>
    public IReadOnlyDictionary<string, string?> DeclarationTemplatesNoAuth { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether the agreement is in use.</summary>
    public bool IsActive { get; init; }
}
