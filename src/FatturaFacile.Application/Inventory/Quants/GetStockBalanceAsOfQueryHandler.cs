// <copyright file="GetStockBalanceAsOfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Quants;

/// <summary>
/// Handles <see cref="GetStockBalanceAsOfQuery"/> (the legacy "StockQuantController::asOf").
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="balances">The balance calculator.</param>
public sealed class GetStockBalanceAsOfQueryHandler(IRepository<Warehouse> warehouses, StockBalanceAtDateService balances)
    : IRequestHandler<GetStockBalanceAsOfQuery, IReadOnlyList<StockBalanceAsOfDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<StockBalanceAsOfDto>> Handle(GetStockBalanceAsOfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<StockBalanceAsOfDto>> HandleCoreAsync(GetStockBalanceAsOfQuery request, CancellationToken cancellationToken)
    {
        var warehouseId = request.WarehouseId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        return await balances.BalancesAsync(warehouse.Id, request.At.Value!.Value, request.StockItemId.Value, cancellationToken).ConfigureAwait(false);
    }
}
