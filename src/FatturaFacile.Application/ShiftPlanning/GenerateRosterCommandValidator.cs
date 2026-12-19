// <copyright file="GenerateRosterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ShiftPlanning;
using FluentValidation;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Validates <see cref="GenerateRosterCommand"/>.</summary>
public sealed class GenerateRosterCommandValidator : AbstractValidator<GenerateRosterCommand>
{
    private const int MaxOpenSlots = 50;

    /// <summary>Initializes a new instance of the <see cref="GenerateRosterCommandValidator"/> class.</summary>
    public GenerateRosterCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.PeriodType))
            {
                context.AddFailure("period_type", "The period type field is required.");
            }
            else if (!RosterPeriodTypes.All.Contains(command.PeriodType, StringComparer.Ordinal))
            {
                context.AddFailure("period_type", "The selected period type is invalid.");
            }

            if (command.StartDate is null)
            {
                context.AddFailure("start_date", "The start date field is required.");
            }

            if (command.Jurisdiction is { Length: > 0 } jurisdiction && !RosterJurisdictions.All.Contains(jurisdiction, StringComparer.Ordinal))
            {
                context.AddFailure("jurisdiction", "The selected jurisdiction is invalid.");
            }

            ValidatePattern(command, context);
            ValidateIds(command.EmployeeIds, "employee_ids", command.Pattern is not null, context);
            ValidateIds(command.ShiftTemplateIds, "shift_template_ids", command.Pattern is not null, context);
            ValidateOpenSlots(command.OpenSlots, context);
        });
    }

    private static void ValidatePattern(GenerateRosterCommand command, ValidationContext<GenerateRosterCommand> context)
    {
        if (command.Pattern is null)
        {
            if (command.SourcePeriodId is null)
            {
                context.AddFailure("pattern", "The pattern field is required when source period id is not present.");
            }
        }
        else if (!RosterRotationPatterns.All.Contains(command.Pattern, StringComparer.Ordinal))
        {
            context.AddFailure("pattern", "The selected pattern is invalid.");
        }
    }

    private static void ValidateIds(IReadOnlyList<Guid?>? ids, string field, bool required, ValidationContext<GenerateRosterCommand> context)
    {
        var label = field.Replace('_', ' ');
        if (ids is null || ids.Count == 0)
        {
            if (required)
            {
                context.AddFailure(field, ids is null ? "The " + label + " field is required when pattern is present." : "The " + label + " field must have at least 1 items.");
            }

            return;
        }

        for (var index = 0; index < ids.Count; index++)
        {
            if (ids[index] is null)
            {
                var key = field + "." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, "The " + key.Replace('_', ' ') + " field must be a valid UUID.");
            }
        }
    }

    private static void ValidateOpenSlots(IReadOnlyDictionary<string, decimal>? slots, ValidationContext<GenerateRosterCommand> context)
    {
        if (slots is null)
        {
            return;
        }

        foreach (var (key, value) in slots)
        {
            var name = "open_slots." + key;
            if (!Guid.TryParse(key, out _))
            {
                context.AddFailure(name, "The open slots field has an invalid template.");
            }
            else if (value != decimal.Truncate(value))
            {
                context.AddFailure(name, "The " + name + " field must be an integer.");
            }
            else if (value < 1)
            {
                context.AddFailure(name, "The " + name + " field must be at least 1.");
            }
            else if (value > MaxOpenSlots)
            {
                context.AddFailure(name, "The " + name + " field must not be greater than 50.");
            }
        }
    }
}
