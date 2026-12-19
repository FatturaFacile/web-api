// <copyright file="InterviewNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The note of an interviewer about a candidate.</summary>
public sealed record InterviewNoteDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the application.</summary>
    public Guid JobApplicationId { get; init; }

    /// <summary>Gets the user who wrote the note.</summary>
    public Guid? InterviewerId { get; init; }

    /// <summary>Gets the instant of the interview.</summary>
    public DateTime? InterviewedAt { get; init; }

    /// <summary>Gets the rating, from 1 to 5.</summary>
    public int? Rating { get; init; }

    /// <summary>Gets the note.</summary>
    public string Note { get; init; } = string.Empty;

    /// <summary>Gets the instant the note was written.</summary>
    public DateTime? CreatedAt { get; init; }
}
