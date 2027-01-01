// <copyright file="RatingSettingsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The body of the policy (PUT).</summary>
public sealed record RatingSettingsInput
{
    /// <summary>Gets the on-time-in-full weight.</summary>
    public int? WeightOtif { get; init; }

    /// <summary>Gets the quality weight.</summary>
    public int? WeightQuality { get; init; }

    /// <summary>Gets the price weight.</summary>
    public int? WeightPrice { get; init; }

    /// <summary>Gets the compliance weight.</summary>
    public int? WeightCompliance { get; init; }

    /// <summary>Gets the lowest accepted score.</summary>
    public decimal? MinimumScore { get; init; }

    /// <summary>Gets the score of tier A.</summary>
    public int? TierAThreshold { get; init; }

    /// <summary>Gets the score of tier B.</summary>
    public int? TierBThreshold { get; init; }

    /// <summary>Gets the score of tier C.</summary>
    public int? TierCThreshold { get; init; }

    /// <summary>Gets the mode at order creation.</summary>
    public string? BlockModeCreate { get; init; }

    /// <summary>Gets the mode at approval.</summary>
    public string? BlockModeApprove { get; init; }

    /// <summary>Gets the mode at issue.</summary>
    public string? BlockModeIssue { get; init; }

    /// <summary>Gets the mode at payment.</summary>
    public string? BlockModePayment { get; init; }

    /// <summary>Gets whether certificates block.</summary>
    public bool? BlockOnCertifications { get; init; }

    /// <summary>Gets whether the rating blocks.</summary>
    public bool? BlockOnRating { get; init; }

    /// <summary>Gets whether the status blocks.</summary>
    public bool? BlockOnStatus { get; init; }

    /// <summary>Gets the warning days.</summary>
    public IReadOnlyList<int>? AlertDays { get; init; }

    /// <summary>Gets the delivery tolerance in days.</summary>
    public int? OtifToleranceDays { get; init; }

    /// <summary>Gets the quantity tolerance.</summary>
    public decimal? OtifTolerancePercent { get; init; }

    /// <summary>Gets the months the rating looks back.</summary>
    public int? EvaluationMonths { get; init; }
}
