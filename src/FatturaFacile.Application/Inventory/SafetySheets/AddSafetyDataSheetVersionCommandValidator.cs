// <copyright file="AddSafetyDataSheetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Validates <see cref="AddSafetyDataSheetVersionCommand"/> (the legacy inline rules of "SafetyDataSheetController::addVersion").
/// </summary>
public sealed class AddSafetyDataSheetVersionCommandValidator : AbstractValidator<AddSafetyDataSheetVersionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddSafetyDataSheetVersionCommandValidator"/> class.
    /// </summary>
    public AddSafetyDataSheetVersionCommandValidator()
    {
        _ = RuleFor(c => c.File).Custom((file, context) => SafetySheetUploadRules.Check(context, "file", file));
        this.Required(c => c.RevisionDate.Value, "revision_date");
        this.Required(c => c.HazardClasses.Value, "hazard_classes");
        _ = RuleFor(c => c.HazardClasses.Value)
            .Custom((classes, context) =>
            {
                for (var index = 0; classes is not null && index < classes.Count; index++)
                {
                    if (classes[index].Length > SafetyDataSheetVersion.HazardClassMaxLength)
                    {
                        var key = $"hazard_classes.{index.ToString(CultureInfo.InvariantCulture)}";
                        context.AddFailure(key, $"The {key} field must not be greater than {SafetyDataSheetVersion.HazardClassMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
                    }
                }
            });
        this.MaxLength(c => c.SignalWord.Value, "signal_word", SafetyDataSheetVersion.SignalWordMaxLength);
        this.MaxLength(c => c.Notes.Value, "notes", SafetyDataSheetVersion.NotesMaxLength);
    }
}
