// <copyright file="CandidateHistoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>One step of the history of a candidate application.</summary>
public sealed record CandidateHistoryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the stage left, or null for the first entry.</summary>
    public string? FromStage { get; init; }

    /// <summary>Gets the stage reached.</summary>
    public string ToStage { get; init; } = string.Empty;

    /// <summary>Gets the user who moved the application.</summary>
    public Guid? ActorUserId { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets when the move happened.</summary>
    public DateTime? CreatedAt { get; init; }
}
