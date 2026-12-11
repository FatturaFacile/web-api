// <copyright file="AllocateStockReservationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Validates <see cref="AllocateStockReservationCommand"/> (the legacy "AllocateStockReservationRequest").
/// </summary>
public sealed class AllocateStockReservationCommandValidator : AbstractValidator<AllocateStockReservationCommand>
{
    /// <summary>
    /// The longest type of source document.
    /// </summary>
    public const int SourceTypeMaxLength = 100;

    /// <summary>
    /// The smallest quantity a reservation can hold.
    /// </summary>
    public const decimal MinimumQuantity = 0.0001m;

    /// <summary>
    /// Initializes a new instance of the <see cref="AllocateStockReservationCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="lots">The lots.</param>
    public AllocateStockReservationCommandValidator(IRepository<StockItem> items, IRepository<Warehouse> warehouses, IRepository<WarehouseBin> bins, IRepository<StockLot> lots)
    {
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", min: MinimumQuantity, max: null);
        this.Required(c => c.SourceType.Value, "source_type");
        this.MaxLength(c => c.SourceType.Value, "source_type", SourceTypeMaxLength);
        this.Required(c => c.SourceId.Value, "source_id");
        this.Exists(c => c.WarehouseBinId.Value, "warehouse_bin_id", bins);
        this.Exists(c => c.LotId.Value, "lot_id", lots);
    }
}
