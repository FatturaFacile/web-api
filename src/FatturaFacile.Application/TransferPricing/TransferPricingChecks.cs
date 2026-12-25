// <copyright file="TransferPricingChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The validation rules shared by the commands of the module.</summary>
public static class TransferPricingChecks
{
    /// <summary>Requires a text on creation, refuses to empty it and bounds its length.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="limit">The maximum length.</param>
    /// <param name="creating">Whether the record is being created.</param>
    public static void Required<T>(ValidationContext<T> context, string field, Optional<string?> value, int limit, bool creating)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if ((creating || value.HasValue) && string.IsNullOrWhiteSpace(value.Value))
        {
            Missing(context, field);
        }

        MaxLength(context, field, value.Value, limit);
    }

    /// <summary>Adds the "required" failure.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    public static void Missing<T>(ValidationContext<T> context, string field)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        context.AddFailure(field, $"The {Label(field)} field is required.");
    }

    /// <summary>Bounds the length of a text.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="limit">The maximum length.</param>
    public static void MaxLength<T>(ValidationContext<T> context, string field, string? value, int limit)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value?.Length > limit)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must not be greater than {limit} characters."));
        }
    }

    /// <summary>Accepts only a listed code.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="accepted">The accepted codes.</param>
    public static void OneOf<T>(ValidationContext<T> context, string field, string? value, IReadOnlyList<string> accepted)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not null && !accepted.Contains(value, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The selected {Label(field)} is invalid.");
        }
    }

    /// <summary>Bounds a number.</summary>
    /// <typeparam name="T">The command.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="min">The minimum.</param>
    /// <param name="max">The maximum.</param>
    public static void Range<T>(ValidationContext<T> context, string field, decimal? value, decimal min, decimal max)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value < min || value > max)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {Label(field)} field must be between {min} and {max}."));
        }
    }

    private static string Label(string field) => field.Replace('_', ' ');
}
