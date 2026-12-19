// <copyright file="ListPerDiemRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="ListPerDiemRatesQuery"/>.</summary>
/// <param name="rates">The per-diem rates.</param>
/// <param name="actors">The actors.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPerDiemRatesQueryHandler(IRepository<TravelPerDiemRate> rates, TravelActors actors, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPerDiemRatesQuery, GridResult<TravelPerDiemRateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TravelPerDiemRateDto>> Handle(ListPerDiemRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TravelPerDiemRateDto>> HandleCoreAsync(ListPerDiemRatesQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var query = rates.Query();
        if (!string.IsNullOrEmpty(request.Jurisdiction))
        {
            var jurisdiction = request.Jurisdiction;
            query = query.Where(x => x.Jurisdiction == jurisdiction);
        }

        if (request.Year is { } year)
        {
            query = query.Where(x => x.Year == year);
        }

        if (!string.IsNullOrEmpty(request.Scope))
        {
            var scope = request.Scope;
            query = query.Where(x => x.Scope == scope);
        }

        var ordered = query.OrderByDescending(x => x.Year).ThenBy(x => x.Jurisdiction).ThenBy(x => x.Scope).ThenBy(x => x.Country).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TravelListing.PerDiemRates, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TravelPerDiemRateDto>);
    }
}
