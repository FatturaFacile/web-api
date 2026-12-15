// <copyright file="LimitProposalCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Works out the credit limit a rating band supports (Laravel "CreditScoringService::proposeLimit").</summary>
public static class LimitProposalCalculator
{
    private const decimal QuartersPerYear = 4m;
    private const decimal Step = 100m;

    /// <summary>Gets a quarter of the turnover of the last twelve months, rounded to cents.</summary>
    /// <param name="turnover">The turnover of the last twelve months.</param>
    /// <returns>The quarterly turnover.</returns>
    public static decimal Quarterly(decimal turnover) => ScoreCalculator.Round2(turnover / QuartersPerYear);

    /// <summary>Gets the proposed limit: the quarterly turnover times the multiplier of the band, capped by its ceiling and rounded down to the hundred.</summary>
    /// <param name="quarterlyTurnover">The quarterly turnover.</param>
    /// <param name="band">The rating band of the latest score.</param>
    /// <returns>The proposed limit.</returns>
    public static decimal Propose(decimal quarterlyTurnover, CreditRatingBand band)
    {
        ArgumentNullException.ThrowIfNull(band);
        var raw = ScoreCalculator.Round2(quarterlyTurnover * band.LimitMultiplier);
        var capped = Math.Min(raw, band.LimitCeiling);
        return Math.Floor(capped / Step) * Step;
    }
}
