// <copyright file="GetLimitProposalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Handles <see cref="GetLimitProposalQuery"/>.</summary>
/// <param name="history">The stored scores.</param>
/// <param name="bands">The bands.</param>
/// <param name="source">The customer reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetLimitProposalQueryHandler(ScoreHistory history, IRepository<CreditRatingBand> bands, CustomerScoringSource source, ITenantCalendar calendar)
    : IRequestHandler<GetLimitProposalQuery, LimitProposalDto>
{
    /// <inheritdoc/>
    public Task<LimitProposalDto> Handle(GetLimitProposalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LimitProposalDto> HandleCoreAsync(GetLimitProposalQuery request, CancellationToken cancellationToken)
    {
        await source.EnsureCustomerAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var score = await history.LatestAsync(request.CustomerId, cancellationToken).ConfigureAwait(false);
        var band = score?.RatingBandId is { } bandId ? await bands.GetByIdAsync(bandId, cancellationToken).ConfigureAwait(false) : null;
        if (score is null || band is null)
        {
            throw CreditManagementErrors.ScoreMissing();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var turnover = source.Turnover(request.CustomerId, today.AddYears(-1).AddDays(1), today);
        var quarterly = LimitProposalCalculator.Quarterly(turnover);
        return new LimitProposalDto
        {
            ScoreId = score.Id,
            Rating = score.Rating,
            Score = score.Score,
            RiskLevel = score.RiskLevel,
            QuarterlyTurnover = quarterly,
            ProposedLimit = LimitProposalCalculator.Propose(quarterly, band),
            CurrentLimit = await source.CurrentLimitAsync(request.CustomerId, today, cancellationToken).ConfigureAwait(false),
        };
    }
}
