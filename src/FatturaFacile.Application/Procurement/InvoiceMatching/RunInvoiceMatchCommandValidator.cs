// <copyright file="RunInvoiceMatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="RunInvoiceMatchCommand"/> (Laravel "RunInvoiceMatchRequest"): the invoice and the order have to exist in
/// the tenant.
/// </summary>
public sealed class RunInvoiceMatchCommandValidator : AbstractValidator<RunInvoiceMatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunInvoiceMatchCommandValidator"/> class.
    /// </summary>
    /// <param name="invoices">The supplier invoices.</param>
    /// <param name="orders">The purchase orders.</param>
    public RunInvoiceMatchCommandValidator(IRepository<PassiveInvoice> invoices, IRepository<PurchaseOrder> orders)
    {
        ArgumentNullException.ThrowIfNull(invoices);
        ArgumentNullException.ThrowIfNull(orders);
        _ = RuleFor(c => c.PassiveInvoiceId)
            .NotNull()
            .WithMessage("The passive invoice id field is required.")
            .OverridePropertyName("passive_invoice_id");
        _ = RuleFor(c => c.PassiveInvoiceId)
            .MustAsync(async (id, cancellationToken) => await invoices.AnyAsync(i => i.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected passive invoice id is invalid.")
            .When(c => c.PassiveInvoiceId is not null)
            .OverridePropertyName("passive_invoice_id");
        _ = RuleFor(c => c.PurchaseOrderId)
            .MustAsync(async (id, cancellationToken) => await orders.AnyAsync(o => o.Id == id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected purchase order id is invalid.")
            .When(c => c.PurchaseOrderId is not null)
            .OverridePropertyName("purchase_order_id");
    }
}
