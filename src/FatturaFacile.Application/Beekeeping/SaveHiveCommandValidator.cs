// <copyright file="SaveHiveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Beekeeping;
using FluentValidation;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Validates <see cref="SaveHiveCommand"/>.
/// </summary>
public sealed class SaveHiveCommandValidator : AbstractValidator<SaveHiveCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveHiveCommandValidator"/> class.
    /// </summary>
    public SaveHiveCommandValidator()
    {
        _ = RuleFor(x => x.ApiaryId.Value)
            .NotNull()
            .When(x => x.Id is null || x.ApiaryId.HasValue)
            .OverridePropertyName("apiary_id")
            .WithMessage("The apiary id field is required.");
        _ = RuleFor(x => x.Code.Value)
            .NotEmpty().When(x => x.Id is null || x.Code.HasValue, ApplyConditionTo.CurrentValidator)
            .MaximumLength(40)
            .OverridePropertyName("code");
        _ = RuleFor(x => x.HiveType.Value)
            .Must(type => BeekeepingVocabulary.HiveTypes.Contains(type, StringComparer.Ordinal))
            .When(x => x.Id is null || x.HiveType.HasValue)
            .OverridePropertyName("hive_type")
            .WithMessage("The selected hive type is invalid.");
        _ = RuleFor(x => x.Origin.Value)
            .Must(origin => BeekeepingVocabulary.HiveOrigins.Contains(origin, StringComparer.Ordinal))
            .When(x => x.Origin.HasValue)
            .OverridePropertyName("origin")
            .WithMessage("The selected origin is invalid.");
        _ = RuleFor(x => x.Status.Value)
            .Must(status => BeekeepingVocabulary.HiveStatuses.Contains(status, StringComparer.Ordinal))
            .When(x => x.Status.HasValue)
            .OverridePropertyName("status")
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(x => x.QueenStatus.Value)
            .Must(status => BeekeepingVocabulary.QueenStatuses.Contains(status, StringComparer.Ordinal))
            .When(x => x.QueenStatus.HasValue)
            .OverridePropertyName("queen_status")
            .WithMessage("The selected queen status is invalid.");
        _ = RuleFor(x => x.QueenGeneticLine.Value)
            .Must(line => BeekeepingVocabulary.GeneticLines.Contains(line, StringComparer.Ordinal))
            .When(x => x.QueenGeneticLine.Value is not null)
            .OverridePropertyName("queen_genetic_line")
            .WithMessage("The selected queen genetic line is invalid.");
        _ = RuleFor(x => x.QueenYear.Value).InclusiveBetween(2000, 2100).OverridePropertyName("queen_year");
        _ = RuleFor(x => x.QueenBreeder.Value).MaximumLength(120).OverridePropertyName("queen_breeder");
        _ = RuleFor(x => x.QueenPedigreeRef.Value).MaximumLength(120).OverridePropertyName("queen_pedigree_ref");
        _ = RuleFor(x => x.BroodFrames.Value).InclusiveBetween(0, 40).OverridePropertyName("brood_frames");
        _ = RuleFor(x => x.StoreFrames.Value).InclusiveBetween(0, 40).OverridePropertyName("store_frames");
        _ = RuleFor(x => x.SupersCount.Value).InclusiveBetween(0, 12).OverridePropertyName("supers_count");
        _ = RuleFor(x => x.StrengthScore.Value).InclusiveBetween(1, 5).OverridePropertyName("strength_score");
        _ = RuleFor(x => x.Temperament.Value).MaximumLength(20).OverridePropertyName("temperament");
        _ = RuleFor(x => x.Notes.Value).MaximumLength(2000).OverridePropertyName("notes");
    }
}
