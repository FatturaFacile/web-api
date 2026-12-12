// <copyright file="CaptureValuationSnapshotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Validates <see cref="CaptureValuationSnapshotCommand"/>.
/// </summary>
public sealed class CaptureValuationSnapshotCommandValidator : AbstractValidator<CaptureValuationSnapshotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CaptureValuationSnapshotCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="warehouses">The warehouses.</param>
    public CaptureValuationSnapshotCommandValidator(IRepository<StockItem> items, IRepository<Warehouse> warehouses)
    {
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.OneOf(c => c.ValuationMethod.Value, "valuation_method", ValuationMethods.AcceptedInputs);
    }
}
