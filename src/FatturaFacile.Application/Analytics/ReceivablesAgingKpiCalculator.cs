// <copyright file="ReceivablesAgingKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Analytics;

/// <summary>Aging of the posted sales invoices not yet fully paid.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="context">The shared context.</param>
public sealed class ReceivablesAgingKpiCalculator(IRepository<Invoice> invoices, KpiContext context) : AgingKpiCalculator(context)
{
    /// <inheritdoc/>
    public override string Key => AnalyticsVocabulary.ReceivablesAging;

    /// <inheritdoc/>
    public override string Label => "Receivables aging";

    /// <inheritdoc/>
    public override string RequiredModule => "invoicing";

    /// <inheritdoc/>
    protected override async Task<IReadOnlyList<AgingItem>> OpenItemsAsync(CancellationToken cancellationToken)
    {
        var open = await invoices.ListAsync(
            i => i.PostedAt != null
                && i.InvoiceType != InvoiceTypes.Proforma
                && i.InvoiceType != InvoiceTypes.CreditNote
                && i.PaymentStatus != InvoiceStatuses.Paid,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. open.Where(i => i.OutstandingAmount > 0m)
                .Select(i => new AgingItem(i.ContactId, i.DueDate ?? i.Date, i.Currency, i.ExchangeRate, i.OutstandingAmount)),
        ];
    }
}
