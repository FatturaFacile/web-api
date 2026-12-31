// <copyright file="SaveLoadingDockCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="SaveLoadingDockCommand"/>.</summary>
public sealed class SaveLoadingDockCommandValidator : AbstractValidator<SaveLoadingDockCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveLoadingDockCommandValidator"/> class.</summary>
    public SaveLoadingDockCommandValidator()
    {
        _ = When(c => c.Id == null, () =>
        {
            _ = RuleFor(c => c.Input.WarehouseId).NotNull().OverridePropertyName("warehouse_id");
            _ = RuleFor(c => c.Input.Code).NotEmpty().OverridePropertyName("code");
            _ = RuleFor(c => c.Input.Name).NotEmpty().OverridePropertyName("name");
            _ = RuleFor(c => c.Input.DockType).NotEmpty().OverridePropertyName("dock_type");
        });
        _ = RuleFor(c => c.Input.Code).MaximumLength(30).OverridePropertyName("code");
        _ = RuleFor(c => c.Input.Name).MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(c => c.Input.DockType).Must(t => t == null || DockStatuses.DockTypes.Contains(t, StringComparer.Ordinal)).OverridePropertyName("dock_type");
        _ = RuleFor(c => c.Input.HourlyCapacityPallets).InclusiveBetween(1, 1000).OverridePropertyName("hourly_capacity_pallets");
        _ = RuleFor(c => c.Input.MaxVehicleLengthM).InclusiveBetween(1, 40).OverridePropertyName("max_vehicle_length_m");
        _ = RuleForEach(c => c.Input.RequiredEquipment).Must(DockStatuses.Equipment.Contains).OverridePropertyName("required_equipment");
        _ = RuleFor(c => c.Input.OperatingHours).Must(ValidHours).OverridePropertyName("operating_hours");
        _ = RuleFor(c => c.Input.SlotCalculationRules).Must(ValidRules).OverridePropertyName("slot_calculation_rules");
    }

    private static bool ValidHours(DockOperatingHours? hours) =>
        hours is null || (hours.Weekly is not null && hours.BufferMinutes is null or (>= 0 and <= 120)
            && hours.Weekly.Values.All(d => d is null || (Time(d.Open) && Time(d.Close) && (d.Breaks ?? []).All(b => Time(b.Start) && Time(b.End)))));

    private static bool ValidRules(DockSlotRules? rules) =>
        rules is null || (rules.BaseMinutes is null or (>= 0 and <= 600)
            && rules.MinutesPerPallet is null or (>= 0 and <= 60)
            && rules.MinutesPerParcel is null or (>= 0 and <= 60)
            && rules.MinSlotMinutes is null or (>= 5 and <= 600)
            && rules.MaxSlotMinutes is null or (>= 5 and <= 1440)
            && rules.GridMinutes is null or 5 or 10 or 15 or 20 or 30 or 60);

    private static bool Time(string? value) => TimeOnly.TryParseExact(value, "HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);
}
