// <copyright file="DropshipValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.ComponentModel.DataAnnotations;
using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// The field rules of the dropshipment requests that the shared fulfilment rules do not cover.
/// </summary>
public static class DropshipValidation
{
    /// <summary>
    /// Adds a failure when a number is not greater than zero.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The number, or <see langword="null"/> (no failure).</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void GreaterThanZero<T>(decimal? value, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is <= 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be greater than 0.");
        }
    }

    /// <summary>
    /// Adds a failure when a number is below a minimum.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The number, or <see langword="null"/> (no failure).</param>
    /// <param name="minimum">The minimum.</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void AtLeast<T>(decimal? value, decimal minimum, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value < minimum)
        {
            context.AddFailure(field, $"The {Label(field)} field must be at least {minimum.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    /// <summary>
    /// Adds a failure when a text does not have the exact length.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The text, or <see langword="null"/> (no failure).</param>
    /// <param name="length">The length.</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void ExactLength<T>(string? value, int length, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not null && value.Trim().Length != length)
        {
            context.AddFailure(field, $"The {Label(field)} field must be {length.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>
    /// Adds a failure when a text is not an e-mail address.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The text, or <see langword="null"/> (no failure).</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void Email<T>(string? value, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (!string.IsNullOrWhiteSpace(value) && !new EmailAddressAttribute().IsValid(value))
        {
            context.AddFailure(field, $"The {Label(field)} field must be a valid email address.");
        }
    }

    /// <summary>
    /// Adds a failure when a percentage is outside the range from 0 to 100.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The percentage.</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void Percent<T>(decimal value, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value < 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be at least 0.");
        }
        else if (value > 100m)
        {
            context.AddFailure(field, $"The {Label(field)} field must not be greater than 100.");
        }
    }

    private static string Label(string field) => field.Replace('_', ' ').Replace('.', ' ');
}
