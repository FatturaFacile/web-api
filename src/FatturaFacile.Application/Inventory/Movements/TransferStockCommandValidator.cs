// <copyright file="TransferStockCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Movements;

/// <summary>
/// Validates <see cref="TransferStockCommand"/> (the legacy "TransferStockRequest").
/// </summary>
public sealed class TransferStockCommandValidator : AbstractValidator<TransferStockCommand>
{
    /// <summary>
    /// The smallest quantity a transfer can move.
    /// </summary>
    public const decimal MinimumQuantity = 0.0001m;

    /// <summary>
    /// The maximum length of the reference type.
    /// </summary>
    public const int ReferenceTypeMaxLength = 255;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="TransferStockCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="lots">The lots.</param>
    /// <param name="serials">The serial numbers.</param>
    public TransferStockCommandValidator(
        IRepository<StockItem> items,
        IRepository<Warehouse> warehouses,
        IRepository<WarehouseBin> bins,
        IRepository<StockLot> lots,
        IRepository<StockSerialNumber> serials)
    {
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Required(c => c.Quantity.Value, "quantity");
        this.Between(c => c.Quantity.Value, "quantity", MinimumQuantity, max: null);
        this.OneOf(c => c.MovementType.Value, "movement_type", [StockMovement.InternalTransfer]);
        this.Required(c => c.SourceBinId.Value, "source_bin_id");
        this.Exists(c => c.SourceBinId.Value, "source_bin_id", bins);
        this.Required(c => c.DestinationBinId.Value, "destination_bin_id");
        this.Exists(c => c.DestinationBinId.Value, "destination_bin_id", bins);
        _ = RuleFor(c => c.DestinationBinId.Value)
            .Must((command, destination) => destination is null || destination != command.SourceBinId.Value)
            .WithMessage($"The {InventoryRules.Label("destination_bin_id")} field and {InventoryRules.Label("source_bin_id")} must be different.")
            .OverridePropertyName("destination_bin_id");
        this.Exists(c => c.StockLotId.Value, "stock_lot_id", lots);
        this.Exists(c => c.StockSerialNumberId.Value, "stock_serial_number_id", serials);
        this.Between(c => c.UnitCost.Value, "unit_cost", 0m, max: null);
        this.MaxLength(c => c.ReferenceType.Value, "reference_type", ReferenceTypeMaxLength);
        this.MaxLength(c => c.Notes.Value, "notes", NotesMaxLength);
    }
}
