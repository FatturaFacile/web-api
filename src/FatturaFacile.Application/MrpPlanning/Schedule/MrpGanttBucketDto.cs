// <copyright file="MrpGanttBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>A day of a work center.</summary>
public sealed record MrpGanttBucketDto
{
    /// <summary>Gets the day.</summary>
    public DateOnly BucketDate { get; init; }

    /// <summary>Gets the available minutes.</summary>
    public int AvailableMinutes { get; init; }

    /// <summary>Gets the loaded minutes.</summary>
    public int LoadedMinutes { get; init; }

    /// <summary>Gets the load.</summary>
    public decimal LoadPercentage { get; init; }

    /// <summary>Gets a value indicating whether overloaded.</summary>
    public bool IsOverloaded { get; init; }

    /// <summary>Gets the proposals.</summary>
    public IReadOnlyList<Guid> AssignedProposalIds { get; init; } = [];
}
