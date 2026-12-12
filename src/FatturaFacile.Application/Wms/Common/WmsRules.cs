// <copyright file="WmsRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// The field rules the WMS forms share, worded like the Laravel form requests of the module.
/// </summary>
public static class WmsRules
{
    private static readonly string[] BooleanWords = ["true", "false", "1", "0"];

    /// <summary>Checks that a code has the characters of the Laravel "regex:/^[A-Za-z0-9._-]+$/" rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void CodeFormat(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { Length: > 0 } text && !text.All(IsCodeCharacter))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field format is invalid.");
        }
    }

    /// <summary>Checks an integer field against a range ("integer", "min:" and "max:").</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent and filled.</param>
    /// <param name="range">The lowest and the highest value.</param>
    public static void WholeNumberRange(ICollection<ValidationFailure> failures, string field, Optional<int?> value, Presence presence, (int Min, int Max) range)
    {
        if (!ContractRules.Filled(failures, field, value, presence))
        {
            return;
        }

        var number = value.Value!.Value;
        if (number < range.Min)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be at least {range.Min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (number > range.Max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {range.Max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Checks a "H:i" time of the day ("date_format:H:i").</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void TimeOfDay(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { } text && ParseTime(text) is null)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format H:i.");
        }
    }

    /// <summary>Parses a "H:i" time of the day.</summary>
    /// <param name="text">The text, such as "17:30".</param>
    /// <returns>The time, or null when the text is not a valid time.</returns>
    public static TimeOnly? ParseTime(string? text) =>
        text is { Length: 5 } && IsTime(text) ? new TimeOnly(((text[0] - '0') * 10) + (text[1] - '0'), ((text[3] - '0') * 10) + (text[4] - '0')) : null;

    /// <summary>Checks that a sent value is a boolean filter ("true", "false", "1" or "0").</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The raw query value.</param>
    public static void BooleanFilter(ICollection<ValidationFailure> failures, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!string.IsNullOrEmpty(value) && !BooleanWords.Contains(value, StringComparer.OrdinalIgnoreCase))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be true or false.");
        }
    }

    /// <summary>Checks that a sent query filter is a UUID ("uuid").</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The raw query value.</param>
    public static void UuidFilter(ICollection<ValidationFailure> failures, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!string.IsNullOrEmpty(value) && !Guid.TryParse(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }

    /// <summary>Checks that a sent query filter is one of the accepted values ("in:").</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The raw query value.</param>
    /// <param name="allowed">The accepted values.</param>
    public static void ChoiceFilter(ICollection<ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!string.IsNullOrEmpty(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    /// <summary>Checks the length of a sent query filter ("max:").</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The raw query value.</param>
    /// <param name="maxLength">The longest accepted text.</param>
    public static void MaxLengthFilter(ICollection<ValidationFailure> failures, string field, string? value, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value is not null && value.Length > maxLength)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>Reads a boolean filter checked by <see cref="BooleanFilter"/>.</summary>
    /// <param name="value">The raw query value.</param>
    /// <returns>The flag, or null when the filter is not sent.</returns>
    public static bool? ReadBooleanFilter(string? value) =>
        string.IsNullOrEmpty(value) ? null : string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    private static bool IsCodeCharacter(char c) => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-';

    private static bool IsTime(string text)
    {
        if (text[2] != ':' || !char.IsAsciiDigit(text[0]) || !char.IsAsciiDigit(text[1]))
        {
            return false;
        }

        var hours = ((text[0] - '0') * 10) + (text[1] - '0');
        return hours < 24 && char.IsAsciiDigit(text[3]) && char.IsAsciiDigit(text[4]) && text[3] < '6';
    }
}
