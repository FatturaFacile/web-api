// <copyright file="JobApplicationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A job application; the detail also carries the stage history and the interview notes.</summary>
public sealed record JobApplicationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the posting applied for.</summary>
    public Guid JobPostingId { get; init; }

    /// <summary>Gets the stage the application is in.</summary>
    public Guid PipelineStageId { get; init; }

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>Gets the last name.</summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>Gets the e-mail address.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>Gets the phone number.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the cover note.</summary>
    public string? CoverNote { get; init; }

    /// <summary>Gets where the application came from.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the status: active, hired, rejected or withdrawn.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the day until the candidate consents to stay in the pool.</summary>
    public DateOnly? ConsentUntil { get; init; }

    /// <summary>Gets the day the application has to be erased by.</summary>
    public DateOnly? RetentionUntil { get; init; }

    /// <summary>Gets the instant the application was decided.</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets the employee the candidate became.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the instant the application was received.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the stage the application is in.</summary>
    public PipelineStageDto? Stage { get; init; }

    /// <summary>Gets the stage history, oldest first; only the detail carries it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ApplicationStageEventDto>? StageEvents { get; init; }

    /// <summary>Gets the interview notes, oldest first; only the detail carries them.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<InterviewNoteDto>? InterviewNotes { get; init; }
}
