// <copyright file="ScoreBreakdownLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>The part of one scorecard factor in a score; the figures are decimal strings with two decimals.</summary>
public sealed record ScoreBreakdownLineDto
{
    /// <summary>Gets the factor.</summary>
    public Guid FactorId { get; init; }

    /// <summary>Gets the code of the factor.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name of the factor.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the source of the sub-score.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets the weight the score was computed with.</summary>
    public string Weight { get; init; } = string.Empty;

    /// <summary>Gets the measured value, when the source has one.</summary>
    public string? RawValue { get; init; }

    /// <summary>Gets the 0-100 sub-score.</summary>
    public string SubScore { get; init; } = string.Empty;

    /// <summary>Gets the weight times the sub-score.</summary>
    public string Contribution { get; init; } = string.Empty;
}
