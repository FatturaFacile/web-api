// <copyright file="GetLotTraceabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="GetLotTraceabilityQuery"/> (the legacy "StockLotController@traceability").
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="builder">The traceability builder.</param>
public sealed class GetLotTraceabilityQueryHandler(IRepository<StockLot> lots, LotTraceabilityBuilder builder)
    : IRequestHandler<GetLotTraceabilityQuery, LotTraceNodeDto>
{
    /// <inheritdoc/>
    public Task<LotTraceNodeDto> Handle(GetLotTraceabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotTraceNodeDto> HandleCoreAsync(GetLotTraceabilityQuery query, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), query.Id);
        return query.Forward
            ? await builder.ForwardAsync(lot, cancellationToken).ConfigureAwait(false)
            : await builder.BackwardAsync(lot, cancellationToken).ConfigureAwait(false);
    }
}
