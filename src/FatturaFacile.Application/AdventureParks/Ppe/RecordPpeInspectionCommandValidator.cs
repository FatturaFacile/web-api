// <copyright file="RecordPpeInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Validates an inspection: the annual one needs the license number of the competent person.
/// </summary>
public sealed class RecordPpeInspectionCommandValidator : AbstractValidator<RecordPpeInspectionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordPpeInspectionCommandValidator"/> class.
    /// </summary>
    public RecordPpeInspectionCommandValidator()
    {
        _ = RuleFor(c => c.InspectionType)
            .Must(value => value is not null && InspectionTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected inspection type is invalid.")
            .OverridePropertyName("inspection_type");
        _ = RuleFor(c => c.Outcome)
            .Must(value => value is not null && InspectionOutcomes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected outcome is invalid.")
            .OverridePropertyName("outcome");
        _ = RuleFor(c => c.InspectedOn)
            .NotNull()
            .WithMessage("The inspected on field is required.")
            .OverridePropertyName("inspected_on");
        _ = RuleFor(c => c.InspectorName)
            .MaximumLength(PpeInspectionLog.InspectorNameMaxLength)
            .WithMessage("The inspector name field must not be greater than 150 characters.")
            .OverridePropertyName("inspector_name");
        _ = RuleFor(c => c.InspectorLicenseNumber)
            .NotEmpty()
            .When(c => string.Equals(c.InspectionType, InspectionTypes.AnnualEn365, StringComparison.Ordinal), ApplyConditionTo.CurrentValidator)
            .WithMessage("The inspector license number field is required.")
            .MaximumLength(PpeInspectionLog.LicenseNumberMaxLength)
            .WithMessage("The inspector license number field must not be greater than 60 characters.")
            .OverridePropertyName("inspector_license_number");
        _ = RuleFor(c => c.Signature)
            .MaximumLength(AdventureParksDefaults.SignatureMaxLength)
            .WithMessage("The signature field must not be greater than 700000 characters.")
            .OverridePropertyName("signature");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(PpeAsset.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.")
            .OverridePropertyName("notes");
        _ = RuleFor(c => c.NextDueDate)
            .Must((command, next) => next is null || command.InspectedOn is not { } on || next >= on)
            .WithMessage("The next due date field must be a date after or equal to inspected on.")
            .OverridePropertyName("next_due_date");
        _ = RuleFor(c => c.Checklist)
            .Must(list => list is null || list.Count <= PpeInspectionLog.ChecklistMaxItems)
            .WithMessage("The checklist field must not have more than 50 items.")
            .OverridePropertyName("checklist");
        _ = RuleFor(c => c).Custom(ValidateChecklist);
    }

    private static void ValidateChecklist(RecordPpeInspectionCommand command, ValidationContext<RecordPpeInspectionCommand> context)
    {
        var items = command.Checklist ?? [];
        for (var index = 0; index < items.Count; index++)
        {
            var key = items[index].Key;
            if (string.IsNullOrWhiteSpace(key) || key.Length > PpeInspectionLog.ChecklistKeyMaxLength)
            {
                context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"checklist.{index}.key"), "The key is required and must not be greater than 60 characters.");
            }

            if (items[index].Ok is null)
            {
                context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"checklist.{index}.ok"), "The ok field is required.");
            }
        }
    }
}
