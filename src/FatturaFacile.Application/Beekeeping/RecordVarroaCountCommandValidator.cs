// <copyright file="RecordVarroaCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="RecordVarroaCountCommand"/>.
/// </summary>
public sealed class RecordVarroaCountCommandValidator : AbstractValidator<RecordVarroaCountCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordVarroaCountCommandValidator"/> class.
    /// </summary>
    /// <param name="clock">The clock.</param>
    public RecordVarroaCountCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(x => x.HiveId)
            .NotNull()
            .OverridePropertyName("hive_id")
            .WithMessage("The hive id field is required.");
        _ = RuleFor(x => x.CountedOn)
            .NotNull()
            .OverridePropertyName("counted_on")
            .WithMessage("The counted on field is required.");
        _ = RuleFor(x => x.MitesPerDay)
            .NotNull()
            .OverridePropertyName("mites_per_day")
            .WithMessage("The mites per day field is required.");
        _ = RuleFor(x => x.CountType)
            .Must(value => BeekeepingVocabulary.VarroaCountTypes.Contains(value, StringComparer.Ordinal))
            .OverridePropertyName("count_type")
            .WithMessage("The selected count type is invalid.");
        _ = RuleFor(x => x.CountedOn)
            .Must(day => day <= DateOnly.FromDateTime(clock.UtcNow))
            .When(x => x.CountedOn is not null)
            .OverridePropertyName("counted_on")
            .WithMessage("The counted on field must be a date before or equal to today.");
        _ = RuleFor(x => x.MitesPerDay).InclusiveBetween(0m, 10000m).OverridePropertyName("mites_per_day");
    }
}
