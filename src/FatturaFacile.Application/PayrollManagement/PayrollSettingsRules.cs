// <copyright file="PayrollSettingsRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The rules and the assignments the partial updates of the payroll settings share: an absent field stays as it is.</summary>
public static class PayrollSettingsRules
{
    /// <summary>Checks a number that may be absent.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="value">The value of the field.</param>
    /// <param name="field">The name of the field.</param>
    /// <param name="minimum">The lowest value.</param>
    /// <param name="maximum">The highest value, none for no limit.</param>
    /// <param name="exclusive">Whether the minimum itself is not allowed.</param>
    /// <param name="context">The validation context.</param>
    public static void CheckNumber<T>(Optional<decimal?> value, string field, decimal minimum, decimal? maximum, bool exclusive, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(context);
        if (!value.HasValue)
        {
            return;
        }

        var label = field.Replace('_', ' ');
        if (value.Value is not { } number)
        {
            context.AddFailure(field, $"The {label} field must be a number.");
        }
        else if (exclusive && number <= minimum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {label} field must be greater than {minimum:0}."));
        }
        else if (!exclusive && number < minimum)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {label} field must be at least {minimum:0}."));
        }
        else if (maximum is { } limit && number > limit)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {label} field must not be greater than {limit:0}."));
        }
    }

    /// <summary>Checks a text that may be absent or null.</summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="value">The value of the field.</param>
    /// <param name="field">The name of the field.</param>
    /// <param name="maximumLength">The most characters.</param>
    /// <param name="context">The validation context.</param>
    public static void CheckText<T>(Optional<string?> value, string field, int maximumLength, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(context);
        if (value.HasValue && value.Value is { } text && text.Length > maximumLength)
        {
            context.AddFailure(field, string.Create(CultureInfo.InvariantCulture, $"The {field.Replace('_', ' ')} field must not be greater than {maximumLength} characters."));
        }
    }

    /// <summary>Sets a number when the request has one.</summary>
    /// <param name="value">The value of the field.</param>
    /// <param name="assign">Stores the number.</param>
    public static void ApplyNumber(Optional<decimal?> value, Action<decimal> assign)
    {
        ArgumentNullException.ThrowIfNull(assign);
        if (value.HasValue && value.Value is { } number)
        {
            assign(number);
        }
    }

    /// <summary>Sets a text when the request has one, including an explicit null.</summary>
    /// <param name="value">The value of the field.</param>
    /// <param name="assign">Stores the text.</param>
    public static void ApplyText(Optional<string?> value, Action<string?> assign)
    {
        ArgumentNullException.ThrowIfNull(assign);
        if (value.HasValue)
        {
            assign(value.Value);
        }
    }
}
