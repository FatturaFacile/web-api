// <copyright file="StockItemRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// The validation rules the stock item requests share.
/// </summary>
public static class StockItemRules
{
    /// <summary>
    /// Adds the rules of the fields of a stock item request.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="categories">The stock item categories.</param>
    /// <param name="products">The catalogue products.</param>
    public static void AddFieldRules<T>(this AbstractValidator<T> validator, IRepository<StockItemCategory> categories, IRepository<CatalogProduct> products)
        where T : IStockItemFields
    {
        ArgumentNullException.ThrowIfNull(validator);
        validator.Exists(c => c.CategoryId.Value, "category_id", categories);
        validator.Exists(c => c.ProductId.Value, "product_id", products);
        validator.MaxLength(c => c.Sku.Value, "sku", StockItem.SkuMaxLength);
        validator.MaxLength(c => c.Name.Value, "name", StockItem.NameMaxLength);
        validator.MaxLength(c => c.Uom.Value, "uom", StockItem.UomMaxLength);
        validator.MaxLength(c => c.Description.Value, "description", StockItem.DescriptionMaxLength);
        validator.MaxLength(c => c.BarcodeEan13.Value, "barcode_ean13", 13);
        validator.MaxLength(c => c.BarcodeCustom.Value, "barcode_custom", 100);
        validator.OneOf(c => c.TrackingType.Value, "tracking_type", StockItem.TrackingTypes);
        validator.OneOf(c => c.PickingStrategy.Value, "picking_strategy", StockItem.PickingStrategies);
        validator.OneOf(c => c.ShelfLifeTrackingMode.Value, "shelf_life_tracking_mode", StockItem.ShelfLifeModes);
        validator.OneOf(c => c.ExpiryBasis.Value, "expiry_basis", StockItem.ExpiryBases);
        validator.Between(c => c.StandardCost.Value, "standard_cost", 0m, max: null);
        validator.Between(c => c.MovingAverageCost.Value, "moving_average_cost", 0m, max: null);
        validator.Between(c => c.DefaultMinResidualPercent.Value, "default_min_residual_percent", 0m, 100m);
        validator.Between(c => c.NetWeightKg.Value, "net_weight_kg", 0m, max: null);
        validator.Between(c => c.VolumeM3.Value, "volume_m3", 0m, max: null);
        validator.Between(c => c.CartonTareKg.Value, "carton_tare_kg", 0m, max: null);
        validator.Between(c => c.PalletTareKg.Value, "pallet_tare_kg", 0m, max: null);
        validator.Between(c => c.WeightKg.Value, "weight_kg", 0m, max: null);
        validator.BetweenInt(c => c.ShelfLifeDays.Value, "shelf_life_days", 1, int.MaxValue);
        validator.BetweenInt(c => c.MinRemainingShelfLifeDays.Value, "min_remaining_shelf_life_days", 0, int.MaxValue);
        validator.BetweenInt(c => c.AlertLeadDays.Value, "alert_lead_days", 0, int.MaxValue);
        validator.BetweenInt(c => c.UnitsPerCarton.Value, "units_per_carton", 1, int.MaxValue);
        validator.BetweenInt(c => c.CartonsPerPallet.Value, "cartons_per_pallet", 1, int.MaxValue);
    }

    /// <summary>
    /// A field that is present must not be null (the legacy "sometimes" rule of a field that is not "nullable").
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="field">The field.</param>
    /// <param name="name">The field name.</param>
    public static void NotNullWhenPresent<T, TValue>(this AbstractValidator<T> validator, Expression<Func<T, Optional<TValue?>>> field, string name)
        where TValue : struct
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(field)
            .Must(o => !o.HasValue || o.Value is not null)
            .WithMessage($"The {InventoryRules.Label(name)} field must not be null.")
            .OverridePropertyName(name);
    }

    /// <summary>
    /// A text field that is present must not be null.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="field">The field.</param>
    /// <param name="name">The field name.</param>
    public static void TextNotNullWhenPresent<T>(this AbstractValidator<T> validator, Expression<Func<T, Optional<string?>>> field, string name)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _ = validator.RuleFor(field)
            .Must(o => !o.HasValue || o.Value is not null)
            .WithMessage($"The {InventoryRules.Label(name)} field must not be null.")
            .OverridePropertyName(name);
    }
}
