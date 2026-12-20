// <copyright file="ListArubaMulticedentiQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="ListArubaMulticedentiQuery"/>.</summary>
/// <param name="multicedenti">The companies of the account.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListArubaMulticedentiQueryHandler(IRepository<ArubaMulticedente> multicedenti, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListArubaMulticedentiQuery, GridResult<ArubaMulticedenteDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ArubaMulticedenteDto>> Handle(ListArubaMulticedentiQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ArubaMulticedenteDto>> HandleCoreAsync(ListArubaMulticedentiQuery request, CancellationToken cancellationToken)
    {
        var ordered = multicedenti.Query().OrderBy(m => m.Description).ThenBy(m => m.ArubaId).ThenBy(m => m.Id);
        var result = await gridQuery.ExecuteAsync(ordered, ArubaListings.Multicedenti, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ArubaMulticedenteDto>);
    }
}
