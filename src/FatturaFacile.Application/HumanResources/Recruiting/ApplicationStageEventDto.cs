// <copyright file="ApplicationStageEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The entry of an application in a stage.</summary>
public sealed record ApplicationStageEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the stage.</summary>
    public Guid PipelineStageId { get; init; }

    /// <summary>Gets the user who moved the application.</summary>
    public Guid? ActorId { get; init; }

    /// <summary>Gets the instant the application entered the stage.</summary>
    public DateTime OccurredAt { get; init; }
}
