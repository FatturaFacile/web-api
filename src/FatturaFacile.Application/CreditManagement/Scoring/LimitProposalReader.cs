// <copyright file="LimitProposalReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Works out the credit limit the latest score of a customer supports (Laravel "CreditScoringService::proposeLimit").</summary>
/// <param name="history">The stored scores.</param>
/// <param name="bands">The bands.</param>
/// <param name="source">The customer reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class LimitProposalReader(ScoreHistory history, IRepository<CreditRatingBand> bands, CustomerScoringSource source, ITenantCalendar calendar)
{
    /// <summary>Works out the proposal for a customer that exists.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal, or <see langword="null"/> when the customer was never scored or its band no longer exists.</returns>
    public async Task<LimitProposalDto?> ProposeAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var score = await history.LatestAsync(customerId, cancellationToken).ConfigureAwait(false);
        var band = score?.RatingBandId is { } bandId ? await bands.GetByIdAsync(bandId, cancellationToken).ConfigureAwait(false) : null;
        if (score is null || band is null)
        {
            return null;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var turnover = source.Turnover(customerId, today.AddYears(-1).AddDays(1), today);
        var quarterly = LimitProposalCalculator.Quarterly(turnover);
        return new LimitProposalDto
        {
            ScoreId = score.Id,
            Rating = score.Rating,
            Score = score.Score,
            RiskLevel = score.RiskLevel,
            QuarterlyTurnover = quarterly,
            ProposedLimit = LimitProposalCalculator.Propose(quarterly, band),
            CurrentLimit = await source.CurrentLimitAsync(customerId, today, cancellationToken).ConfigureAwait(false),
        };
    }
}
