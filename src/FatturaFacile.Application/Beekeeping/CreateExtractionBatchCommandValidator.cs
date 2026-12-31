// <copyright file="CreateExtractionBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="CreateExtractionBatchCommand"/>.
/// </summary>
public sealed class CreateExtractionBatchCommandValidator : AbstractValidator<CreateExtractionBatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateExtractionBatchCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public CreateExtractionBatchCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(x => x.IntakeIds)
            .Must(ids => ids is { Count: >= 1 and <= 200 } && ids.All(id => id is not null))
            .OverridePropertyName("intake_ids")
            .WithMessage("The intake ids field must contain between 1 and 200 intakes.");
        _ = RuleFor(x => x.ExtractedOn).NotNull().OverridePropertyName("extracted_on").WithMessage("The extracted on field is required.");
        _ = RuleFor(x => x.ExtractedOn)
            .Must(day => day <= DateOnly.FromDateTime(clock.UtcNow))
            .When(x => x.ExtractedOn is not null)
            .OverridePropertyName("extracted_on")
            .WithMessage("The extracted on field must be a date before or equal to today.");
        _ = RuleFor(x => x.BotanicalOrigin)
            .Must(value => BeekeepingVocabulary.BotanicalOrigins.Contains(value, StringComparer.Ordinal))
            .When(x => x.BotanicalOrigin is not null)
            .OverridePropertyName("botanical_origin")
            .WithMessage("The selected botanical origin is invalid.");
        _ = RuleFor(x => x.ExtractedKg).InclusiveBetween(0.01m, 99999m).OverridePropertyName("extracted_kg");
        _ = RuleFor(x => x.HivesHarvested).InclusiveBetween(1, 2000).OverridePropertyName("hives_harvested");
        _ = RuleFor(x => x.TankCode).MaximumLength(40).OverridePropertyName("tank_code");
        _ = RuleFor(x => x.ProcessNotes).MaximumLength(2000).OverridePropertyName("process_notes");
    }
}
