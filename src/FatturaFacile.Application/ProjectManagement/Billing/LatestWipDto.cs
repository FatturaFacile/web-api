// <copyright file="LatestWipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The latest work in progress valuation of a project.</summary>
public sealed record LatestWipDto
{
    /// <summary>Gets the valuation date.</summary>
    public DateOnly AsOfDate { get; init; }

    /// <summary>Gets the percentage of completion.</summary>
    public decimal PocPct { get; init; }

    /// <summary>Gets the accrued work in progress (contract asset).</summary>
    public decimal AccruedWipAssetAmount { get; init; }

    /// <summary>Gets the deferred revenue (contract liability).</summary>
    public decimal DeferredRevenueLiabilityAmount { get; init; }

    /// <summary>Gets the standard applied.</summary>
    public string StandardApplied { get; init; } = string.Empty;

    /// <summary>Gets the nature of the position: contract_liability or contract_asset.</summary>
    public string Nature { get; init; } = string.Empty;
}
