// <copyright file="LatestWipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The latest period-end work in progress valuation run of a project.</summary>
public sealed record LatestWipDto
{
    /// <summary>Gets the period end of the run.</summary>
    public DateOnly PeriodEndDate { get; init; }

    /// <summary>Gets the revenue recognised to date.</summary>
    public decimal RecognizedRevenueToDate { get; init; }

    /// <summary>Gets the revenue billed to date.</summary>
    public decimal BilledToDate { get; init; }

    /// <summary>Gets the contract asset (positive) or the contract liability (negative).</summary>
    public decimal WipAssetOrDeferredRevenueDiff { get; init; }

    /// <summary>Gets the nature of the position: contract_liability or contract_asset.</summary>
    public string Nature { get; init; } = string.Empty;
}
