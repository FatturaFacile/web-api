// <copyright file="PpeFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// The rules shared by the commands that write items.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class PpeFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : PpeFields
{
    private const decimal UsageHoursMax = 99_999_999.99m;

    /// <summary>
    /// Initializes a new instance of the <see cref="PpeFieldsValidator{TCommand}"/> class.
    /// </summary>
    protected PpeFieldsValidator()
    {
        Choice(c => c.Size, "size", PpeSizes.All);
        Between(c => c.MinHeightCm, "min_height_cm", 30, 260);
        Between(c => c.MaxHeightCm, "max_height_cm", 30, 260);
        Between(c => c.MinWeightKg, "min_weight_kg", 1, 320);
        Between(c => c.MaxWeightKg, "max_weight_kg", 1, 320);
        NotBelow(c => c.MaxHeightCm, c => c.MinHeightCm, "max_height_cm", "min_height_cm");
        NotBelow(c => c.MaxWeightKg, c => c.MinWeightKg, "max_weight_kg", "min_weight_kg");
        Text(c => c.Brand, "brand", PpeAsset.BrandMaxLength);
        Text(c => c.Model, "model", PpeAsset.BrandMaxLength);
        Text(c => c.BatchNumber, "batch_number", PpeAsset.BatchNumberMaxLength);
        Text(c => c.Notes, "notes", PpeAsset.NotesMaxLength);
        Choice(c => c.Status, "status", PpeStatuses.All);
        AtLeast(c => c.RentalCycleCount, "rental_cycle_count", 0);
        AtLeast(c => c.CumulativeUsageHours, "cumulative_usage_hours", 0m);
        _ = RuleFor(c => c.CumulativeUsageHours.Value)
            .Must(value => value is null or <= UsageHoursMax)
            .WithMessage($"The cumulative usage hours field must not be greater than {UsageHoursMax.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName("cumulative_usage_hours");
    }

    /// <summary>Requires the category and the end of the lifespan.</summary>
    /// <param name="isCreate">Whether the fields must be present; otherwise they only cannot be emptied.</param>
    protected void RequireIdentity(bool isCreate)
    {
        RequiredChoice(c => c.Category, "category", PpeCategories.All, _ => isCreate);
        _ = RuleFor(c => c.ManufacturerMaxLifespanDate.Value)
            .NotNull()
            .WithMessage("The manufacturer max lifespan date field is required.")
            .When(c => isCreate || c.ManufacturerMaxLifespanDate.HasValue)
            .OverridePropertyName("manufacturer_max_lifespan_date");
    }

    private void Between(Func<TCommand, Optional<int?>> get, string field, int minimum, int maximum) =>
        _ = RuleFor(c => get(c).Value)
            .Must(value => value is null || (value >= minimum && value <= maximum))
            .WithMessage($"The {Label(field)} field must be between {minimum.ToString(CultureInfo.InvariantCulture)} and {maximum.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName(field);

    private void NotBelow(Func<TCommand, Optional<int?>> maximum, Func<TCommand, Optional<int?>> minimum, string field, string other) =>
        _ = RuleFor(c => maximum(c).Value)
            .Must((command, value) => value is null || minimum(command).Value is not { } floor || value >= floor)
            .WithMessage($"The {Label(field)} field must be greater than or equal to {Label(other)}.")
            .OverridePropertyName(field);
}
