// <copyright file="GetProductionGenealogyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Traceability;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="GetProductionGenealogyQuery"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="movements">The material movements.</param>
/// <param name="lots">The lots.</param>
/// <param name="operations">The operations.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="traceability">The lot traceability.</param>
public sealed class GetProductionGenealogyQueryHandler(
    ProductionOrderStore store,
    IRepository<ProductionMaterialMovement> movements,
    IRepository<StockLot> lots,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOperationConfirmation> confirmations,
    LotTraceabilityBuilder traceability) : IRequestHandler<GetProductionGenealogyQuery, ProductionGenealogyDto>
{
    /// <inheritdoc/>
    public Task<ProductionGenealogyDto> Handle(GetProductionGenealogyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionGenealogyDto> HandleCoreAsync(GetProductionGenealogyQuery request, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var received = await movements.ListAsync(
            m => m.ProductionOrderId == request.Id && m.MovementType == ProductionMaterialMovement.Receipt && m.LotId != null,
            cancellationToken).ConfigureAwait(false);
        var lotIds = received.Select(m => m.LotId!.Value).Distinct().ToList();
        var output = new List<GenealogyLotDto>(lotIds.Count);
        foreach (var lot in (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LotNumber, StringComparer.Ordinal))
        {
            var backward = await traceability.BackwardAsync(lot, cancellationToken).ConfigureAwait(false);
            var forward = await traceability.ForwardAsync(lot, cancellationToken).ConfigureAwait(false);
            output.Add(new(lot.Id, lot.LotNumber, backward, forward));
        }

        var started = (await operations.ListAsync(o => o.ProductionOrderId == request.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.StartedAt);
        var posted = await confirmations.ListAsync(c => c.ProductionOrderId == request.Id, cancellationToken).ConfigureAwait(false);
        return new(
            order.Id,
            order.OrderNumber,
            output,
            [.. posted.OrderBy(c => c.ConfirmedAt).Select(c => new GenealogyOperationDto(c.ProductionOrderOperationId, c.ConfirmedBy, started.GetValueOrDefault(c.ProductionOrderOperationId), c.ConfirmedAt))]);
    }
}
