// <copyright file="ContractRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation.Results;

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// The field rules of the recurring contract forms, worded like the Laravel form requests ("The title field is required.").
/// Every method adds its failures to a list; a field that was not sent passes unless it is required.
/// </summary>
public static class ContractRules
{
    /// <summary>Checks a text field.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="maxLength">The longest text.</param>
    public static void Text(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Presence presence, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!Present(failures, field, value.HasValue, value.Value is null, presence))
        {
            return;
        }

        if (value.Value!.Length > maxLength)
        {
            Add(failures, field, $"The {Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>Checks a field that must be one of a list.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="allowed">The accepted values.</param>
    public static void OneOf(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Presence presence, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!Present(failures, field, value.HasValue, value.Value is null, presence))
        {
            return;
        }

        if (!allowed.Contains(value.Value, StringComparer.Ordinal))
        {
            Add(failures, field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Checks a "yyyy-MM" month.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    public static void Period(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!Present(failures, field, value.HasValue, value.Value is null, presence))
        {
            return;
        }

        if (!IsPeriod(value.Value!))
        {
            Add(failures, field, $"The {Label(field)} field format is invalid.");
        }
    }

    /// <summary>Checks that a value was sent and filled when the field is required.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <returns>Whether the field is filled and can be checked further.</returns>
    public static bool Filled<T>(ICollection<ValidationFailure> failures, string field, Optional<T?> value, Presence presence)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(failures);
        return Present(failures, field, value.HasValue, value.Value is null, presence);
    }

    /// <summary>Checks an integer field with a lower bound.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="min">The lowest value.</param>
    public static void WholeNumber(ICollection<ValidationFailure> failures, string field, Optional<int?> value, Presence presence, int min)
    {
        if (Filled(failures, field, value, presence) && value.Value!.Value < min)
        {
            Add(failures, field, $"The {Label(field)} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Checks a decimal field against a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="min">The lowest value, or null.</param>
    /// <param name="max">The highest value, or null.</param>
    /// <param name="minExclusive">Whether the lowest value itself is refused.</param>
    public static void Amount(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, Presence presence, decimal? min, decimal? max, bool minExclusive = false)
    {
        if (!Filled(failures, field, value, presence))
        {
            return;
        }

        var number = value.Value!.Value;
        if (min is { } low && (minExclusive ? number <= low : number < low))
        {
            var lowText = low.ToString(CultureInfo.InvariantCulture);
            var below = minExclusive
                ? $"The {Label(field)} field must be greater than {lowText}."
                : $"The {Label(field)} field must be at least {lowText}.";
            Add(failures, field, below);
        }
        else if (max is { } high && number > high)
        {
            var highText = high.ToString(CultureInfo.InvariantCulture);
            var above = min is { } floor
                ? $"The {Label(field)} field must be between {floor.ToString(CultureInfo.InvariantCulture)} and {highText}."
                : $"The {Label(field)} field must not be greater than {highText}.";
            Add(failures, field, above);
        }
    }

    /// <summary>Adds a failure.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="message">The message.</param>
    public static void Add(ICollection<ValidationFailure> failures, string field, string message)
    {
        ArgumentNullException.ThrowIfNull(failures);
        failures.Add(new ValidationFailure(field, message));
    }

    /// <summary>Writes a field name as words, as Laravel does in its messages.</summary>
    /// <param name="field">The field name ("lines.0.unit_price").</param>
    /// <returns>The words ("lines.0.unit price").</returns>
    public static string Label(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return field.Replace('_', ' ');
    }

    private static bool IsPeriod(string value) =>
        value.Length == 7 && value[4] == '-' && value.Where((_, index) => index != 4).All(char.IsAsciiDigit)
            && int.Parse(value.AsSpan(5), NumberStyles.None, CultureInfo.InvariantCulture) is >= 1 and <= 12;

    private static bool Present(ICollection<ValidationFailure> failures, string field, bool hasValue, bool isNull, Presence presence)
    {
        if (hasValue && !isNull)
        {
            return true;
        }

        if (presence == Presence.Required || (presence == Presence.RequiredWhenSent && hasValue))
        {
            Add(failures, field, $"The {Label(field)} field is required.");
        }

        return false;
    }
}
