// <copyright file="RosterPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A weekly or monthly roster.</summary>
public sealed record RosterPeriodDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the location or department.</summary>
    public Guid? LocationOrDepartmentId { get; init; }

    /// <summary>Gets the production line.</summary>
    public Guid? ProductionLineId { get; init; }

    /// <summary>Gets the length of the period.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the labour-law regime.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the moment the roster was published.</summary>
    public DateTime? PublishedAt { get; init; }

    /// <summary>Gets the moment the roster was locked.</summary>
    public DateTime? LockedAt { get; init; }
}
