// <copyright file="PagoPaRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.PagoPaEbillHub;
using FluentValidation;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The rules the validators of the PagoPA requests share; each reports a failure under the name of the field.</summary>
public static class PagoPaRules
{
    private const int SplitsMax = 4;
    private const int SplitLabelMax = 80;
    private const decimal PercentageLimit = 100m;

    /// <summary>Gets the name of a field as a sentence shows it.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The name.</returns>
    public static string Label(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return field.Replace('_', ' ');
    }

    /// <summary>Checks a text.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="max">The longest length.</param>
    /// <param name="required">Whether the text is required.</param>
    /// <param name="creating">Whether the request creates the row, so that an absent text is missing.</param>
    public static void Text<T>(ValidationContext<T> context, string field, Optional<string?> value, int max, bool required, bool creating)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!value.HasValue || value.Value is null)
        {
            if (required && (creating || value.HasValue))
            {
                context.AddFailure(field, $"The {Label(field)} field is required.");
            }

            return;
        }

        _ = TooLong(context, field, value.Value, max);
    }

    /// <summary>Checks a value against a list.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="allowed">The allowed values.</param>
    /// <param name="required">Whether the value is required when the request creates the row.</param>
    /// <param name="creating">Whether the request creates the row.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, Optional<string?> value, IReadOnlyList<string> allowed, bool required, bool creating)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!value.HasValue && required && creating)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
        else if (value.HasValue && (value.Value is null || !allowed.Contains(value.Value, StringComparer.Ordinal)))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Checks a text against a format; a missing or null text passes.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="expected">The format.</param>
    public static void Pattern<T>(ValidationContext<T> context, string field, Optional<string?> value, Regex expected)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(expected);
        if (value.HasValue && value.Value is not null && !expected.IsMatch(value.Value))
        {
            context.AddFailure(field, $"The {Label(field)} field format is invalid.");
        }
    }

    /// <summary>Checks an https address of at most 255 characters; a missing or null address passes.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="max">The longest length.</param>
    public static void Url<T>(ValidationContext<T> context, string field, Optional<string?> value, int max)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!value.HasValue || value.Value is null)
        {
            return;
        }

        if (!TooLong(context, field, value.Value, max)
            && (!Uri.TryCreate(value.Value, UriKind.Absolute, out var uri) || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)))
        {
            context.AddFailure(field, $"The {Label(field)} field must be a valid URL.");
        }
    }

    /// <summary>Checks a flag: an explicit null is not a boolean.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    public static void Flag<T>(ValidationContext<T> context, string field, Optional<bool?> value)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (value.HasValue && value.Value is null)
        {
            context.AddFailure(field, $"The {Label(field)} field must be true or false.");
        }
    }

    /// <summary>Checks a whole number of cents.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value; <see langword="null"/> is not checked.</param>
    /// <param name="max">The largest value.</param>
    /// <returns><see langword="true"/> when the value is a valid amount.</returns>
    public static bool Cents<T>(ValidationContext<T> context, string field, decimal? value, long max)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (value is not { } amount)
        {
            return false;
        }

        if (amount != decimal.Truncate(amount))
        {
            context.AddFailure(field, $"The {Label(field)} field must be an integer.");
        }
        else if (amount < 1)
        {
            context.AddFailure(field, $"The {Label(field)} field must be at least 1.");
        }
        else if (amount > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max}."));
        }
        else
        {
            return true;
        }

        return false;
    }

    /// <summary>Checks the split rules of a configuration or of a debt position.</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="field">The field.</param>
    /// <param name="rules">The rules; <see langword="null"/> is not checked.</param>
    public static void Splits<T>(ValidationContext<T> context, string field, IReadOnlyList<PagoPaSplitInput>? rules)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (rules is null)
        {
            return;
        }

        if (rules.Count > SplitsMax)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not have more than {SplitsMax} items."));
        }

        for (var index = 0; index < rules.Count; index++)
        {
            Split(context, string.Create(CultureInfo.InvariantCulture, $"{field}.{index}"), rules[index]);
        }
    }

    private static bool TooLong<T>(ValidationContext<T> context, string field, string value, int max)
    {
        if (value.Length <= max)
        {
            return false;
        }

        context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {max} characters."));
        return true;
    }

    private static void Split<T>(ValidationContext<T> context, string key, PagoPaSplitInput item)
    {
        Text(context, key + ".iban", item.Iban, int.MaxValue, required: true, creating: true);
        Pattern(context, key + ".iban", item.Iban, PagoPaPatterns.Iban);
        Text(context, key + ".label", item.Label, SplitLabelMax, required: false, creating: false);
        OneOf(context, key + ".kind", item.Kind, PagoPaSplitKinds.All, required: true, creating: true);
        if (item.Percentage is { HasValue: true, Value: { } percentage } && (percentage <= 0 || percentage >= PercentageLimit))
        {
            context.AddFailure(key + ".percentage", $"The {Label(key)} percentage field must be between 0 and 100.");
        }

        if (item.AmountCents is { HasValue: true, Value: { } amount })
        {
            if (amount != decimal.Truncate(amount))
            {
                context.AddFailure(key + ".amount_cents", $"The {Label(key)} amount cents field must be an integer.");
            }
            else if (amount <= 0)
            {
                context.AddFailure(key + ".amount_cents", $"The {Label(key)} amount cents field must be greater than 0.");
            }
        }
    }
}
