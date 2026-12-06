// <copyright file="InvoiceBillingPlanItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Issues the invoice of one pending item of a billing plan (Laravel "BillingPlanController@invoiceItem").
/// </summary>
/// <param name="PlanId">The billing plan identifier.</param>
/// <param name="ItemId">The item identifier.</param>
public sealed record InvoiceBillingPlanItemCommand(Guid PlanId, Guid ItemId) : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets what the caller states for the header of the invoice.
    /// </summary>
    public BillingOverrides Overrides { get; init; } = BillingOverrides.None;
}
