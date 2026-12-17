// <copyright file="MrpBlockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>A schedule block.</summary>
public sealed record MrpBlockDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run.</summary>
    public Guid MrpRunId { get; init; }

    /// <summary>Gets the proposal.</summary>
    public Guid ProposalId { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid WorkCenterId { get; init; }

    /// <summary>Gets the routing work center.</summary>
    public Guid? OriginalWorkCenterId { get; init; }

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
}
