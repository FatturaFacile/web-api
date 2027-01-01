// <copyright file="SaveLoadingDockCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="SaveLoadingDockCommand"/>.</summary>
public sealed class SaveLoadingDockCommandValidator : AbstractValidator<SaveLoadingDockCommand>
{
    private static readonly int[] GridChoices = [5, 10, 15, 20, 30, 60];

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
        hours is null || (hours.Weekly is not null && Within(hours.BufferMinutes, 0, 120) && hours.Weekly.Values.All(ValidDay));

    private static bool ValidDay(DockDayHours? day) =>
        day is null || (Time(day.Open) && Time(day.Close) && (day.Breaks ?? []).All(b => Time(b.Start) && Time(b.End)));

    private static bool ValidRules(DockSlotRules? rules)
    {
        if (rules is null)
        {
            return true;
        }

        bool[] checks =
        [
            Within(rules.BaseMinutes, 0, 600),
            Within(rules.MinutesPerPallet, 0, 60),
            Within(rules.MinutesPerParcel, 0, 60),
            Within(rules.MinSlotMinutes, 5, 600),
            Within(rules.MaxSlotMinutes, 5, 1440),
            rules.GridMinutes is not { } grid || GridChoices.Contains(grid),
        ];
        return Array.TrueForAll(checks, ok => ok);
    }

    private static bool Within<T>(T? value, T minimum, T maximum)
        where T : struct, IComparable<T> =>
        value is not { } number || (number.CompareTo(minimum) >= 0 && number.CompareTo(maximum) <= 0);

    private static bool Time(string? value) => TimeOnly.TryParseExact(value, "HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);
}
