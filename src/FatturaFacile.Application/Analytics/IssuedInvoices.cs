// <copyright file="IssuedInvoices.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Analytics;

/// <summary>The issued sales invoices of the revenue analyses, with their factor to the accounting currency.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="context">The shared context.</param>
public sealed class IssuedInvoices(IRepository<Invoice> invoices, KpiContext context)
{
    private const string DraftNumberPrefix = "DRAFT-";

    /// <summary>A signed amount: negative on a credit note.</summary>
    /// <param name="invoice">The document.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The signed amount.</returns>
    public static decimal SignedAmount(Invoice invoice, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.IsCreditNote ? -Math.Abs(amount) : amount;
    }

    /// <summary>Reads the documents of two years.</summary>
    /// <param name="year">The later year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Each document with its rate: the stored one, or 1 without one.</returns>
    public async Task<IReadOnlyList<(Invoice Invoice, decimal Rate)>> LoadAsync(int year, CancellationToken cancellationToken)
    {
        var accounting = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var from = new DateOnly(year - 1, 1, 1);
        var to = new DateOnly(year, 12, 31);
        var found = await invoices
            .ListAsync(i => i.Date >= from && i.Date <= to && i.InvoiceType != InvoiceTypes.Proforma, cancellationToken)
            .ConfigureAwait(false);
        return
        [
            .. found
                .Where(i => i.Status is not ("cancelled" or "void")
                    && (!string.Equals(i.Status, InvoiceStatuses.Draft, StringComparison.Ordinal) || !i.InvoiceNumber.StartsWith(DraftNumberPrefix, StringComparison.Ordinal)))
                .Select(i => (i, KpiAmounts.Factor(i.Currency, i.ExchangeRate, accounting) ?? 1m)),
        ];
    }
}
