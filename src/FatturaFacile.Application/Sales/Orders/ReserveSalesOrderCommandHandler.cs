// <copyright file="ReserveSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Handles <see cref="ReserveSalesOrderCommand"/> (Laravel "SalesOrderService::reserveInventoryIn"): a closed order cannot take
/// a reservation (422 on "status"). The warehouse is the one named or else the primary active warehouse of the tenant; a
/// tenant without a warehouse fails with 422 on "warehouse_id". The stock is not ported yet, so nothing is reserved or
/// written: the lines of products without inventory tracking are skipped by Laravel as well, and every line is one until the
/// products are ported. The reservation itself returns with the inventory slice.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="warehouses">The warehouse repository.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ReserveSalesOrderCommandHandler(IRepository<SalesOrder> orders, IRepository<Warehouse> warehouses, SalesOrderAssembler assembler)
    : IRequestHandler<ReserveSalesOrderCommand, SalesOrderDto>
{
    /// <summary>
    /// The error key of a closed order.
    /// </summary>
    public const string StatusField = "status";

    /// <inheritdoc/>
    public Task<SalesOrderDto> Handle(ReserveSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesOrderDto> HandleCoreAsync(ReserveSalesOrderCommand request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SalesOrder), id);
        if (SalesOrderStatus.Machine.IsFinal(order.Status))
        {
            throw RequestValidationException.ForField(StatusField, "This order is closed: its stock cannot be reserved.");
        }

        var named = request.WarehouseId.Value;
        var hasWarehouse = await warehouses.AnyAsync(w => named != null ? w.Id == named : w.IsActive, cancellationToken).ConfigureAwait(false);
        return hasWarehouse
            ? await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false)
            : throw RequestValidationException.ForField(SalesOrderWarehouseRules.Field, "The company has no warehouse to reserve the stock in.");
    }
}
