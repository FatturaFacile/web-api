// <copyright file="ShiftValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The field rules of the shift planning forms, worded like the Laravel form requests.</summary>
public static class ShiftValidation
{
    /// <summary>The format of the times of a shift type.</summary>
    public const string TimeFormat = "HH:mm";

    /// <summary>The most steps of a sequence.</summary>
    public const int MaximumSteps = 366;

    /// <summary>The most employees a generation can name.</summary>
    public const int MaximumEmployees = 1000;

    /// <summary>The highest break of a shift type, in minutes.</summary>
    public const int MaximumBreakMinutes = 480;

    /// <summary>The highest offset of a sequence assignment, in days.</summary>
    public const int MaximumOffsetDays = 365;

    /// <summary>The highest number of people a staffing need asks for.</summary>
    public const int MaximumRequiredCount = 1000;

    /// <summary>Checks the values of a shift type.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The sent values.</param>
    public static void Check(ICollection<ValidationFailure> failures, ShiftTypeFields fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "code", fields.Code, Presence.Required, 20);
        ContractRules.Text(failures, "name", fields.Name, Presence.Required, 120);
        ContractRules.OneOf(failures, "category", fields.Category, Presence.Required, ShiftCategories.All);
        var needsTimes = ShiftCategories.NeedsTimes(fields.Category.Or(fallback: null));
        Clock(failures, "start_time", fields.StartTime, needsTimes);
        Clock(failures, "end_time", fields.EndTime, needsTimes);
        Whole(failures, "break_minutes", fields.BreakMinutes, 0, MaximumBreakMinutes);
        _ = ContractRules.Filled(failures, "is_paid_absence", fields.IsPaidAbsence, Presence.RequiredWhenSent);
        ContractRules.Text(failures, "color", fields.Color, Presence.Optional, 9);
        _ = ContractRules.Filled(failures, "is_active", fields.IsActive, Presence.RequiredWhenSent);
    }

    /// <summary>Checks a local time written "HH:mm".</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="required">Whether the time has to be sent.</param>
    public static void Clock(ICollection<ValidationFailure> failures, string field, Optional<string?> value, bool required)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is not { } text)
        {
            if (required)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            }

            return;
        }

        if (ParseClock(text) is null)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format H:i.");
        }
    }

    /// <summary>Reads a local time written "HH:mm".</summary>
    /// <param name="text">The text.</param>
    /// <returns>The time, or null when the text is not a time.</returns>
    public static TimeOnly? ParseClock(string? text) =>
        text is { Length: 5 } && !text.StartsWith("24", StringComparison.Ordinal) && TimeOnly.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;

    /// <summary>Checks a whole number that may be left out but is not null when sent.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void Whole(ICollection<ValidationFailure> failures, string field, Optional<int?> value, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!ContractRules.Filled(failures, field, value, Presence.RequiredWhenSent))
        {
            return;
        }

        var number = value.Value!.Value;
        if (number < min || number > max)
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must be between {min} and {max}."));
        }
    }

    /// <summary>Checks that a last day does not precede a first day.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field of the last day.</param>
    /// <param name="first">The first day.</param>
    /// <param name="firstField">The field of the first day.</param>
    /// <param name="last">The last day.</param>
    public static void Span(ICollection<ValidationFailure> failures, string field, Optional<DateOnly?> first, string firstField, Optional<DateOnly?> last)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (first.Or(fallback: null) is { } from && last.Or(fallback: null) is { } to && to < from)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a date after or equal to {ContractRules.Label(firstField)}.");
        }
    }
}
