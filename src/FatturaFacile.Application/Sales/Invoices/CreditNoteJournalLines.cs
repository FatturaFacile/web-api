// <copyright file="CreditNoteJournalLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The lines of the entry of a credit note (Laravel "CreditNoteAccountingListener"): the net goes to the sales returns (the
/// customer advances when a down payment invoice is credited), the VAT of each rate comes back off the output VAT, and the
/// receivable is credited net of the ENASARCO and, under split payment, of the VAT. No stamp duty is booked.
/// </summary>
/// <param name="accounts">The posting accounts.</param>
/// <param name="invoices">The invoices, for the credited one.</param>
public sealed class CreditNoteJournalLines(LedgerDefaultAccounts accounts, IRepository<Invoice> invoices)
{
    /// <summary>
    /// Builds the lines of a document.
    /// </summary>
    /// <param name="creditNote">The credit note.</param>
    /// <param name="items">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal lines, empty when the credit note is worth nothing.</returns>
    public Task<IReadOnlyList<JournalPostingLine>> BuildAsync(Invoice creditNote, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        ArgumentNullException.ThrowIfNull(items);
        return creditNote.TotalGross <= 0m
            ? Task.FromResult<IReadOnlyList<JournalPostingLine>>([])
            : BuildCoreAsync(creditNote, items, cancellationToken);
    }

    private async Task<IReadOnlyList<JournalPostingLine>> BuildCoreAsync(Invoice creditNote, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        var label = "Credit Note " + creditNote.InvoiceNumber;
        var original = creditNote.RelatedInvoiceId is { } id
            ? await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : null;
        var returns = original is { IsDeposit: true }
            ? await accounts.LiabilityAsync("2160", "Clienti c/anticipi (Customer advances)", cancellationToken).ConfigureAwait(false)
            : await accounts.ByCodeAsync("4090", "Sales Returns & Allowances (Resi su Vendite)", LedgerAccountTypes.Revenue, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
        var vatAccount = creditNote.SplitPayment
            ? await accounts.LiabilityAsync("2205", "IVA split payment (Split Payment VAT)", cancellationToken).ConfigureAwait(false)
            : await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false);
        var receivables = await accounts.ReceivablesAsync(cancellationToken).ConfigureAwait(false);

        var groups = CreditedVatGroups.Of(creditNote, items, original);
        var vat = groups.Sum(g => g.Tax);
        var treatment = creditNote.SplitPayment ? VatTreatments.SplitPayment : null;
        List<JournalPostingLine> lines =
        [
            SalesJournalLine.Of(
                creditNote,
                returns,
                groups.Sum(g => g.Net),
                "Revenue Reversal: " + label),
            ..groups.Where(g => g.Tax > 0m).Select(g =>
                SalesJournalLine.Of(creditNote, vatAccount, g.Tax, "VAT Reversal: " + label) with
                {
                    VatTaxAmount = g.Tax,
                    VatBaseAmount = g.Net,
                    VatRatePercent = g.Rate,
                    VatTreatment = treatment,
                }),

        ];

        var enasarco = creditNote.EnasarcoEnabled ? creditNote.EnasarcoAmount : 0m;
        var receivable = creditNote.TotalGross - (creditNote.SplitPayment ? vat : 0m) - enasarco;
        lines.Add(SalesJournalLine.Of(creditNote, receivables, -receivable, "AR Credit Offset: " + label) with
        {
            PartnerType = SalesJournalLine.CustomerPartner,
            PartnerId = creditNote.ContactId,
        });

        if (creditNote.SplitPayment && vat > 0m)
        {
            lines.Add(SalesJournalLine.Of(creditNote, vatAccount, -vat, "Split payment VAT: " + label));
        }

        if (enasarco > 0m)
        {
            var account = await accounts.ByCodeAsync("6470", "Contributi Enasarco (Enasarco contributions)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            lines.Add(SalesJournalLine.Of(creditNote, account, -enasarco, "Enasarco reversed: " + label));
        }

        return [.. lines.Where(l => l.DebitAmount != 0m || l.CreditAmount != 0m)];
    }
}
