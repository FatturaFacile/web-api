// <copyright file="GetInventoryAdjustmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Handles <see cref="GetInventoryAdjustmentQuery"/>.
/// </summary>
/// <param name="adjustments">The adjustments.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class GetInventoryAdjustmentQueryHandler(IRepository<InventoryAdjustment> adjustments, IRepository<Warehouse> warehouses)
    : IRequestHandler<GetInventoryAdjustmentQuery, InventoryAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<InventoryAdjustmentDto> Handle(GetInventoryAdjustmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryAdjustmentDto> HandleCoreAsync(GetInventoryAdjustmentQuery request, CancellationToken cancellationToken)
    {
        var adjustment = await adjustments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryAdjustment), request.Id);
        var warehouse = await warehouses.GetByIdAsync(adjustment.WarehouseId, cancellationToken).ConfigureAwait(false);
        return InventoryAdjustmentDto.From(adjustment, warehouse);
    }
}
