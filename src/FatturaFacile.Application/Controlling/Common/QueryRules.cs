// <copyright file="QueryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Common;

/// <summary>The checks of the values of a query string, which arrive as text (the Laravel "validate" calls of the controllers).</summary>
public static class QueryRules
{
    /// <summary>Checks a whole number.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The text.</param>
    /// <param name="required">Whether the value must be sent.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void WholeNumber(ICollection<ValidationFailure> failures, string field, string? value, bool required, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (Missing(failures, field, value, required))
        {
            return;
        }

        if (!int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be an integer.");
        }
        else if (number < min || number > max)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be between {min.ToString(CultureInfo.InvariantCulture)} and {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>Checks a calendar date.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The text ("yyyy-MM-dd").</param>
    /// <returns>The date, or null when it is absent or invalid.</returns>
    public static DateOnly? Date(ICollection<ValidationFailure> failures, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (Missing(failures, field, value, required: false))
        {
            return null;
        }

        if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid date.");
        return null;
    }

    /// <summary>Checks an identifier.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The text.</param>
    public static void Uuid(ICollection<ValidationFailure> failures, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!Missing(failures, field, value, required: false) && !Guid.TryParse(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }

    /// <summary>Checks a value of a closed list.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The text.</param>
    /// <param name="allowed">The accepted values.</param>
    public static void OneOf(ICollection<ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!Missing(failures, field, value, required: false) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private static bool Missing(ICollection<ValidationFailure> failures, string field, string? value, bool required)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        if (required)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
        }

        return true;
    }
}
