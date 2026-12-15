// <copyright file="GetScoreQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>Handles <see cref="GetScoreQuery"/>.</summary>
/// <param name="scores">The scores.</param>
/// <param name="source">The customer reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetScoreQueryHandler(IRepository<CreditScore> scores, CustomerScoringSource source, IMapper mapper)
    : IRequestHandler<GetScoreQuery, ScoreDto>
{
    /// <inheritdoc/>
    public Task<ScoreDto> Handle(GetScoreQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScoreDto> HandleCoreAsync(GetScoreQuery request, CancellationToken cancellationToken)
    {
        var score = await scores.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.ScoreNotFound();
        var names = await source.NamesAsync([score.CustomerId], cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScoreDto>(score) with { CustomerName = names.GetValueOrDefault(score.CustomerId) };
    }
}
