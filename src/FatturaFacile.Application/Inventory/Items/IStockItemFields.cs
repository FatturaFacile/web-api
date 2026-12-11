// <copyright file="IStockItemFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// The fields a stock item request can carry (the legacy "StoreStockItemRequest" and "UpdateStockItemRequest"). A field that is not
/// present is left alone.
/// </summary>
public interface IStockItemFields
{
    /// <summary>
    /// Gets the category.
    /// </summary>
    public Optional<Guid?> CategoryId { get; }

    /// <summary>
    /// Gets the stock keeping unit.
    /// </summary>
    public Optional<string?> Sku { get; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public Optional<string?> Name { get; }

    /// <summary>
    /// Gets the unit of measure.
    /// </summary>
    public Optional<string?> Uom { get; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public Optional<string?> Description { get; }

    /// <summary>
    /// Gets the EAN-13 barcode.
    /// </summary>
    public Optional<string?> BarcodeEan13 { get; }

    /// <summary>
    /// Gets the custom barcode.
    /// </summary>
    public Optional<string?> BarcodeCustom { get; }

    /// <summary>
    /// Gets the tracking type: "none", "lot" or "serial".
    /// </summary>
    public Optional<string?> TrackingType { get; }

    /// <summary>
    /// Gets the standard cost.
    /// </summary>
    public Optional<decimal?> StandardCost { get; }

    /// <summary>
    /// Gets the moving average cost.
    /// </summary>
    public Optional<decimal?> MovingAverageCost { get; }

    /// <summary>
    /// Gets the catalogue product the item is linked to.
    /// </summary>
    public Optional<Guid?> ProductId { get; }

    /// <summary>
    /// Gets the picking strategy: "fifo", "fefo" or "lifo".
    /// </summary>
    public Optional<string?> PickingStrategy { get; }

    /// <summary>
    /// Gets the shelf life in days.
    /// </summary>
    public Optional<int?> ShelfLifeDays { get; }

    /// <summary>
    /// Gets the shelf life in days a lot must still have to be picked.
    /// </summary>
    public Optional<int?> MinRemainingShelfLifeDays { get; }

    /// <summary>
    /// Gets the shelf-life tracking mode: "none", "fifo", "fefo" or "fefo_strict".
    /// </summary>
    public Optional<string?> ShelfLifeTrackingMode { get; }

    /// <summary>
    /// Gets the share (percent) of the shelf life a lot must still have.
    /// </summary>
    public Optional<decimal?> DefaultMinResidualPercent { get; }

    /// <summary>
    /// Gets the days before the expiry on which the alerts start.
    /// </summary>
    public Optional<int?> AlertLeadDays { get; }

    /// <summary>
    /// Gets the date the expiry is based on: "expiry_date" or "best_before_date".
    /// </summary>
    public Optional<string?> ExpiryBasis { get; }

    /// <summary>
    /// Gets the net weight of one unit in kilograms.
    /// </summary>
    public Optional<decimal?> NetWeightKg { get; }

    /// <summary>
    /// Gets the volume of one unit in cubic metres.
    /// </summary>
    public Optional<decimal?> VolumeM3 { get; }

    /// <summary>
    /// Gets the number of units in a carton.
    /// </summary>
    public Optional<int?> UnitsPerCarton { get; }

    /// <summary>
    /// Gets the number of cartons on a pallet.
    /// </summary>
    public Optional<int?> CartonsPerPallet { get; }

    /// <summary>
    /// Gets the tare weight of a carton in kilograms.
    /// </summary>
    public Optional<decimal?> CartonTareKg { get; }

    /// <summary>
    /// Gets the tare weight of a pallet in kilograms.
    /// </summary>
    public Optional<decimal?> PalletTareKg { get; }

    /// <summary>
    /// Gets the weight of one unit in kilograms.
    /// </summary>
    public Optional<decimal?> WeightKg { get; }

    /// <summary>
    /// Gets a value indicating whether the item is active.
    /// </summary>
    public Optional<bool?> IsActive { get; }
}
