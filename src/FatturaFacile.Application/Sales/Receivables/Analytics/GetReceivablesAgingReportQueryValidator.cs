// <copyright file="GetReceivablesAgingReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Validates <see cref="GetReceivablesAgingReportQuery"/> (Laravel "ReceivablesAgingRequest"): the date is valid and the
/// customer belongs to the tenant.
/// </summary>
public sealed class GetReceivablesAgingReportQueryValidator : AbstractValidator<GetReceivablesAgingReportQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetReceivablesAgingReportQueryValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts of the tenant.</param>
    public GetReceivablesAgingReportQueryValidator(IRepository<Contact> contacts)
    {
        _ = RuleFor(q => q.AsOf).ValidDate("as_of");
        _ = RuleFor(q => q.CustomerId).ExistingCustomer(contacts);
    }
}
