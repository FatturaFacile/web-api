// <copyright file="StockItemApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Copies the fields of a stock item request onto an item: a field that is not present keeps the value of the item.
/// </summary>
public static class StockItemApplier
{
    /// <summary>
    /// Applies the present fields to an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="fields">The request fields.</param>
    public static void Apply(StockItem item, IStockItemFields fields)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(fields);
        item.Rename(fields.CategoryId.Or(item.CategoryId) ?? item.CategoryId, fields.Sku.Or(item.Sku) ?? item.Sku, fields.Name.Or(item.Name) ?? item.Name);
        item.Describe(
            fields.Description.HasValue ? fields.Description.Value : item.Description,
            fields.BarcodeEan13.HasValue ? fields.BarcodeEan13.Value : item.BarcodeEan13,
            fields.BarcodeCustom.HasValue ? fields.BarcodeCustom.Value : item.BarcodeCustom,
            fields.Uom.Or(item.Uom) ?? item.Uom,
            fields.TrackingType.Or(item.TrackingType) ?? item.TrackingType);
        item.SetCostAndSize(
            fields.StandardCost.Or(item.StandardCost) ?? item.StandardCost,
            fields.MovingAverageCost.Or(item.CurrentMovingAverageCost) ?? item.CurrentMovingAverageCost,
            fields.WeightKg.Or(item.WeightKg),
            fields.VolumeM3.Or(item.VolumeM3));
        item.SetPickingRules(
            fields.PickingStrategy.Or(item.PickingStrategy),
            fields.ShelfLifeTrackingMode.Or(item.ShelfLifeTrackingMode),
            fields.MinRemainingShelfLifeDays.Or(item.MinRemainingShelfLifeDays) ?? 0,
            fields.ExpiryBasis.Or(item.ExpiryBasis));
        item.SetLogistics(new StockItemLogistics(
            fields.ShelfLifeDays.Or(item.ShelfLifeDays),
            fields.DefaultMinResidualPercent.Or(item.DefaultMinResidualPercent),
            fields.AlertLeadDays.Or(item.AlertLeadDays),
            fields.NetWeightKg.Or(item.NetWeightKg),
            fields.UnitsPerCarton.Or(item.UnitsPerCarton),
            fields.CartonsPerPallet.Or(item.CartonsPerPallet),
            fields.CartonTareKg.Or(item.CartonTareKg),
            fields.PalletTareKg.Or(item.PalletTareKg)));
        if (fields.ProductId.HasValue)
        {
            item.Link(item.CompanyId, fields.ProductId.Value);
        }

        if (fields.IsActive.HasValue)
        {
            item.SetActive(fields.IsActive.Value ?? item.IsActive);
        }
    }
}
