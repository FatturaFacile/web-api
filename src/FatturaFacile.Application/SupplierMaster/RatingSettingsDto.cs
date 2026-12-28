// <copyright file="RatingSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rating and block policy of the company.</summary>
/// <param name="WeightOtif">The on-time-in-full weight.</param>
/// <param name="WeightQuality">The quality weight.</param>
/// <param name="WeightPrice">The price weight.</param>
/// <param name="WeightCompliance">The compliance weight.</param>
/// <param name="MinimumScore">The lowest accepted score.</param>
/// <param name="TierAThreshold">The score of tier A.</param>
/// <param name="TierBThreshold">The score of tier B.</param>
/// <param name="TierCThreshold">The score of tier C.</param>
/// <param name="BlockModeCreate">The mode at order creation.</param>
/// <param name="BlockModeApprove">The mode at approval.</param>
/// <param name="BlockModeIssue">The mode at issue.</param>
/// <param name="BlockModePayment">The mode at payment.</param>
/// <param name="BlockOnCertifications">Whether certificates block.</param>
/// <param name="BlockOnRating">Whether the rating blocks.</param>
/// <param name="BlockOnStatus">Whether the status blocks.</param>
/// <param name="AlertDays">The days before an expiry to warn.</param>
/// <param name="OtifToleranceDays">The delivery tolerance in days.</param>
/// <param name="OtifTolerancePercent">The quantity tolerance.</param>
/// <param name="EvaluationMonths">The months the rating looks back.</param>
public sealed record RatingSettingsDto(
    int WeightOtif,
    int WeightQuality,
    int WeightPrice,
    int WeightCompliance,
    decimal MinimumScore,
    int TierAThreshold,
    int TierBThreshold,
    int TierCThreshold,
    string BlockModeCreate,
    string BlockModeApprove,
    string BlockModeIssue,
    string BlockModePayment,
    bool BlockOnCertifications,
    bool BlockOnRating,
    bool BlockOnStatus,
    IReadOnlyList<int> AlertDays,
    int OtifToleranceDays,
    decimal OtifTolerancePercent,
    int EvaluationMonths)
{
    /// <summary>Maps the settings.</summary>
    /// <param name="s">The settings.</param>
    /// <returns>The view.</returns>
    public static RatingSettingsDto From(SupplierRatingSettings s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return new RatingSettingsDto(
            s.WeightOtif,
            s.WeightQuality,
            s.WeightPrice,
            s.WeightCompliance,
            s.MinimumScore,
            s.TierAThreshold,
            s.TierBThreshold,
            s.TierCThreshold,
            s.BlockModeCreate,
            s.BlockModeApprove,
            s.BlockModeIssue,
            s.BlockModePayment,
            s.BlockOnCertifications,
            s.BlockOnRating,
            s.BlockOnStatus,
            [.. s.AlertDays.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(d => int.Parse(d, CultureInfo.InvariantCulture))],
            s.OtifToleranceDays,
            s.OtifTolerancePercent,
            s.EvaluationMonths);
    }
}
