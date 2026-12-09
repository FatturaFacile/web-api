// <copyright file="YearRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// The rule of a year parameter of a query string: an integer from 2000 to 2100.
/// </summary>
public static class YearRules
{
    /// <summary>Lowest accepted year.</summary>
    public const int Min = 2000;

    /// <summary>Highest accepted year.</summary>
    public const int Max = 2100;

    /// <summary>Checks a year (or a quarter) written in a query string.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="value">The value.</param>
    /// <param name="field">The field name.</param>
    /// <param name="required">Whether a blank value is refused.</param>
    /// <param name="context">The validation context the failures are added to.</param>
    public static void Check<T>(string? value, string field, bool required, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(context);
        var label = field.Replace('_', ' ');
        if (QueryText.Clean(value) is null)
        {
            if (required)
            {
                context.AddFailure(field, $"The {label} field is required.");
            }

            return;
        }

        if (QueryText.WholeNumber(value) is not { } number)
        {
            context.AddFailure(field, $"The {label} field must be an integer.");
        }
        else if (number < Min)
        {
            context.AddFailure(field, $"The {label} field must be at least {Min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (number > Max)
        {
            context.AddFailure(field, $"The {label} field must not be greater than {Max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
