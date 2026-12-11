// <copyright file="StockItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// A stock item (the legacy "StockItemResource").
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="CategoryId">The category.</param>
/// <param name="Sku">The stock keeping unit.</param>
/// <param name="Name">The name.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="Description">The description.</param>
/// <param name="BarcodeEan13">The EAN-13 barcode.</param>
/// <param name="BarcodeCustom">The custom barcode.</param>
/// <param name="TrackingType">"none", "lot" or "serial".</param>
/// <param name="StandardCost">The standard cost.</param>
/// <param name="MovingAverageCost">The moving average cost.</param>
/// <param name="WeightKg">The weight of one unit in kilograms.</param>
/// <param name="ProductId">The catalogue product.</param>
/// <param name="PickingStrategy">The picking strategy.</param>
/// <param name="ShelfLifeDays">The shelf life in days.</param>
/// <param name="MinRemainingShelfLifeDays">The shelf life a lot must still have.</param>
/// <param name="ShelfLifeTrackingMode">The shelf-life tracking mode.</param>
/// <param name="DefaultMinResidualPercent">The residual shelf life share a lot must have.</param>
/// <param name="AlertLeadDays">The days before the expiry on which the alerts start.</param>
/// <param name="ExpiryBasis">The date the expiry is based on.</param>
/// <param name="NetWeightKg">The net weight of one unit.</param>
/// <param name="VolumeM3">The volume of one unit.</param>
/// <param name="UnitsPerCarton">The units in a carton.</param>
/// <param name="CartonsPerPallet">The cartons on a pallet.</param>
/// <param name="CartonTareKg">The tare weight of a carton.</param>
/// <param name="PalletTareKg">The tare weight of a pallet.</param>
/// <param name="AbcClass">The ABC class.</param>
/// <param name="IsActive">Whether the item is active.</param>
/// <param name="Category">The category with its code and name.</param>
/// <param name="Quants">The stock per bin (only when a single item is read).</param>
/// <param name="TotalOnHand">The quantity on hand over every bin.</param>
/// <param name="TotalAvailable">The quantity on hand less the reserved one.</param>
/// <param name="CreatedAt">When the item was created.</param>
/// <param name="UpdatedAt">When the item was last changed.</param>
public sealed record StockItemDto(
    Guid Id,
    Guid CategoryId,
    string Sku,
    string Name,
    string Uom,
    string? Description,
    string? BarcodeEan13,
    string? BarcodeCustom,
    string TrackingType,
    decimal StandardCost,
    decimal MovingAverageCost,
    decimal? WeightKg,
    Guid? ProductId,
    string? PickingStrategy,
    int? ShelfLifeDays,
    int MinRemainingShelfLifeDays,
    string? ShelfLifeTrackingMode,
    decimal? DefaultMinResidualPercent,
    int? AlertLeadDays,
    string? ExpiryBasis,
    decimal? NetWeightKg,
    decimal? VolumeM3,
    int? UnitsPerCarton,
    int? CartonsPerPallet,
    decimal? CartonTareKg,
    decimal? PalletTareKg,
    string? AbcClass,
    bool IsActive,
    StockItemCategoryDto? Category,
    IReadOnlyList<StockItemQuantDto>? Quants,
    decimal TotalOnHand,
    decimal TotalAvailable,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>
    /// Maps an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="category">The category, if loaded.</param>
    /// <param name="quants">The stock of the item in every bin.</param>
    /// <param name="includeQuants">Whether the quants are listed (a single item) or only summed (a list).</param>
    /// <returns>The DTO.</returns>
    public static StockItemDto From(StockItem item, StockItemCategory? category, IReadOnlyList<StockQuant> quants, bool includeQuants)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(quants);
        var onHand = quants.Sum(q => q.QuantityOnHand);
        var reserved = quants.Sum(q => q.QuantityReserved);
        return new StockItemDto(
            item.Id,
            item.CategoryId,
            item.Sku,
            item.Name,
            item.Uom,
            item.Description,
            item.BarcodeEan13,
            item.BarcodeCustom,
            item.TrackingType,
            item.StandardCost,
            item.CurrentMovingAverageCost,
            item.WeightKg,
            item.ProductId,
            item.PickingStrategy,
            item.ShelfLifeDays,
            item.MinRemainingShelfLifeDays,
            item.ShelfLifeTrackingMode,
            item.DefaultMinResidualPercent,
            item.AlertLeadDays,
            item.ExpiryBasis,
            item.NetWeightKg,
            item.VolumeM3,
            item.UnitsPerCarton,
            item.CartonsPerPallet,
            item.CartonTareKg,
            item.PalletTareKg,
            item.AbcClass,
            item.IsActive,
            category is null ? null : StockItemCategoryDto.From(category),
            includeQuants ? [.. quants.OrderBy(q => q.Id).Select(StockItemQuantDto.From)] : null,
            onHand,
            onHand - reserved,
            item.CreatedAt,
            item.UpdatedAt);
    }
}
