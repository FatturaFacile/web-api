// <copyright file="MrpGanttWorkCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>A row of the Gantt.</summary>
public sealed record MrpGanttWorkCenterDto
{
    /// <summary>Gets the work center.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the alternatives.</summary>
    public IReadOnlyList<Guid> AlternativeWorkCenterIds { get; init; } = [];

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<MrpGanttBucketDto> Buckets { get; init; } = [];

    /// <summary>Gets the blocks.</summary>
    public IReadOnlyList<MrpGanttBlockDto> Blocks { get; init; } = [];
}
