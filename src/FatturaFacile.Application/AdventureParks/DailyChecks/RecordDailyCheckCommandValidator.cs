// <copyright file="RecordDailyCheckCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// Validates an opening check.
/// </summary>
public sealed class RecordDailyCheckCommandValidator : AbstractValidator<RecordDailyCheckCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordDailyCheckCommandValidator"/> class.
    /// </summary>
    public RecordDailyCheckCommandValidator()
    {
        _ = RuleFor(c => c.CheckDate)
            .NotNull()
            .WithMessage("The check date field is required.")
            .OverridePropertyName("check_date");
        _ = RuleFor(c => c.CheckedByName)
            .NotEmpty()
            .WithMessage("The checked by name field is required.")
            .MaximumLength(DailyCourseCheck.CheckedByNameMaxLength)
            .WithMessage("The checked by name field must not be greater than 150 characters.")
            .OverridePropertyName("checked_by_name");
        _ = RuleFor(c => c.Items)
            .Must(items => items is { Count: > 0 and <= DailyCourseCheck.MaxItems })
            .WithMessage("The items field must have between 1 and 50 items.")
            .OverridePropertyName("items");
        _ = RuleFor(c => c.Signature)
            .NotEmpty()
            .WithMessage("The signature field is required.")
            .MaximumLength(AdventureParksDefaults.SignatureMaxLength)
            .WithMessage("The signature field must not be greater than 700000 characters.")
            .OverridePropertyName("signature");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(DailyCourseCheck.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
        _ = RuleFor(c => c).Custom(ValidateItems);
    }

    private static void ValidateItems(RecordDailyCheckCommand command, ValidationContext<RecordDailyCheckCommand> context)
    {
        var items = command.Items ?? [];
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            if (item.Key is null || !AdventureParksDefaults.DailyCheckItems.Contains(item.Key, StringComparer.Ordinal))
            {
                context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"items.{index}.key"), "The selected key is invalid.");
            }

            if (item.Ok is null)
            {
                context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"items.{index}.ok"), "The ok field is required.");
            }

            if (item.Notes?.Length > DailyCourseCheck.ItemNotesMaxLength)
            {
                context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"items.{index}.notes"), "The notes field must not be greater than 500 characters.");
            }
        }
    }
}
