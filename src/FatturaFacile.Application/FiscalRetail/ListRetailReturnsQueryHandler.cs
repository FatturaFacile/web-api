// <copyright file="ListRetailReturnsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the returns.</summary>
/// <param name="returns">The returns.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRetailReturnsQueryHandler(
    IRepository<RetailReturn> returns,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListRetailReturnsQuery, GridResult<RetailReturnDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RetailReturnDto>> Handle(ListRetailReturnsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RetailReturnDto>> HandleCoreAsync(ListRetailReturnsQuery request, CancellationToken cancellationToken)
    {
        var source = returns.Query();
        if (request.PosSaleId is { } sale)
        {
            source = source.Where(r => r.PosSaleId == sale);
        }

        if (request.PosSessionId is { } session)
        {
            source = source.Where(r => r.PosSessionId == session);
        }

        var ordered = source.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RetailReturnListings.Returns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RetailReturnDto>);
    }
}
