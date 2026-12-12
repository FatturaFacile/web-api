// <copyright file="AddWarehouseLocationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Validates <see cref="AddWarehouseLocationCommand"/> (the legacy "StoreWarehouseLocationRequest").
/// </summary>
public sealed class AddWarehouseLocationCommandValidator : AbstractValidator<AddWarehouseLocationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddWarehouseLocationCommandValidator"/> class.
    /// </summary>
    /// <param name="bins">The bins.</param>
    public AddWarehouseLocationCommandValidator(IRepository<WarehouseBin> bins)
    {
        ArgumentNullException.ThrowIfNull(bins);
        this.Required(c => c.ZoneCode.Value, "zone_code");
        this.MaxLength(c => c.ZoneCode.Value, "zone_code", WarehouseZone.CodeMaxLength);
        this.MaxLength(c => c.ZoneName.Value, "zone_name", WarehouseZone.NameMaxLength);
        this.OneOf(c => c.ZoneType.Value, "zone_type", WarehouseLocationRules.StoreZoneTypes);
        this.Required(c => c.AisleCode.Value, "aisle_code");
        this.MaxLength(c => c.AisleCode.Value, "aisle_code", WarehouseAisle.CodeMaxLength);
        this.Required(c => c.RackCode.Value, "rack_code");
        this.MaxLength(c => c.RackCode.Value, "rack_code", WarehouseRack.CodeMaxLength);
        this.Required(c => c.BinCode.Value, "bin_code");
        this.MaxLength(c => c.BinCode.Value, "bin_code", WarehouseBin.CodeMaxLength);
        this.MaxLength(c => c.ShelfCode.Value, "shelf_code", WarehouseBin.CodeMaxLength);
        this.Required(c => c.Barcode.Value, "barcode");
        this.MaxLength(c => c.Barcode.Value, "barcode", WarehouseBin.BarcodeMaxLength);
        _ = RuleFor(c => c.Barcode.Value)
            .MustAsync(async (barcode, ct) => barcode is null || !await bins.AnyAsync(b => b.Barcode == barcode, ct).ConfigureAwait(false))
            .WithMessage("The barcode has already been taken.")
            .OverridePropertyName("barcode");
        _ = RuleFor(c => c)
            .Must(c => string.IsNullOrEmpty(c.ShelfCode.Value) || c.BinCode.Value is null || c.ShelfCode.Value.Length + 1 + c.BinCode.Value.Length <= WarehouseBin.CodeMaxLength)
            .WithMessage("The shelf code and the bin code together must not be greater than 50 characters.")
            .OverridePropertyName("bin_code");
        this.BetweenInt(c => c.PickSequence.Value, "pick_sequence", 0, int.MaxValue);
        this.Between(c => c.MaxWeightKg.Value, "max_weight_kg", 0m, max: null);
        this.Between(c => c.MaxVolumeCbm.Value, "max_volume_cbm", 0m, max: null);
        this.Between(c => c.MaxQuantity.Value, "max_quantity", 0m, max: null, exclusiveMin: true);
        this.OneOf(c => c.BinType.Value, "bin_type", WarehouseBin.BinTypes);
        this.Between(c => c.LengthCm.Value, "length_cm", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.WidthCm.Value, "width_cm", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.HeightCm.Value, "height_cm", 0m, max: null, exclusiveMin: true);
    }
}
