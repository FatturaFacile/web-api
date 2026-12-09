// <copyright file="SelfInvoiceJournalLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The lines of the entry of a self-invoice, which opens no receivable and earns nothing (Laravel
/// "InvoiceAccountingListener::postSelfInvoice"): an integration moves the VAT between input and output VAT, an unrecoverable one
/// charges it to a cost account, and the other types book nothing.
/// </summary>
/// <param name="accounts">The posting accounts.</param>
public sealed class SelfInvoiceJournalLines(LedgerDefaultAccounts accounts)
{
    /// <summary>
    /// Builds the lines of a document.
    /// </summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="items">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal lines, empty when the type books nothing or there is no VAT.</returns>
    public Task<IReadOnlyList<JournalPostingLine>> BuildAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(items);
        return BuildCoreAsync(invoice, [.. items.OrderBy(i => i.Position)], cancellationToken);
    }

    private async Task<IReadOnlyList<JournalPostingLine>> BuildCoreAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        var integration = FiscalDocumentTypes.IsIntegration(invoice.DocumentType);
        var taxes = InvoiceVatAllocation.Of(items);
        var taxed = items.Where(i => taxes[i.Id] != 0m).ToList();
        if (taxed.Count == 0 || (!integration && !FiscalDocumentTypes.IsVatCost(invoice.DocumentType)))
        {
            return [];
        }

        var debit = integration
            ? await accounts.InputVatAsync(cancellationToken).ConfigureAwait(false)
            : await accounts.ByCodeAsync("6975", "IVA su autofatture (VAT on self-invoices)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var credit = await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false);
        var description = "VAT of self-invoice " + invoice.InvoiceNumber;
        var lines = new List<JournalPostingLine>();
        foreach (var item in taxed)
        {
            var tax = taxes[item.Id];
            foreach (var line in new[] { SalesJournalLine.Of(invoice, debit, tax, description), SalesJournalLine.Of(invoice, credit, -tax, description) })
            {
                lines.Add(line with { VatTaxAmount = tax, VatBaseAmount = item.LineTotal, VatRatePercent = item.TaxRate });
            }
        }

        return lines;
    }
}
