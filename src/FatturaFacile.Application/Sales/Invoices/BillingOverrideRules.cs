// <copyright file="BillingOverrideRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The validation rules of <see cref="BillingOverrides"/> (Laravel "BillingOverrideRules"), added to the validator of every
/// command that carries them.
/// </summary>
public static class BillingOverrideRules
{
    /// <summary>
    /// The maximum length of a payment method or payment conditions code.
    /// </summary>
    public const int CodeMaxLength = 4;

    /// <summary>
    /// Adds the rules of the overrides to a validator.
    /// </summary>
    /// <typeparam name="T">The type of the validated command.</typeparam>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="overrides">Gets the overrides of the command.</param>
    public static void AddOverrideRules<T>(this AbstractValidator<T> validator, Func<T, BillingOverrides> overrides)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(overrides);
        _ = validator.RuleFor(c => overrides(c).DueDate.Value)
            .Must((command, dueDate) => overrides(command).Date.Value is not { } date || dueDate >= date)
            .WithMessage("The due date field must be a date after or equal to date.")
            .When(c => overrides(c).DueDate.Value is not null)
            .OverridePropertyName("due_date");
        Text(validator, c => overrides(c).Notes, "notes", Invoice.NotesMaxLength);
        Text(validator, c => overrides(c).PaymentMethod, "payment_method", CodeMaxLength);
        Text(validator, c => overrides(c).PaymentTerms, "payment_terms", CodeMaxLength);
        Text(validator, c => overrides(c).BankName, "bank_name", Invoice.ShortTextMaxLength);
        Text(validator, c => overrides(c).BankIban, "bank_iban", Invoice.BankIbanMaxLength);
    }

    private static void Text<T>(AbstractValidator<T> validator, Func<T, Optional<string?>> get, string field, int max)
    {
        _ = validator.RuleFor(c => get(c).Value)
            .MaximumLength(max)
            .WithMessage($"The {field.Replace('_', ' ')} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.")
            .When(c => get(c).HasValue)
            .OverridePropertyName(field);
    }
}
