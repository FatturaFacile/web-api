// <copyright file="GetLotGraphQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="GetLotGraphQuery"/> (the legacy "StockLotController@graph").
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="builder">The graph builder.</param>
public sealed class GetLotGraphQueryHandler(IRepository<StockLot> lots, LotGraphBuilder builder)
    : IRequestHandler<GetLotGraphQuery, LotGraphDto>
{
    /// <inheritdoc/>
    public Task<LotGraphDto> Handle(GetLotGraphQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotGraphDto> HandleCoreAsync(GetLotGraphQuery query, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), query.Id);
        return await builder.BuildAsync(lot, query.Direction, cancellationToken).ConfigureAwait(false);
    }
}
