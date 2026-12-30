// <copyright file="CandidateCardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A candidate application as a card of the recruiting board.</summary>
public record CandidateCardDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reference of the application.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the job opening.</summary>
    public Guid JobOpeningId { get; init; }

    /// <summary>Gets the title of the job opening.</summary>
    public string? JobOpeningTitle { get; init; }

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>Gets the last name.</summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>Gets the full name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the e-mail address.</summary>
    public string? Email { get; init; }

    /// <summary>Gets the phone number.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the stage.</summary>
    public string Stage { get; init; } = string.Empty;

    /// <summary>Gets the instant the application entered the stage.</summary>
    public DateTime? StageEnteredAt { get; init; }

    /// <summary>Gets the position of the card in its column.</summary>
    public int BoardPosition { get; init; }

    /// <summary>Gets where the application came from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the parse status of the CV.</summary>
    public string CvParseStatus { get; init; } = string.Empty;

    /// <summary>Gets the skills read from the CV.</summary>
    public IReadOnlyList<string> Skills { get; init; } = [];

    /// <summary>Gets the average score of the interview scorecards.</summary>
    public decimal? AverageScore { get; init; }

    /// <summary>Gets the number of interview scorecards.</summary>
    public int ScorecardsCount { get; init; }

    /// <summary>Gets the instant the consent ends.</summary>
    public DateTime? PrivacyConsentExpiresAt { get; init; }

    /// <summary>Gets a value indicating whether the personal data were erased.</summary>
    public bool IsAnonymized { get; init; }

    /// <summary>Gets the instant the application was received.</summary>
    public DateTime? CreatedAt { get; init; }
}
