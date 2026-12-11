// <copyright file="GetStockLotQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Handles <see cref="GetStockLotQuery"/> (the legacy "StockLotController@show").
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class GetStockLotQueryHandler(IRepository<StockLot> lots, StockLotDtoBuilder builder) : IRequestHandler<GetStockLotQuery, StockLotDto>
{
    /// <inheritdoc/>
    public Task<StockLotDto> Handle(GetStockLotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockLotDto> HandleCoreAsync(GetStockLotQuery query, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), query.Id);
        return await builder.BuildOneAsync(lot, includeSerials: true, cancellationToken).ConfigureAwait(false);
    }
}
