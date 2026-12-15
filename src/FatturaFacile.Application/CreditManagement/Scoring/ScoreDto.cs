// <copyright file="ScoreDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>The score of a customer.</summary>
public sealed record ScoreDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the weighted score.</summary>
    public decimal Score { get; init; }

    /// <summary>Gets the rating band.</summary>
    public Guid? RatingBandId { get; init; }

    /// <summary>Gets the rating.</summary>
    public string Rating { get; init; } = string.Empty;

    /// <summary>Gets the risk level.</summary>
    public string RiskLevel { get; init; } = string.Empty;

    /// <summary>Gets the factor by factor breakdown.</summary>
    public IReadOnlyList<ScoreBreakdownLineDto> Breakdown { get; init; } = [];

    /// <summary>Gets the day of the scoring.</summary>
    public DateOnly ScoredOn { get; init; }

    /// <summary>Gets the user who ran the scoring.</summary>
    public Guid? ScoredBy { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; init; }
}
