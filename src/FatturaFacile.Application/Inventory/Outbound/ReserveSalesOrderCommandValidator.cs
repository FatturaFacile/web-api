// <copyright file="ReserveSalesOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Validates <see cref="ReserveSalesOrderCommand"/> (the legacy "ReserveSalesOrderRequest").
/// </summary>
public sealed class ReserveSalesOrderCommandValidator : AbstractValidator<ReserveSalesOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReserveSalesOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    public ReserveSalesOrderCommandValidator(IRepository<Warehouse> warehouses)
    {
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
    }
}
