// <copyright file="InventoryOptionalRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// Validation rules of the optional fields of a partial update.
/// </summary>
public static class InventoryOptionalRules
{
    /// <summary>
    /// A field that is sent cannot be null (the legacy "sometimes" rule without "nullable").
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="value">The optional field.</param>
    /// <param name="name">The field name.</param>
    /// <param name="expected">What the field must be, as the message writes it ("a number", "an integer").</param>
    public static void NotNullWhenSent<T, TValue>(this AbstractValidator<T> validator, Expression<Func<T, Optional<TValue>>> value, string name, string expected)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(expected);
        _ = validator.RuleFor(value)
            .Must(o => !o.HasValue || o.Value is not null)
            .WithMessage($"The {InventoryRules.Label(name)} field must be {expected}.")
            .OverridePropertyName(name);
    }
}
