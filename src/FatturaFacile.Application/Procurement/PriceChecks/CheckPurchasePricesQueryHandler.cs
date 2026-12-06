// <copyright file="CheckPurchasePricesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// Handles <see cref="CheckPurchasePricesQuery"/> (Laravel "PurchasePriceCheckController"). An order or an invoice that does not
/// exist in the tenant is a validation error, as the "exists" rules of Laravel answer 422.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="checker">The price checker.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class CheckPurchasePricesQueryHandler(IRepository<PurchaseOrder> orders, IRepository<PassiveInvoice> invoices, PurchasePriceChecker checker, ITenantCalendar calendar)
    : IRequestHandler<CheckPurchasePricesQuery, PriceCheckDto>
{
    /// <inheritdoc/>
    public Task<PriceCheckDto> Handle(CheckPurchasePricesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<PriceCheckDto> HandleCoreAsync(PriceCheckInput input, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(input.PurchaseOrderId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ProcurementErrors.RuleViolation("purchase_order_id", "The selected purchase order id is invalid.");
        PassiveInvoice? invoice = null;
        if (input.PassiveInvoiceId is { } invoiceId)
        {
            invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false)
                ?? throw ProcurementErrors.RuleViolation("passive_invoice_id", "The selected passive invoice id is invalid.");
        }

        var lines = input.Lines ?? PriceCheckInvoiceLineReader.Read(invoice?.XmlPayload);
        var day = input.Date ?? invoice?.Date ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await checker.CheckAsync(order, lines, input.TolerancePercent ?? 0m, day, cancellationToken).ConfigureAwait(false);
    }
}
