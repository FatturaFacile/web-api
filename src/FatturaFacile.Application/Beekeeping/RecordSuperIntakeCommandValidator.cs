// <copyright file="RecordSuperIntakeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="RecordSuperIntakeCommand"/>.
/// </summary>
public sealed class RecordSuperIntakeCommandValidator : AbstractValidator<RecordSuperIntakeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordSuperIntakeCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public RecordSuperIntakeCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(x => x.ApiaryId).NotNull().OverridePropertyName("apiary_id").WithMessage("The apiary id field is required.");
        _ = RuleFor(x => x.HarvestedOn).NotNull().OverridePropertyName("harvested_on").WithMessage("The harvested on field is required.");
        _ = RuleFor(x => x.HarvestedOn)
            .Must(day => day <= DateOnly.FromDateTime(clock.UtcNow))
            .When(x => x.HarvestedOn is not null)
            .OverridePropertyName("harvested_on")
            .WithMessage("The harvested on field must be a date before or equal to today.");
        _ = RuleFor(x => x.BotanicalOrigin)
            .Must(value => BeekeepingVocabulary.BotanicalOrigins.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("botanical_origin")
            .WithMessage("The selected botanical origin is invalid.");
        _ = RuleFor(x => x.SupersCount).NotNull().OverridePropertyName("supers_count").WithMessage("The supers count field is required.");
        _ = RuleFor(x => x.SupersCount).InclusiveBetween(1, 500).OverridePropertyName("supers_count");
        _ = RuleFor(x => x.GrossWeightKg).NotNull().OverridePropertyName("gross_weight_kg").WithMessage("The gross weight kg field is required.");
        _ = RuleFor(x => x.GrossWeightKg).InclusiveBetween(0m, 99999m).OverridePropertyName("gross_weight_kg");
        _ = RuleFor(x => x.NetWeightKg).NotNull().OverridePropertyName("net_weight_kg").WithMessage("The net weight kg field is required.");
        _ = RuleFor(x => x.NetWeightKg).InclusiveBetween(0m, 99999m).OverridePropertyName("net_weight_kg");
        _ = RuleFor(x => x.NetWeightKg)
            .Must((x, net) => net <= x.GrossWeightKg)
            .When(x => x.NetWeightKg is not null && x.GrossWeightKg is not null)
            .OverridePropertyName("net_weight_kg")
            .WithMessage("The net weight kg field must be less than or equal to gross weight kg.");
        _ = RuleFor(x => x.Notes).MaximumLength(2000).OverridePropertyName("notes");
    }
}
