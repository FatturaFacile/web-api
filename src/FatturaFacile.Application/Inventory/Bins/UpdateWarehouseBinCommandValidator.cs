// <copyright file="UpdateWarehouseBinCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Bins;

/// <summary>
/// Validates <see cref="UpdateWarehouseBinCommand"/> (the legacy "UpdateWarehouseBinRequest"); every field is optional, but a
/// field that is sent must have a valid value (only the limits, the position, the size, the temperatures and the block reason
/// may be null).
/// </summary>
public sealed class UpdateWarehouseBinCommandValidator : AbstractValidator<UpdateWarehouseBinCommand>
{
    private static readonly string[] VelocityClasses = ["A", "B", "C"];

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWarehouseBinCommandValidator"/> class.
    /// </summary>
    public UpdateWarehouseBinCommandValidator()
    {
        Present(c => c.BinType, c => c.BinType.Value, "bin_type", () => this.OneOf(c => c.BinType.Value, "bin_type", WarehouseBin.BinTypes));
        Present(c => c.StorageType, c => c.StorageType.Value, "storage_type", () => this.OneOf(c => c.StorageType.Value, "storage_type", WarehouseBin.StorageTypes));
        Present(c => c.IsLocked, c => c.IsLocked.Value, "is_locked", extra: null);
        Present(c => c.AllowMixedSkus, c => c.AllowMixedSkus.Value, "allow_mixed_skus", extra: null);
        Present(c => c.AllowMixedLots, c => c.AllowMixedLots.Value, "allow_mixed_lots", extra: null);
        Present(c => c.IsHazmatAllowed, c => c.IsHazmatAllowed.Value, "is_hazmat_allowed", extra: null);

        this.Between(c => c.MaxQuantity.Value, "max_quantity", min: 0m, max: null, exclusiveMin: true);
        this.Between(c => c.MaxWeightKg.Value, "max_weight_kg", min: 0m, max: null, exclusiveMin: true);
        this.Between(c => c.MaxVolumeCbm.Value, "max_volume_cbm", min: 0m, max: null, exclusiveMin: true);
        this.Between(c => c.LengthCm.Value, "length_cm", min: 0m, max: null, exclusiveMin: true);
        this.Between(c => c.WidthCm.Value, "width_cm", min: 0m, max: null, exclusiveMin: true);
        this.Between(c => c.HeightCm.Value, "height_cm", min: 0m, max: null, exclusiveMin: true);
        this.Between(c => c.MinTempC.Value, "min_temp_c", -80m, 80m);
        this.Between(c => c.MaxTempC.Value, "max_temp_c", -80m, 80m);
        this.BetweenInt(c => c.PickSequence.Value, "pick_sequence", 0, int.MaxValue);
        this.BetweenInt(c => c.MaxHandlingUnits.Value, "max_handling_units", 1, 1000);
        this.MaxLength(c => c.BlockReason.Value, "block_reason", 255);
        this.OneOf(c => c.AbcVelocityClass.Value, "abc_velocity_class", VelocityClasses);
    }

    private void Present<TValue>(Expression<Func<UpdateWarehouseBinCommand, Optional<TValue>>> field, Expression<Func<UpdateWarehouseBinCommand, TValue>> value, string name, Action? extra)
    {
        var read = field.Compile();
        _ = When(c => read(c).HasValue, () =>
        {
            this.Required(value, name);
            extra?.Invoke();
        });
    }
}
