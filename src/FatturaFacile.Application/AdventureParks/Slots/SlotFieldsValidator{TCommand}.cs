// <copyright file="SlotFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// The rules shared by the creation and the change of a slot; on a creation the times are required.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class SlotFieldsValidator<TCommand> : AbstractValidator<TCommand>
    where TCommand : SlotFields
{
    private const int MaxWeekdays = 7;

    /// <summary>
    /// Initializes a new instance of the <see cref="SlotFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">Whether the times are required.</param>
    protected SlotFieldsValidator(bool isCreate)
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var start = CheckTime(context, command.StartTime, "start_time", isCreate);
            var end = CheckTime(context, command.EndTime, "end_time", isCreate);
            if (start is not null && end is not null && SlotWindow.ToMinutes(end) <= SlotWindow.ToMinutes(start))
            {
                context.AddFailure("end_time", "The end time field must be a time after start time.");
            }

            if (command.WristbandColor.Value is { } colour && !AdventureParksDefaults.WristbandPalette.Contains(colour, StringComparer.Ordinal))
            {
                context.AddFailure("wristband_color", "The selected wristband color is invalid.");
            }

            CheckWeekdays(context, command.Weekdays);
            if (command.IsActive.HasValue && command.IsActive.Value is null)
            {
                context.AddFailure("is_active", "The is active field must be true or false.");
            }
        });
    }

    private static string? CheckTime(ValidationContext<TCommand> context, Optional<string?> field, string name, bool isCreate)
    {
        var label = name.Replace('_', ' ');
        if (!field.HasValue)
        {
            if (isCreate)
            {
                context.AddFailure(name, $"The {label} field is required.");
            }

            return null;
        }

        if (field.Value is null)
        {
            context.AddFailure(name, isCreate ? $"The {label} field is required." : $"The {label} field must match the format H:i.");
            return null;
        }

        if (!SlotWindow.IsValidTime(field.Value))
        {
            context.AddFailure(name, $"The {label} field must match the format H:i.");
            return null;
        }

        return field.Value;
    }

    private static void CheckWeekdays(ValidationContext<TCommand> context, Optional<IReadOnlyList<decimal>?> field)
    {
        if (field.Value is not { } days)
        {
            return;
        }

        if (days.Count > MaxWeekdays)
        {
            context.AddFailure("weekdays", "The weekdays field must not have more than 7 items.");
        }

        var seen = new HashSet<decimal>();
        for (var index = 0; index < days.Count; index++)
        {
            var key = string.Create(CultureInfo.InvariantCulture, $"weekdays.{index}");
            var day = days[index];
            if (day != decimal.Truncate(day))
            {
                context.AddFailure(key, $"The {key.Replace('_', ' ')} field must be an integer.");
            }
            else if (day is < 1 or > MaxWeekdays)
            {
                context.AddFailure(key, $"The {key} field must be between 1 and 7.");
            }
            else if (!seen.Add(day))
            {
                context.AddFailure(key, $"The {key} field has a duplicate value.");
            }
        }
    }
}
