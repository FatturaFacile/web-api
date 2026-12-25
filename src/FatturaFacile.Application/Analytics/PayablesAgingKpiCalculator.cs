// <copyright file="PayablesAgingKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>Aging of the supplier invoices posted to the ledger and not yet fully paid.</summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="context">The shared context.</param>
public sealed class PayablesAgingKpiCalculator(IRepository<PassiveInvoice> invoices, KpiContext context) : AgingKpiCalculator(context)
{
    /// <inheritdoc/>
    public override string Key => AnalyticsVocabulary.PayablesAging;

    /// <inheritdoc/>
    public override string Label => "Payables aging";

    /// <inheritdoc/>
    public override string RequiredModule => "procurement";

    /// <inheritdoc/>
    protected override async Task<IReadOnlyList<AgingItem>> OpenItemsAsync(CancellationToken cancellationToken)
    {
        var open = await invoices.ListAsync(
            i => i.GlJournalEntryId != null
                && i.DocumentType != PassiveInvoiceStatuses.CreditNoteDocumentType
                && i.PaymentStatus != PassiveInvoiceStatuses.Paid,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. open.Where(i => i.OpenAmount > 0m)
                .Select(i => new AgingItem(i.SupplierId, i.DueDate ?? i.Date, i.Currency, i.ExchangeRate, i.OpenAmount)),
        ];
    }
}
