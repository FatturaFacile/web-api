// <copyright file="CreditFieldValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Base class of the validators of the credit requests: it adds the rules of the amount fields, a number from zero to
/// <see cref="CreditWireValues.MaxAmount"/> with at most two decimals (Laravel "numeric|min:0|max:9999999999999|decimal:0,2").
/// </summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class CreditFieldValidator<T> : OptionalFieldValidator<T>
{
    /// <summary>
    /// Adds the rules of an amount field.
    /// </summary>
    /// <param name="get">The field accessor.</param>
    /// <param name="field">The request field.</param>
    /// <param name="mustBePresent">Whether the field cannot be missing or null for the command.</param>
    protected void Amount(Func<T, Optional<decimal?>> get, string field, Func<T, bool> mustBePresent)
    {
        ArgumentNullException.ThrowIfNull(get);
        ArgumentNullException.ThrowIfNull(mustBePresent);
        var label = Label(field);
        _ = RuleFor(c => get(c).Value)
            .NotNull()
            .WithMessage($"The {label} field is required.")
            .When(mustBePresent)
            .OverridePropertyName(field);
        _ = RuleFor(c => get(c).Value)
            .Must(value => value >= 0m)
            .WithMessage($"The {label} field must be at least 0.")
            .When(c => get(c).Value is not null)
            .OverridePropertyName(field);
        _ = RuleFor(c => get(c).Value)
            .Must(value => value <= CreditWireValues.MaxAmount)
            .WithMessage($"The {label} field must not be greater than 9999999999999.")
            .When(c => get(c).Value is not null)
            .OverridePropertyName(field);
        _ = RuleFor(c => get(c).Value)
            .Must(value => decimal.Round(value!.Value, CreditWireValues.AmountDecimals, MidpointRounding.AwayFromZero) == value)
            .WithMessage($"The {label} field must have 0-2 decimal places.")
            .When(c => get(c).Value is not null)
            .OverridePropertyName(field);
    }
}
