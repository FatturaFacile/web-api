// <copyright file="RecipientChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Field rules of the validators of the module; the failures use the request field names.</summary>
public static class RecipientChecks
{
    /// <summary>The highest accepted amount.</summary>
    public const decimal MaxAmount = 99_999_999m;

    /// <summary>Checks an optional amount between zero (or above zero) and <see cref="MaxAmount"/>.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    /// <param name="positive">Whether zero is refused.</param>
    public static void Amount<T>(ValidationContext<T> context, string field, decimal? value, bool positive = false)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        var minimum = positive ? 0.01m : 0m;
        if (value is { } amount && (amount < minimum || amount > MaxAmount))
        {
            context.AddFailure(field, positive ? $"The {Label(field)} field must be between 0.01 and 99999999." : $"The {Label(field)} field must be between 0 and 99999999.");
        }
    }

    /// <summary>Refuses a required value that is missing.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="missing">Whether the value is missing.</param>
    public static void Required<T>(ValidationContext<T> context, string field, bool missing)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (missing)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
    }

    /// <summary>Checks an optional year between 2000 and 2100.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The value.</param>
    public static void Year<T>(ValidationContext<T> context, string field, int? value)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is < 2000 or > 2100)
        {
            context.AddFailure(field, $"The {Label(field)} field must be between 2000 and 2100.");
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');
}
