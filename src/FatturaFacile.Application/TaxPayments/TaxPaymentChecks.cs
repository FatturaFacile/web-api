// <copyright file="TaxPaymentChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Field rules shared by the validators of the module; the failures use the request field names.</summary>
public static class TaxPaymentChecks
{
    /// <summary>The highest accepted amount.</summary>
    public const decimal MaxAmount = 999_999_999_999.99m;

    /// <summary>Checks a text of a maximum length; null is accepted unless the field is required.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="max">The maximum length.</param>
    /// <param name="required">Whether a text must be present.</param>
    public static void Text<T>(ValidationContext<T> context, string field, string? value, int max, bool required = false)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (string.IsNullOrEmpty(value))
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

    /// <summary>Checks a value of a list; null is accepted unless the field is required.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="allowed">The accepted values.</param>
    /// <param name="required">Whether a value must be present.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, string? value, IReadOnlyList<string> allowed, bool required = false)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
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

    /// <summary>Checks an amount between zero (or above zero) and <see cref="MaxAmount"/>.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="positive">Whether zero is refused.</param>
    public static void Amount<T>(ValidationContext<T> context, string field, decimal? value, bool positive = false)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not { } amount)
        {
            return;
        }

        if (amount < 0 || (positive && amount == 0))
        {
            context.AddFailure(field, positive ? $"The {Label(field)} field must be greater than 0." : $"The {Label(field)} field must be at least 0.");
        }
        else if (amount > MaxAmount)
        {
            context.AddFailure(field, $"The {Label(field)} field is too large.");
        }
    }

    /// <summary>Applies the rule of a field of a change: an absent field is accepted unless required, a present null is refused.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="required">Whether the field must be sent.</param>
    public static void Present<T, TValue>(ValidationContext<T> context, string field, Optional<TValue> value, bool required)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value.HasValue ? value.Value is null : required)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');
}
