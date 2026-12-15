// <copyright file="CreateScoreCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Handles <see cref="CreateScoreCommand"/>.</summary>
/// <param name="factors">The factors.</param>
/// <param name="bands">The bands.</param>
/// <param name="scores">The scores.</param>
/// <param name="source">The customer reader.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateScoreCommandHandler(
    IRepository<CreditScorecardFactor> factors,
    IRepository<CreditRatingBand> bands,
    IRepository<CreditScore> scores,
    CustomerScoringSource source,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateScoreCommand, ScoreDto>
{
    /// <inheritdoc/>
    public Task<ScoreDto> Handle(CreateScoreCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScoreDto> HandleCoreAsync(CreateScoreCommand request, CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId.Value!.Value;
        await source.EnsureCustomerAsync(customerId, cancellationToken).ConfigureAwait(false);
        var active = (await factors.ListAsync(f => f.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderBy(f => f.SortOrder)
            .ThenBy(f => f.Code, StringComparer.Ordinal)
            .ToList();
        if (active.Count == 0)
        {
            throw CreditManagementErrors.MissingFactors();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var figures = await source.FiguresAsync(customerId, today, cancellationToken).ConfigureAwait(false);
        var outcome = ScoreCalculator.Compute(active, figures, request.ManualInputs.Value ?? new Dictionary<string, decimal>(StringComparer.Ordinal));
        var band = (await bands.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Where(b => b.MinScore <= outcome.Score && b.MaxScore >= outcome.Score)
            .OrderByDescending(b => b.MinScore)
            .FirstOrDefault() ?? throw CreditManagementErrors.NoBand(ScoreCalculator.Text(outcome.Score));
        var score = new CreditScore
        {
            CustomerId = customerId,
            Score = outcome.Score,
            RatingBandId = band.Id,
            Rating = band.Code,
            RiskLevel = band.RiskLevel,
            Breakdown = ScoreBreakdownJson.Write(outcome.Lines),
            ScoredOn = today,
            ScoredBy = currentUser.UserId,
            Notes = request.Notes.Value,
        };
        await scores.AddAsync(score, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var names = await source.NamesAsync([customerId], cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScoreDto>(score) with { CustomerName = names.GetValueOrDefault(customerId) };
    }
}
