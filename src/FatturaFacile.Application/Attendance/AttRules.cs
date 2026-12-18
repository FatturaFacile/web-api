// <copyright file="AttRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validation shared by the attendance commands.</summary>
public static class AttRules
{
    /// <summary>Checks that a whole number sent is inside a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The greatest value.</param>
    public static void Range(ICollection<ValidationFailure> failures, string field, Optional<int?> value, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Or(fallback: null) is { } number && (number < min || number > max))
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must be between {min} and {max}."));
        }
    }

    /// <summary>Reads a date sent as a day (Y-m-d) or as an instant.</summary>
    /// <param name="text">The text.</param>
    /// <param name="utc">The instant in UTC; a day is read as the start of that day in the company time zone.</param>
    /// <returns>True when the text is a date.</returns>
    public static bool TryDate(string? text, out DateTime utc)
    {
        utc = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        if (DateOnly.TryParseExact(text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            utc = TimeClock.StartOfDayUtc(day);
            return true;
        }

        return TimeClock.TryParse(text, out utc);
    }

    /// <summary>Checks a date sent as a day or as an instant.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    public static void CheckDate(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Or(fallback: null) is { } text && !TryDate(text, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid date.");
        }
    }
}
