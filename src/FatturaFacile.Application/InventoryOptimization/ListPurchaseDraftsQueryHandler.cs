// <copyright file="ListPurchaseDraftsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list purchase drafts query handler.</summary>
/// <param name="executions">The executions.</param>
/// <param name="names">The names.</param>
public sealed class ListPurchaseDraftsQueryHandler(IRepository<PurchaseDraftExecution> executions, WarehouseNames names)
    : IRequestHandler<ListPurchaseDraftsQuery, GridPagedResult<PurchaseDraftDto>>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<GridPagedResult<PurchaseDraftDto>> Handle(ListPurchaseDraftsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<PurchaseDraftDto>> HandleCoreAsync(ListPurchaseDraftsQuery request, CancellationToken cancellationToken)
    {
        var rows = await executions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var warehouses = await names.LoadAsync(cancellationToken).ConfigureAwait(false);
        var mapped = rows.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id)
            .Select(e => new PurchaseDraftDto(e.Id, e.SafetyStockCalculationId, e.StockItemId, e.ItemSku, e.ItemName, e.WarehouseId, warehouses.GetValueOrDefault(e.WarehouseId), e.Quantity, e.EstimatedUnitPrice, e.PurchaseRequisitionId, e.PurchaseRequisitionNumber, e.CreatedAt))
            .ToList();
        return OptimizationPaging.Of<PurchaseDraftDto>(mapped, request.Page, request.PerPage);
    }
}
