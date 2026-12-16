// <copyright file="ParallelScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>
/// The multi-year comparison of the statutory book and the tax book of an asset (Laravel "ParallelDepreciationScheduleService::compare"):
/// the charges already calculated and the projected ones, the temporary differences and the Italian incentive schedule.
/// </summary>
public sealed record ParallelScheduleDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string AssetNumber { get; init; } = string.Empty;

    /// <summary>Gets the fiscal jurisdiction.</summary>
    public string? FiscalJurisdiction { get; init; }

    /// <summary>Gets the period type of the rows.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the parameters of the two books.</summary>
    public ParallelBooksDto Books { get; init; } = new();

    /// <summary>Gets the incentive of the asset.</summary>
    public IncentiveSummary Incentive { get; init; } = new();

    /// <summary>Gets the periods.</summary>
    public IReadOnlyList<ParallelRowDto> Rows { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public ParallelTotalsDto Totals { get; init; } = new();
}
