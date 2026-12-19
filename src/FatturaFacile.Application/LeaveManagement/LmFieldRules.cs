// <copyright file="LmFieldRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The field rules the leave management validators share, worded like the Laravel messages.</summary>
public static class LmFieldRules
{
    /// <summary>Checks a text: optional or required, at most a number of characters.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The text.</param>
    /// <param name="max">The most characters.</param>
    /// <param name="required">Whether the text must be sent.</param>
    public static void Text<T>(ValidationContext<T> context, string field, string? value, int max, bool required)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required)
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }
        }
        else if (value.Length > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max} characters."));
        }
    }

    /// <summary>Checks that a text is one of the accepted values.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The text.</param>
    /// <param name="allowed">The accepted values.</param>
    /// <param name="required">Whether the text must be sent.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, string? value, IReadOnlyList<string> allowed, bool required)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(allowed);
        if (string.IsNullOrEmpty(value))
        {
            if (required)
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }
        }
        else if (!allowed.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Checks that a number lies between two bounds.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The number.</param>
    /// <param name="min">The least value.</param>
    /// <param name="max">The greatest value.</param>
    /// <param name="required">Whether the number must be sent.</param>
    public static void Range<T>(ValidationContext<T> context, string field, decimal? value, decimal min, decimal max, bool required)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (value is not { } number)
        {
            if (required)
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }

            return;
        }

        if (number < min)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must be at least {min}."));
        }
        else if (number > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max}."));
        }
    }

    /// <summary>Checks that a value was sent.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value, or null when it was not sent.</param>
    public static void Required<T>(ValidationContext<T> context, string field, object? value)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (value is null)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
    }

    /// <summary>Checks that a text matches a pattern, when it was sent.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The text.</param>
    /// <param name="pattern">The pattern the whole text must match.</param>
    public static void Matches<T>(ValidationContext<T> context, string field, string? value, System.Text.RegularExpressions.Regex pattern)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(pattern);
        if (!string.IsNullOrEmpty(value) && !pattern.IsMatch(value))
        {
            context.AddFailure(field, $"The {Label(field)} field format is invalid.");
        }
    }

    /// <summary>Gets the label of a field: the name with spaces.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The label.</returns>
    public static string Label(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return field.Replace('_', ' ');
    }
}
