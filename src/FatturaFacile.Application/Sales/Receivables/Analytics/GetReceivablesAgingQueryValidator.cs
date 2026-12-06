// <copyright file="GetReceivablesAgingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Validates <see cref="GetReceivablesAgingQuery"/>: the customer belongs to the tenant and the currency has three characters.
/// </summary>
public sealed class GetReceivablesAgingQueryValidator : AbstractValidator<GetReceivablesAgingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetReceivablesAgingQueryValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts of the tenant.</param>
    public GetReceivablesAgingQueryValidator(IRepository<Contact> contacts)
    {
        _ = RuleFor(q => q.CustomerId).ExistingCustomer(contacts);
        _ = RuleFor(q => q.Currency).ValidCurrency();
    }
}
