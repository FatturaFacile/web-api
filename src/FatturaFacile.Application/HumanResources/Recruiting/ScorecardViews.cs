// <copyright file="ScorecardViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Builds the views of interview scorecards and reads and writes their criteria.</summary>
public static class ScorecardViews
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Shows a scorecard.</summary>
    /// <param name="scorecard">The scorecard.</param>
    /// <returns>The view.</returns>
    public static InterviewScorecardDto ScorecardOf(InterviewScorecard scorecard)
    {
        ArgumentNullException.ThrowIfNull(scorecard);
        return new InterviewScorecardDto
        {
            Id = scorecard.Id,
            ApplicationId = scorecard.CandidateApplicationId,
            InterviewerUserId = scorecard.InterviewerUserId,
            InterviewerName = scorecard.InterviewerName,
            Stage = scorecard.Stage,
            CriteriaScores = Criteria(scorecard.CriteriaScores),
            OverallScore = Math.Round(scorecard.OverallScore, 2, MidpointRounding.AwayFromZero),
            Recommendation = scorecard.Recommendation,
            Notes = scorecard.Notes,
            InterviewedAt = scorecard.InterviewedAt,
            CreatedAt = scorecard.CreatedAt,
            UpdatedAt = scorecard.UpdatedAt,
        };
    }

    /// <summary>Writes the criteria of a scorecard as stored.</summary>
    /// <param name="criteria">The criteria.</param>
    /// <returns>The JSON array.</returns>
    public static string Serialize(IReadOnlyList<ScorecardCriterionDto> criteria) => JsonSerializer.Serialize(criteria, Options);

    /// <summary>Reads the stored criteria of a scorecard.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The criteria, empty when the text is not valid.</returns>
    public static IReadOnlyList<ScorecardCriterionDto> Criteria(string? json)
    {
        try
        {
            return string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<ScorecardCriterionDto>>(json, Options) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
