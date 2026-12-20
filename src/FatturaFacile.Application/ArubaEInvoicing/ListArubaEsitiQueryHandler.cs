// <copyright file="ListArubaEsitiQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaEsitiQuery"/>.</summary>
/// <param name="esiti">The answers of the buyer.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListArubaEsitiQueryHandler(IRepository<ArubaEsitoCommittente> esiti, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListArubaEsitiQuery, GridResult<ArubaEsitoDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ArubaEsitoDto>> Handle(ListArubaEsitiQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ArubaEsitoDto>> HandleCoreAsync(ListArubaEsitiQuery request, CancellationToken cancellationToken)
    {
        var ordered = esiti.Query().OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ArubaListings.Esiti, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ArubaEsitoDto>);
    }
}
