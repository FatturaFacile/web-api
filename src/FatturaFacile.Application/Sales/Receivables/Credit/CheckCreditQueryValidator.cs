// <copyright file="CheckCreditQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Validates <see cref="CheckCreditQuery"/> with the rules of Laravel "ReceivablesQueryRequest": the customer is required and
/// must exist in the tenant, the scope is "order" or "delivery_note" and the amount is a number from 0 to 9999999999999.
/// </summary>
public sealed class CheckCreditQueryValidator : AbstractValidator<CheckCreditQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CheckCreditQueryValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    public CheckCreditQueryValidator(IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        _ = RuleFor(q => q.CustomerId).NotNull().WithMessage("The customer id field is required.").OverridePropertyName("customer_id");
        _ = When(q => q.CustomerId is not null, () =>
            RuleFor(q => q.CustomerId)
                .MustAsync(async (id, cancellationToken) => id != Guid.Empty && await contacts.AnyAsync(contact => contact.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected customer id is invalid.")
                .OverridePropertyName("customer_id"));
        _ = RuleFor(q => q.Scope)
            .Must(scope => CreditWireValues.CheckScopes.Contains(scope, StringComparer.Ordinal))
            .WithMessage("The selected scope is invalid.")
            .When(q => !string.IsNullOrWhiteSpace(q.Scope))
            .OverridePropertyName("scope");
        _ = When(q => !string.IsNullOrWhiteSpace(q.Amount), () =>
        {
            _ = RuleFor(q => q.Amount)
                .Must(amount => TryParseAmount(amount, out _))
                .WithMessage("The amount field must be a number.")
                .OverridePropertyName("amount");
            _ = RuleFor(q => q.Amount)
                .Must(amount => TryParseAmount(amount, out var value) && value >= 0m)
                .WithMessage("The amount field must be at least 0.")
                .When(q => TryParseAmount(q.Amount, out _))
                .OverridePropertyName("amount");
            _ = RuleFor(q => q.Amount)
                .Must(amount => TryParseAmount(amount, out var value) && value <= CreditWireValues.MaxAmount)
                .WithMessage("The amount field must not be greater than 9999999999999.")
                .When(q => TryParseAmount(q.Amount, out _))
                .OverridePropertyName("amount");
        });
    }

    /// <summary>
    /// Parses the text of an amount with the invariant culture.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="amount">The amount when the text is a number.</param>
    /// <returns><see langword="true"/> when the text is a number.</returns>
    public static bool TryParseAmount(string? text, out decimal amount) =>
        decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
}
