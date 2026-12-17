// <copyright file="ProductionInspections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Opens the in-process and final-output inspections of production bookings.</summary>
/// <param name="items">The manufactured items.</param>
/// <param name="automatic">The automatic inspections.</param>
public sealed class ProductionInspections(IRepository<ManufacturingItem> items, AutomaticInspections automatic)
{
    /// <summary>Opens the inspections of a confirmed routing operation.</summary>
    /// <param name="order">The production order.</param>
    /// <param name="operationId">The operation.</param>
    /// <param name="goodQuantity">The good quantity confirmed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OnOperationAsync(ManufacturingProductionOrder order, Guid operationId, decimal goodQuantity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return OpenAsync(order, QualityInspectionVocabulary.InProcess, new InspectionSource("production_operation", operationId, order.OrderNumber), goodQuantity, cancellationToken);
    }

    /// <summary>Opens the inspections of a completed production order.</summary>
    /// <param name="order">The production order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OnCompletionAsync(ManufacturingProductionOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return OpenAsync(order, QualityInspectionVocabulary.FinalOutput, new InspectionSource("production_order", order.Id, order.OrderNumber), order.CompletedQuantity, cancellationToken);
    }

    private async Task OpenAsync(ManufacturingProductionOrder order, string stage, InspectionSource source, decimal quantity, CancellationToken cancellationToken)
    {
        if (quantity <= 0m || (await items.GetByIdAsync(order.ItemId, cancellationToken).ConfigureAwait(false))?.ProductId is not { } product)
        {
            return;
        }

        _ = await automatic.OpenAsync(stage, source, [new InspectedGoods(product, quantity)], cancellationToken).ConfigureAwait(false);
    }
}
