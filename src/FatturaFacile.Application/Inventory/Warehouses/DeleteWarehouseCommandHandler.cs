// <copyright file="DeleteWarehouseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="DeleteWarehouseCommand"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="quants">The stock records.</param>
/// <param name="locator">The bin locator.</param>
public sealed class DeleteWarehouseCommandHandler(IRepository<Warehouse> warehouses, IRepository<StockQuant> quants, BinLocator locator)
    : IRequestHandler<DeleteWarehouseCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteWarehouseCommand command, CancellationToken cancellationToken)
    {
        var warehouse = await warehouses.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), command.Id);
        if (warehouse.IsPrimary)
        {
            throw InventoryWarehouseErrors.Primary(warehouse.Name);
        }

        var bins = (await locator.BinIdsOfWarehouseAsync(warehouse.Id, cancellationToken).ConfigureAwait(false)).ToList();
        if (await quants.AnyAsync(q => bins.Contains(q.WarehouseBinId) && q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryWarehouseErrors.Stock(warehouse.Name);
        }

        warehouses.Remove(warehouse);
        return true;
    }
}
