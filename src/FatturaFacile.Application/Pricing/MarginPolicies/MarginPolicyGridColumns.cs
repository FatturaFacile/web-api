// <copyright file="MarginPolicyGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Pricing;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// The columns of the margin policy grid.
/// </summary>
public static class MarginPolicyGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<MarginPolicy> Map { get; } = new GridColumnMap<MarginPolicy>()
        .Add("id", p => p.Id)
        .Add("scope", p => p.Scope)
        .Add("scope_id", p => p.ScopeId)
        .Add("min_margin_percent", p => p.MinMarginPercent)
        .Add("cost_basis", p => p.CostBasis)
        .Add("block_on_violation", p => p.BlockOnViolation)
        .Add("created_at", p => p.CreatedAt);
}
