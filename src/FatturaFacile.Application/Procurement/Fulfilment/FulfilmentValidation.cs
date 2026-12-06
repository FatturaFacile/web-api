// <copyright file="FulfilmentValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The field rules shared by the validators of the fulfilment requests, worded as the Laravel validator words them.
/// </summary>
public static class FulfilmentValidation
{
    /// <summary>
    /// Adds a failure when a required text is empty or longer than allowed.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The text.</param>
    /// <param name="field">The field name (snake case, with the line prefix).</param>
    /// <param name="maxLength">The maximum length.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void RequiredText<T>(string? value, string field, int maxLength, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (string.IsNullOrWhiteSpace(value))
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
            return;
        }

        OptionalText(value, field, maxLength, context);
    }

    /// <summary>
    /// Adds a failure when a text is longer than allowed.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The text, or <see langword="null"/>.</param>
    /// <param name="field">The field name.</param>
    /// <param name="maxLength">The maximum length.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void OptionalText<T>(string? value, string field, int maxLength, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not null && value.Length > maxLength)
        {
            context.AddFailure(field, $"The {Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>
    /// Adds a failure when a text is not a date in a common format (the Laravel "date" rule).
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The text, or <see langword="null"/>.</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void LooseDate<T>(string? value, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (!string.IsNullOrWhiteSpace(value) && ProcurementInputs.LooseDay(value) is null)
        {
            context.AddFailure(field, $"The {Label(field)} field must be a valid date.");
        }
    }

    /// <summary>
    /// Adds a failure when a required quantity is missing, not greater than zero or has more than four decimals.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The quantity, or <see langword="null"/>.</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void PositiveQuantity<T>(decimal? value, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not { } quantity)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
        else if (quantity <= 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be greater than 0.");
        }
        else if (!ProcurementInputs.HasAtMostDecimals(quantity, 4))
        {
            context.AddFailure(field, $"The {Label(field)} field must have 0-4 decimal places.");
        }
    }

    /// <summary>
    /// Adds a failure when an optional number is negative or has more decimals than allowed.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The number, or <see langword="null"/>.</param>
    /// <param name="field">The field name.</param>
    /// <param name="decimals">The most decimals allowed (zero for a numeric field without a decimal rule).</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void NonNegative<T>(decimal? value, string field, int decimals, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not { } number)
        {
            return;
        }

        if (number < 0m)
        {
            context.AddFailure(field, $"The {Label(field)} field must be at least 0.");
        }
        else if (decimals > 0 && !ProcurementInputs.HasAtMostDecimals(number, decimals))
        {
            context.AddFailure(field, $"The {Label(field)} field must have 0-{decimals.ToString(CultureInfo.InvariantCulture)} decimal places.");
        }
    }

    /// <summary>
    /// Adds a failure when a required identifier is missing.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="value">The identifier, or <see langword="null"/>.</param>
    /// <param name="field">The field name.</param>
    /// <param name="context">The validation context that receives the failure.</param>
    public static void RequiredId<T>(Guid? value, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is null)
        {
            context.AddFailure(field, $"The {Label(field)} field is required.");
        }
    }

    /// <summary>
    /// Builds the name of a field of a line of a request.
    /// </summary>
    /// <param name="index">The zero-based position of the line.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The name, for example "lines.0.quantity_received".</returns>
    public static string LineField(int index, string name) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private static string Label(string field) => field.Replace('_', ' ');
}
