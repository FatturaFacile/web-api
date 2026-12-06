// <copyright file="UpdateCustomerCreditLimitCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Validates <see cref="UpdateCustomerCreditLimitCommand"/>: the customer must exist in the tenant and the limit is a
/// non-negative amount with at most two decimals.
/// </summary>
public sealed class UpdateCustomerCreditLimitCommandValidator : CreditFieldValidator<UpdateCustomerCreditLimitCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCustomerCreditLimitCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    public UpdateCustomerCreditLimitCommandValidator(IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        _ = RuleFor(c => c.CustomerId.Value).NotNull().WithMessage("The customer id field is required.").OverridePropertyName("customer_id");
        _ = When(c => c.CustomerId.Value is not null, () =>
            RuleFor(c => c.CustomerId.Value)
                .MustAsync((id, cancellationToken) => contacts.AnyAsync(contact => contact.Id == id, cancellationToken))
                .WithMessage("The selected customer id is invalid.")
                .OverridePropertyName("customer_id"));
        Amount(c => c.CreditLimit, "credit_limit", _ => true);
    }
}
