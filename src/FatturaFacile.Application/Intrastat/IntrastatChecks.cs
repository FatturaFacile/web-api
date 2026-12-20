// <copyright file="IntrastatChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>The rules the validators of the INTRASTAT commands share, with the messages of a Laravel form request.</summary>
public static class IntrastatChecks
{
    /// <summary>Checks the length of a text; an absent or null value passes.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="max">The longest length.</param>
    public static void Text<T>(ValidationContext<T> context, string field, Optional<string?> value, int max)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value.HasValue && value.Value is { } text && text.Length > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max} characters."));
        }
    }

    /// <summary>Checks that a text is one of the listed values; an absent or null value passes unless it is required.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="allowed">The listed values.</param>
    /// <param name="required">Whether the field is required when it is sent or when the row is created.</param>
    /// <param name="creating">Whether a row is created.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, Optional<string?> value, IReadOnlyCollection<string> allowed, bool required, bool creating)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!value.HasValue || value.Value is null)
        {
            if (required && (creating || value.HasValue))
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }

            return;
        }

        if (!allowed.Contains(value.Value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Checks that a text has a format; an absent or null value passes.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="expected">The format.</param>
    public static void Pattern<T>(ValidationContext<T> context, string field, Optional<string?> value, Regex expected)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(expected);
        if (value.HasValue && value.Value is not null && !expected.IsMatch(value.Value))
        {
            context.AddFailure(field, $"The {Label(field)} field format is invalid.");
        }
    }

    /// <summary>Checks a flag that is sent: it cannot be null.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    public static void Flag<T>(ValidationContext<T> context, string field, Optional<bool?> value)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value.HasValue && value.Value is null)
        {
            context.AddFailure(field, $"The {Label(field)} field must be true or false.");
        }
    }

    /// <summary>Checks an integer that is required when the row is created and cannot be null when it is sent.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    /// <param name="creating">Whether a row is created.</param>
    public static void RequiredNumber<T>(ValidationContext<T> context, string field, Optional<int?> value, int min, int max, bool creating)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (!value.HasValue && creating)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
        else if (value.HasValue && value.Value is null)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
        else
        {
            Number(context, field, value, min, max);
        }
    }

    /// <summary>Checks an integer that may be null.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void Number<T>(ValidationContext<T> context, string field, Optional<int?> value, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (!value.HasValue || value.Value is not { } number)
        {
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

    /// <summary>Checks a whole number that may be null.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="max">The highest value; the lowest is 0.</param>
    public static void Whole<T>(ValidationContext<T> context, string field, Optional<decimal?> value, long max)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (!value.HasValue || value.Value is not { } number)
        {
            return;
        }

        if (number != decimal.Truncate(number))
        {
            context.AddFailure(field, $"The {Label(field)} field must be an integer.");
        }
        else if (number < 0)
        {
            context.AddFailure(field, $"The {Label(field)} field must be at least 0.");
        }
        else if (number > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max}."));
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');
}
