// <copyright file="ScorecardCriterionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The score of one criterion of an interview scorecard.</summary>
public sealed record ScorecardCriterionDto
{
    /// <summary>Gets the criterion.</summary>
    public string Criterion { get; init; } = string.Empty;

    /// <summary>Gets the score from 1 to 5.</summary>
    public int Score { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }
}
