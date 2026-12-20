// <copyright file="ListPagoPaConfigsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ListPagoPaConfigsQuery"/>.</summary>
/// <param name="configs">The configurations.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPagoPaConfigsQueryHandler(IRepository<PagoPaIntermediaryConfig> configs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPagoPaConfigsQuery, GridResult<PagoPaConfigDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PagoPaConfigDto>> Handle(ListPagoPaConfigsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PagoPaConfigDto>> HandleCoreAsync(ListPagoPaConfigsQuery request, CancellationToken cancellationToken)
    {
        var ordered = configs.Query().OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PagoPaListings.Configs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PagoPaConfigDto>);
    }
}
