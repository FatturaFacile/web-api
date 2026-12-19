// <copyright file="PayrollPeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The validation rules of the year and the month that the payroll requests share.</summary>
public static class PayrollPeriodRules
{
    /// <summary>The first year a request can name.</summary>
    public const int MinimumYear = 2000;

    /// <summary>The last year a request can name.</summary>
    public const int MaximumYear = 2100;

    /// <summary>Checks a required year.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="year">The year.</param>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The name of the field.</param>
    public static void CheckYear<T>(int? year, ValidationContext<T> context, string field = "year")
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (year is not { } value)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field is required.");
        }
        else if (value is < MinimumYear or > MaximumYear)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must be between {MinimumYear} and {MaximumYear}."));
        }
    }

    /// <summary>Checks a required month.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="month">The month.</param>
    /// <param name="context">The validation context.</param>
    public static void CheckMonth<T>(int? month, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (month is not { } value)
        {
            context.AddFailure("month", "The month field is required.");
        }
        else if (value is < 1 or > 12)
        {
            context.AddFailure("month", "The month field must be between 1 and 12.");
        }
    }
}
