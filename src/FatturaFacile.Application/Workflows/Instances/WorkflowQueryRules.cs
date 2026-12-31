// <copyright file="WorkflowQueryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Rules shared by the list queries of the inbox.</summary>
public static class WorkflowQueryRules
{
    /// <summary>An optional value out of a list.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="allowed">The allowed.</param>
    public static void OneOf(ICollection<ValidationFailure> failures, string field, string? value, IReadOnlyList<string> allowed)
    {
        if (!string.IsNullOrEmpty(value) && !allowed.Contains(value, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    /// <summary>A page size between 1 and 100.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="value">The value.</param>
    public static void PageSize(ICollection<ValidationFailure> failures, string? value)
    {
        if (!string.IsNullOrEmpty(value)
            && (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) || size is < 1 or > 100))
        {
            ContractRules.Add(failures, "per_page", "The per page field must be between 1 and 100.");
        }
    }

    /// <summary>An optional date written as year-month-day.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <returns>The result.</returns>
    public static DateOnly? Date(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return date;
        }

        ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format Y-m-d.");
        return null;
    }
}
