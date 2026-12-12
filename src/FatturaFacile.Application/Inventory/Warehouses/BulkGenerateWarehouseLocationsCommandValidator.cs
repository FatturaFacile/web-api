// <copyright file="BulkGenerateWarehouseLocationsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Validates <see cref="BulkGenerateWarehouseLocationsCommand"/> (the legacy "BulkGenerateLocationsRequest" and the size limit of
/// "LocationTopologyService::bulkGenerate").
/// </summary>
public sealed class BulkGenerateWarehouseLocationsCommandValidator : AbstractValidator<BulkGenerateWarehouseLocationsCommand>
{
    private static readonly string[] VelocityClasses = ["A", "B", "C"];

    /// <summary>
    /// Initializes a new instance of the <see cref="BulkGenerateWarehouseLocationsCommandValidator"/> class.
    /// </summary>
    public BulkGenerateWarehouseLocationsCommandValidator()
    {
        this.Required(c => c.ZoneCode.Value, "zone_code");
        this.MaxLength(c => c.ZoneCode.Value, "zone_code", WarehouseZone.CodeMaxLength);
        this.MaxLength(c => c.ZoneName.Value, "zone_name", WarehouseZone.NameMaxLength);
        this.OneOf(c => c.ZoneType.Value, "zone_type", WarehouseLocationRules.BulkZoneTypes);
        this.Required(c => c.Aisles.Value, "aisles");
        this.Required(c => c.Racks.Value, "racks");
        this.Required(c => c.Shelves.Value, "shelves");
        this.Required(c => c.Bins.Value, "bins");
        this.BetweenInt(c => c.Aisles.Value, "aisles", 1, WarehouseLocationRules.MaxBulkBins);
        this.BetweenInt(c => c.Racks.Value, "racks", 1, WarehouseLocationRules.MaxBulkBins);
        this.BetweenInt(c => c.Shelves.Value, "shelves", 1, WarehouseLocationRules.MaxBulkBins);
        this.BetweenInt(c => c.Bins.Value, "bins", 1, WarehouseLocationRules.MaxBulkBins);
        this.Between(c => c.MaxWeightKg.Value, "max_weight_kg", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.MaxVolumeCbm.Value, "max_volume_cbm", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.MaxQuantity.Value, "max_quantity", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.LengthCm.Value, "length_cm", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.WidthCm.Value, "width_cm", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.HeightCm.Value, "height_cm", 0m, max: null, exclusiveMin: true);
        this.Between(c => c.Spacing.Value, "spacing", 0m, max: null, exclusiveMin: true);
        this.OneOf(c => c.StorageType.Value, "storage_type", WarehouseBin.StorageTypes);
        this.Between(c => c.MinTempC.Value, "min_temp_c", -80m, 80m);
        this.Between(c => c.MaxTempC.Value, "max_temp_c", -80m, 80m);
        _ = RuleFor(c => c.MaxTempC.Value)
            .Must((command, max) => max is null || command.MinTempC.Value is null || max >= command.MinTempC.Value)
            .WithMessage("The max temp c field must be greater than or equal to min temp c.")
            .OverridePropertyName("max_temp_c");
        this.OneOf(c => c.AbcVelocityClass.Value, "abc_velocity_class", VelocityClasses);
        this.BetweenInt(c => c.MaxHandlingUnits.Value, "max_handling_units", 1, 1000);
        _ = RuleFor(c => c)
            .Must(c => Total(c) <= WarehouseLocationRules.MaxBulkBins)
            .WithMessage(c => string.Format(
                CultureInfo.InvariantCulture,
                "A bulk generation creates at most {0} bins; this layout would create {1}.",
                WarehouseLocationRules.MaxBulkBins,
                Total(c)))
            .OverridePropertyName("aisles");
    }

    private static long Total(BulkGenerateWarehouseLocationsCommand command) =>
        (long)(command.Aisles.Value ?? 0) * (command.Racks.Value ?? 0) * (command.Shelves.Value ?? 0) * (command.Bins.Value ?? 0);
}
