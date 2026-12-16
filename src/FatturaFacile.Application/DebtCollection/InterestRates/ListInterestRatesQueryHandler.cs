// <copyright file="ListInterestRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>Handles <see cref="ListInterestRatesQuery"/>; an unknown jurisdiction filter is ignored like in Laravel.</summary>
/// <param name="rates">The rates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListInterestRatesQueryHandler(IRepository<DunningInterestRate> rates, IMapper mapper)
    : IRequestHandler<ListInterestRatesQuery, IReadOnlyList<InterestRateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InterestRateDto>> Handle(ListInterestRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InterestRateDto>> HandleCoreAsync(ListInterestRatesQuery request, CancellationToken cancellationToken)
    {
        var jurisdiction = request.Jurisdiction is { } asked && DebtJurisdictions.All.Contains(asked, StringComparer.Ordinal) ? asked : null;
        var found = await rates.ListAsync(r => jurisdiction == null || r.Jurisdiction == jurisdiction, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found
                .OrderBy(r => r.Jurisdiction, StringComparer.Ordinal)
                .ThenByDescending(r => r.EffectiveFrom)
                .Select(mapper.Map<InterestRateDto>),
        ];
    }
}
