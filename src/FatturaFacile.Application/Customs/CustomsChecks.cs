// <copyright file="CustomsChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Customs;

/// <summary>The field rules shared by the customs validators; a field that was not sent is not checked.</summary>
public static partial class CustomsChecks
{
    [GeneratedRegex("^[A-Z]{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPattern { get; }

    /// <summary>Checks a text.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="max">The longest length.</param>
    /// <param name="notNull">Whether a sent field needs a value.</param>
    public static void Text<T>(ValidationContext<T> context, string field, Optional<string?> value, int max, bool notNull = false)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!value.HasValue)
        {
            return;
        }

        if (value.Value is not { } text)
        {
            if (notNull)
            {
                Required(context, field);
            }
        }
        else if (text.Length > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max} characters."));
        }
    }

    /// <summary>Checks a country code of two uppercase letters.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void Country<T>(ValidationContext<T> context, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (value is not null && !CountryPattern.IsMatch(value))
        {
            context.AddFailure(field, $"The {Label(field)} field format is invalid.");
        }
    }

    /// <summary>Checks a value against a list.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="allowed">The allowed values.</param>
    /// <param name="notNull">Whether a sent field needs a value.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, Optional<string?> value, IReadOnlyList<string> allowed, bool notNull = true)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!value.HasValue)
        {
            return;
        }

        if (value.Value is not { } text)
        {
            if (notNull)
            {
                Required(context, field);
            }
        }
        else if (!allowed.Contains(text, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Checks a number against a range.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void Range<T>(ValidationContext<T> context, string field, decimal? value, decimal min, decimal max)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (value < min || value > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must be between {min} and {max}."));
        }
    }

    /// <summary>Adds the "required" failure of a field.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field name.</param>
    public static void Required<T>(ValidationContext<T> context, string field)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.AddFailure(field, $"The {Label(field)} field is required.");
    }

    /// <summary>Gets the words of a field name.</summary>
    /// <param name="field">The field name.</param>
    /// <returns>The label.</returns>
    public static string Label(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return field.Replace('_', ' ');
    }
}
