// <copyright file="MrpGanttBlockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>A block of the Gantt.</summary>
public sealed record MrpGanttBlockDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the proposal.</summary>
    public Guid ProposalId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the proposal status.</summary>
    public string? ProposalStatus { get; init; }

    /// <summary>Gets the exceptions.</summary>
    public IReadOnlyList<string> ExceptionMessages { get; init; } = [];

    /// <summary>Gets the sequence.</summary>
    public int OperationSequence { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the minutes.</summary>
    public int Minutes { get; init; }

    /// <summary>Gets the daily minutes.</summary>
    public IReadOnlyList<MrpSegment> Segments { get; init; } = [];

    /// <summary>Gets a value indicating whether placed by hand.</summary>
    public bool IsManual { get; init; }

    /// <summary>Gets the routing work center.</summary>
    public Guid? OriginalWorkCenterId { get; init; }
}
