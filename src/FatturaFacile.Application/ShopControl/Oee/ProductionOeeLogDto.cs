// <copyright file="ProductionOeeLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>A production execution log.</summary>
public sealed record ProductionOeeLogDto
{
    /// <summary>Gets the log.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the machine.</summary>
    public Guid? MachineCenterId { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the start.</summary>
    public DateTime PeriodStart { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTime PeriodEnd { get; init; }

    /// <summary>Gets the planned downtime.</summary>
    public decimal PlannedDowntimeMinutes { get; init; }

    /// <summary>Gets the unplanned downtime.</summary>
    public decimal UnplannedDowntimeMinutes { get; init; }

    /// <summary>Gets the loss category.</summary>
    public string? LossCategory { get; init; }

    /// <summary>Gets the good units.</summary>
    public decimal GoodUnits { get; init; }

    /// <summary>Gets the scrapped units.</summary>
    public decimal ScrapUnits { get; init; }

    /// <summary>Gets the reworked units.</summary>
    public decimal ReworkUnits { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
