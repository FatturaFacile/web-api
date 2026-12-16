// <copyright file="LeversDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>The levers of a what-if scenario as the API writes them: percentages and amounts as decimal strings (Laravel "Levers::toArray").</summary>
public sealed record LeversDto
{
    /// <summary>Gets the days the delayed collections slip.</summary>
    public int CollectionDelayDays { get; init; }

    /// <summary>Gets the share of the collections that slips, in percent.</summary>
    public int CollectionDelaySharePercent { get; init; } = 100;

    /// <summary>Gets the change of the inflows, in percent.</summary>
    public string InflowChangePercent { get; init; } = "0.00";

    /// <summary>Gets the change of the outflows, in percent.</summary>
    public string OutflowChangePercent { get; init; } = "0.00";

    /// <summary>Gets the increase of the raw material costs, in percent.</summary>
    public string RawMaterialIncreasePercent { get; init; } = "0.00";

    /// <summary>Gets the days the investments are brought forward.</summary>
    public int CapexAccelerationDays { get; init; }

    /// <summary>Gets the change of the investments, in percent.</summary>
    public string CapexChangePercent { get; init; } = "0.00";

    /// <summary>Gets the amount of the additional financing.</summary>
    public string AdditionalFinancingAmount { get; init; } = "0.00";

    /// <summary>Gets the day the additional financing arrives ("yyyy-MM-dd").</summary>
    public string? AdditionalFinancingDate { get; init; }
}
