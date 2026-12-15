// <copyright file="SeedScorecardDefaultsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="SeedScorecardDefaultsCommand"/>.</summary>
/// <param name="factors">The factors.</param>
/// <param name="bands">The bands.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedScorecardDefaultsCommandHandler(IRepository<CreditScorecardFactor> factors, IRepository<CreditRatingBand> bands, IUnitOfWork unitOfWork)
    : IRequestHandler<SeedScorecardDefaultsCommand, ScorecardDefaultsDto>
{
    /// <inheritdoc/>
    public Task<ScorecardDefaultsDto> Handle(SeedScorecardDefaultsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ScorecardDefaultsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        if (await factors.AnyAsync(_ => true, cancellationToken).ConfigureAwait(false) || await bands.AnyAsync(_ => true, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.ScorecardAlreadyConfigured();
        }

        var order = 0;
        foreach (var (code, name, source, weight) in ScorecardDefaults.Factors)
        {
            await factors.AddAsync(new CreditScorecardFactor { Code = code, Name = name, Source = source, Weight = weight, IsActive = true, SortOrder = order++ }, cancellationToken).ConfigureAwait(false);
        }

        foreach (var (code, name, min, max, risk, multiplier, ceiling) in ScorecardDefaults.Bands)
        {
            await bands.AddAsync(new CreditRatingBand { Code = code, Name = name, MinScore = min, MaxScore = max, RiskLevel = risk, LimitMultiplier = multiplier, LimitCeiling = ceiling }, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ScorecardDefaultsDto { Factors = ScorecardDefaults.Factors.Count, Bands = ScorecardDefaults.Bands.Count };
    }
}
