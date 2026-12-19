// <copyright file="UpsertStaffingThresholdCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="UpsertStaffingThresholdCommand"/>.</summary>
public sealed class UpsertStaffingThresholdCommandValidator : AbstractValidator<UpsertStaffingThresholdCommand>
{
    private const decimal MaxCount = 10000m;

    private const decimal MaxPercent = 100m;

    /// <summary>Initializes a new instance of the <see cref="UpsertStaffingThresholdCommandValidator"/> class.</summary>
    public UpsertStaffingThresholdCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) =>
        {
            LmFieldRules.Range(context, "min_present_count", c.MinPresentCount, 0m, MaxCount, required: true);
            LmFieldRules.Range(context, "min_present_percent", c.MinPresentPercent, 0m, MaxPercent, required: true);
            if (c.EffectiveFrom is { } from && c.EffectiveTo is { } to && to < from)
            {
                context.AddFailure("effective_to", "The effective to field must be a date after or equal to effective from.");
            }

            LmFieldRules.Text(context, "notes", c.Notes, 500, required: false);
        });
    }
}
