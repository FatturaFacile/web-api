// <copyright file="DebtFilterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>The checks of the query-string filters of the lists of the dunning module; the values arrive as text.</summary>
public static class DebtFilterRules
{
    /// <summary>Checks that a required list was sent and is not null.</summary>
    /// <typeparam name="T">The type of the list.</typeparam>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <returns>Whether the list is there and can be checked further.</returns>
    public static bool Listed<T>(ICollection<ValidationFailure> failures, string field, Optional<T?> value)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.HasValue && value.Value is not null)
        {
            return true;
        }

        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
        return false;
    }

    /// <summary>Checks a filter that must be an identifier.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void Uuid(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { Length: > 0 } text && !Guid.TryParseExact(text, "D", out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }

    /// <summary>Checks a filter that must be a whole number in a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    public static void Whole(ICollection<ValidationFailure> failures, string field, Optional<string?> value, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is not { Length: > 0 } text)
        {
            return;
        }

        if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be an integer.");
        }
        else if (number < min || number > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be between {min.ToString(CultureInfo.InvariantCulture)} and {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Checks a filter that must be a "yyyy-MM-dd" date.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void Day(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { Length: > 0 } text && !DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format Y-m-d.");
        }
    }

    /// <summary>Checks a filter that must be a boolean flag.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void Flag(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (value.Value is { Length: > 0 } text && !IsFlag(text))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be true or false.");
        }
    }

    /// <summary>Reads a boolean flag sent as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for "true" and "1".</returns>
    public static bool IsTrue(string? value) =>
        value is not null && (string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase));

    /// <summary>Reads an identifier sent as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The identifier, or <see langword="null"/> when there is none.</returns>
    public static Guid? Id(string? value) => Guid.TryParseExact(value, "D", out var id) ? id : null;

    /// <summary>Reads a "yyyy-MM-dd" date sent as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The date, or <see langword="null"/> when there is none.</returns>
    public static DateOnly? DayOf(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static bool IsFlag(string text) =>
        string.Equals(text, "0", StringComparison.Ordinal)
        || string.Equals(text, "1", StringComparison.Ordinal)
        || string.Equals(text, "true", StringComparison.OrdinalIgnoreCase)
        || string.Equals(text, "false", StringComparison.OrdinalIgnoreCase);
}
