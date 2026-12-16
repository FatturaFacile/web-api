// <copyright file="LeversInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>The levers of a what-if scenario as a form sends them: every lever is optional.</summary>
public sealed record LeversInput
{
    /// <summary>Gets the days the delayed collections slip (0 to 180).</summary>
    public Optional<int?> CollectionDelayDays { get; init; }

    /// <summary>Gets the share of the collections that slips, in percent (0 to 100).</summary>
    public Optional<int?> CollectionDelaySharePercent { get; init; }

    /// <summary>Gets the change of the inflows, in percent (-100 to 100).</summary>
    public Optional<decimal?> InflowChangePercent { get; init; }

    /// <summary>Gets the change of the outflows, in percent (-100 to 300).</summary>
    public Optional<decimal?> OutflowChangePercent { get; init; }

    /// <summary>Gets the increase of the raw material costs, in percent (0 to 300).</summary>
    public Optional<decimal?> RawMaterialIncreasePercent { get; init; }

    /// <summary>Gets the days the investments are brought forward (0 to 365).</summary>
    public Optional<int?> CapexAccelerationDays { get; init; }

    /// <summary>Gets the change of the investments, in percent (-100 to 300).</summary>
    public Optional<decimal?> CapexChangePercent { get; init; }

    /// <summary>Gets the amount of the additional financing.</summary>
    public Optional<decimal?> AdditionalFinancingAmount { get; init; }

    /// <summary>Gets the day the additional financing arrives.</summary>
    public Optional<DateOnly?> AdditionalFinancingDate { get; init; }

    /// <summary>Gets a value indicating whether the form sent no lever at all.</summary>
    public bool IsEmpty => this == new LeversInput();
}
