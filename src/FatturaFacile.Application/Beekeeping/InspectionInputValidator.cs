// <copyright file="InspectionInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="InspectionInput"/>.
/// </summary>
public sealed class InspectionInputValidator : AbstractValidator<InspectionInput>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InspectionInputValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public InspectionInputValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(x => x.InspectedAt.Value)
            .Must(at => at <= clock.UtcNow)
            .When(x => x.InspectedAt.Value.HasValue)
            .OverridePropertyName("inspected_at")
            .WithMessage("The inspected at field must be a date before or equal to now.");
        _ = RuleFor(x => x.Weather.Value).MaximumLength(30).OverridePropertyName("weather");
        _ = RuleFor(x => x.TemperatureC.Value).InclusiveBetween(-30m, 50m).OverridePropertyName("temperature_c");
        _ = RuleFor(x => x.BroodFrames.Value).InclusiveBetween(0, 40).OverridePropertyName("brood_frames");
        _ = RuleFor(x => x.StoreFrames.Value).InclusiveBetween(0, 40).OverridePropertyName("store_frames");
        _ = RuleFor(x => x.SupersAdded.Value).InclusiveBetween(0, 12).OverridePropertyName("supers_added");
        _ = RuleFor(x => x.SupersRemoved.Value).InclusiveBetween(0, 12).OverridePropertyName("supers_removed");
        _ = RuleFor(x => x.SwarmCellsFound.Value).InclusiveBetween(0, 60).OverridePropertyName("swarm_cells_found");
        _ = RuleFor(x => x.SwarmCellsDestroyed.Value).InclusiveBetween(0, 60).OverridePropertyName("swarm_cells_destroyed");
        _ = RuleFor(x => x.SwarmCellsDestroyed.Value)
            .Must((x, destroyed) => destroyed <= (x.SwarmCellsFound.Value ?? 0))
            .When(x => x.SwarmCellsDestroyed.Value.HasValue)
            .OverridePropertyName("swarm_cells_destroyed")
            .WithMessage("The swarm cells destroyed field must be less than or equal to swarm cells found.");
        _ = RuleFor(x => x.FeedingType.Value)
            .Must(type => BeekeepingVocabulary.FeedingTypes.Contains(type, StringComparer.Ordinal))
            .When(x => x.FeedingType.Value is not null)
            .OverridePropertyName("feeding_type")
            .WithMessage("The selected feeding type is invalid.");
        _ = RuleFor(x => x.FeedingKg.Value)
            .NotNull()
            .When(x => x.FeedingType.Value is not null)
            .OverridePropertyName("feeding_kg")
            .WithMessage("The feeding kg field is required when feeding type is present.");
        _ = RuleFor(x => x.FeedingKg.Value).InclusiveBetween(0m, 50m).OverridePropertyName("feeding_kg");
        _ = RuleFor(x => x.StrengthScore.Value).InclusiveBetween(1, 5).OverridePropertyName("strength_score");
        _ = RuleFor(x => x.Observations.Value).MaximumLength(2000).OverridePropertyName("observations");
    }
}
