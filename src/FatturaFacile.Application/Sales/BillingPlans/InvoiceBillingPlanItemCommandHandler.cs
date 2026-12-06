// <copyright file="InvoiceBillingPlanItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using MediatR;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Handles <see cref="InvoiceBillingPlanItemCommand"/>.
/// </summary>
/// <param name="invoicer">The billing plan item invoicer.</param>
public sealed class InvoiceBillingPlanItemCommandHandler(BillingPlanItemInvoicer invoicer) : IRequestHandler<InvoiceBillingPlanItemCommand, InvoiceDto>
{
    /// <inheritdoc />
    public Task<InvoiceDto> Handle(InvoiceBillingPlanItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return invoicer.InvoiceAsync(request.PlanId, request.ItemId, request.Overrides, cancellationToken);
    }
}
