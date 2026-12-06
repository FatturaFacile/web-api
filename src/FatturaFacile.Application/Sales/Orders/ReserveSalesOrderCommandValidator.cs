// <copyright file="ReserveSalesOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Validates <see cref="ReserveSalesOrderCommand"/> (see <see cref="SalesOrderWarehouseRules"/>).
/// </summary>
public sealed class ReserveSalesOrderCommandValidator : AbstractValidator<ReserveSalesOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReserveSalesOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouse repository.</param>
    public ReserveSalesOrderCommandValidator(IRepository<Warehouse> warehouses)
    {
        _ = RuleFor(c => c.WarehouseId.Value).MustBeTenantWarehouse(warehouses);
    }
}
