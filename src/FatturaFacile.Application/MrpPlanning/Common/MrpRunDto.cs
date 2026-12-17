// <copyright file="MrpRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>A run.</summary>
public sealed record MrpRunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run code.</summary>
    public string RunCode { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the run mode.</summary>
    public string RunMode { get; init; } = string.Empty;

    /// <summary>Gets the horizon.</summary>
    public int PlanningHorizonDays { get; init; }

    /// <summary>Gets the capacity mode.</summary>
    public string CapacitySchedulingMode { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string SchedulingDirection { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether customs days apply.</summary>
    public bool IncludeCrossBorderCustomsLeadTime { get; init; }

    /// <summary>Gets a value indicating whether shutdowns apply.</summary>
    public bool ApplySupplierShutdownCalendars { get; init; }

    /// <summary>Gets the start.</summary>
    public DateTime StartedAt { get; init; }

    /// <summary>Gets the end.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the duration.</summary>
    public int? ExecutionDurationMs { get; init; }

    /// <summary>Gets the figures.</summary>
    public MrpRunMetrics SummaryMetrics { get; init; } = new();

    /// <summary>Gets the failure.</summary>
    public string? ErrorMessage { get; init; }
}
