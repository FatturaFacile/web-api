// <copyright file="RatingBandDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>A rating band of the credit scorecard.</summary>
public sealed record RatingBandDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the rating code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the lowest score.</summary>
    public decimal MinScore { get; init; }

    /// <summary>Gets the highest score.</summary>
    public decimal MaxScore { get; init; }

    /// <summary>Gets the risk level.</summary>
    public string RiskLevel { get; init; } = string.Empty;

    /// <summary>Gets the multiplier of the quarterly turnover.</summary>
    public decimal LimitMultiplier { get; init; }

    /// <summary>Gets the ceiling of the proposed limit.</summary>
    public decimal LimitCeiling { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
