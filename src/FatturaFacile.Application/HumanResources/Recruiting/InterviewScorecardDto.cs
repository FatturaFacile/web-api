// <copyright file="InterviewScorecardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>An interview scorecard.</summary>
public sealed record InterviewScorecardDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the candidate application.</summary>
    public Guid ApplicationId { get; init; }

    /// <summary>Gets the interviewer.</summary>
    public Guid InterviewerUserId { get; init; }

    /// <summary>Gets the name of the interviewer.</summary>
    public string? InterviewerName { get; init; }

    /// <summary>Gets the interview stage.</summary>
    public string Stage { get; init; } = string.Empty;

    /// <summary>Gets the scores by criterion.</summary>
    public IReadOnlyList<ScorecardCriterionDto> CriteriaScores { get; init; } = [];

    /// <summary>Gets the mean of the scores.</summary>
    public decimal OverallScore { get; init; }

    /// <summary>Gets the recommendation.</summary>
    public string Recommendation { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when the interview took place.</summary>
    public DateTime? InterviewedAt { get; init; }

    /// <summary>Gets when the scorecard was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the scorecard was changed last.</summary>
    public DateTime? UpdatedAt { get; init; }
}
