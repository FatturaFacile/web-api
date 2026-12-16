// <copyright file="DerivationResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>What the derivation rules would give to a posting line (Laravel "AnalyticalPostingService::testDerivation").</summary>
public sealed record DerivationResultDto
{
    /// <summary>Gets the resolved dimensions by name: cost_center_id, profit_center_id, project_id, product_line_id and cost_element_type.</summary>
    public IReadOnlyDictionary<string, string?> Dimensions { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);

    /// <summary>Gets how each resolved dimension was found (MANUAL, RULE or MASTER_DEFAULT), by dimension name.</summary>
    public IReadOnlyDictionary<string, string> Provenance { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the strongest source among the dimensions.</summary>
    public string Source { get; init; } = DerivationEngine.Manual;

    /// <summary>Gets the rules that supplied at least one dimension.</summary>
    public IReadOnlyList<Guid> RuleIds { get; init; } = [];
}
