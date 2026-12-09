// <copyright file="SalesInvoiceJournalLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The lines of the entry of an invoice or debit note (Laravel "InvoiceAccountingListener"): the receivable of what the customer
/// pays (it opens the open item of the receipts), one revenue line per document line (the customer advances for a down payment
/// invoice and for the lines that deduct one), the output VAT per document line, the ENASARCO withheld, the split payment VAT
/// taken off again, the stamp duty and the rounding of at most five cents.
/// </summary>
/// <param name="accounts">The posting accounts.</param>
/// <param name="tenants">The tenants, for the country that marks the VAT treatment.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class SalesInvoiceJournalLines(LedgerDefaultAccounts accounts, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string Italy = "IT";
    private const decimal MaxRounding = 0.05m;

    /// <summary>
    /// Builds the lines of a document.
    /// </summary>
    /// <param name="invoice">The invoice or debit note.</param>
    /// <param name="items">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal lines, empty when the document moves no amount.</returns>
    public Task<IReadOnlyList<JournalPostingLine>> BuildAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(items);
        return BuildCoreAsync(invoice, [.. items.OrderBy(i => i.Position)], cancellationToken);
    }

    private async Task<IReadOnlyList<JournalPostingLine>> BuildCoreAsync(Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        var label = "Invoice " + invoice.InvoiceNumber;
        var treatment = await TreatmentAsync(invoice, cancellationToken).ConfigureAwait(false);
        var lines = new List<JournalPostingLine>();

        var receivables = await accounts.ReceivablesAsync(cancellationToken).ConfigureAwait(false);
        lines.Add(SalesJournalLine.Of(invoice, receivables, invoice.AmountDue, "AR Receivable: " + label) with
        {
            PartnerType = SalesJournalLine.CustomerPartner,
            PartnerId = invoice.ContactId,
            DueDate = invoice.DueDate,
        });

        await AddRevenueAsync(lines, invoice, items, cancellationToken).ConfigureAwait(false);
        var vatAccount = await AddVatAsync(lines, invoice, items, treatment, cancellationToken).ConfigureAwait(false);
        await AddFiscalAsync(lines, invoice, vatAccount, cancellationToken).ConfigureAwait(false);

        // The gross can differ from the lines only by cash rounding; a bigger difference is refused as unbalanced.
        var difference = lines.Sum(l => l.DebitAmount - l.CreditAmount);
        if (difference != 0m && Math.Abs(difference) <= MaxRounding)
        {
            var rounding = await accounts.RoundingAsync(cancellationToken).ConfigureAwait(false);
            lines.Add(SalesJournalLine.Of(invoice, rounding, -difference, "Rounding: " + label));
        }

        return [.. lines.Where(l => l.DebitAmount != 0m || l.CreditAmount != 0m)];
    }

    private async Task AddRevenueAsync(List<JournalPostingLine> lines, Invoice invoice, IReadOnlyList<InvoiceItem> items, CancellationToken cancellationToken)
    {
        var description = "Sales Revenue: Invoice " + invoice.InvoiceNumber;
        if (items.Count == 0)
        {
            if (invoice.TotalNet != 0m)
            {
                var revenue = await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false);
                lines.Add(SalesJournalLine.Of(invoice, revenue, -invoice.TotalNet, description));
            }

            return;
        }

        foreach (var item in items.Where(i => i.LineTotal != 0m))
        {
            // A down payment is no revenue yet, and the final invoice takes it off the advances again.
            var account = invoice.IsDeposit || item.DeductedInvoiceItemId is not null
                ? await accounts.LiabilityAsync("2160", "Clienti c/anticipi (Customer advances)", cancellationToken).ConfigureAwait(false)
                : await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false);
            lines.Add(SalesJournalLine.Of(invoice, account, -item.LineTotal, item.Description) with
            {
                CompetenceStartDate = item.CompetenceStartDate,
                CompetenceEndDate = item.CompetenceEndDate,
            });
        }
    }

    private async Task<Guid?> AddVatAsync(List<JournalPostingLine> lines, Invoice invoice, IReadOnlyList<InvoiceItem> items, string? treatment, CancellationToken cancellationToken)
    {
        if (invoice.TotalTax == 0m && items.All(i => i.TaxRate == 0m))
        {
            return null;
        }

        // Split payment VAT has its own account, so it does not end up on the account the VAT settlement clears.
        var account = string.Equals(treatment, VatTreatments.SplitPayment, StringComparison.Ordinal)
            ? await accounts.LiabilityAsync("2205", "IVA split payment (Split Payment VAT)", cancellationToken).ConfigureAwait(false)
            : await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false);
        var description = "Output VAT: Invoice " + invoice.InvoiceNumber;
        if (items.Count == 0)
        {
            lines.Add(SalesJournalLine.Of(invoice, account, -invoice.TotalTax, description) with
            {
                VatTaxAmount = invoice.TotalTax,
                VatBaseAmount = invoice.TotalNet,
                VatTreatment = treatment,
            });
            return account;
        }

        var taxes = InvoiceVatAllocation.Of(items);
        lines.AddRange(items
            .Where(item => taxes[item.Id] != 0m)
            .Select(item => SalesJournalLine.Of(invoice, account, -taxes[item.Id], description) with
            {
                VatTaxAmount = taxes[item.Id],
                VatBaseAmount = item.LineTotal,
                VatRatePercent = item.TaxRate,
                VatTreatment = treatment,
            }));
        return account;
    }

    private async Task AddFiscalAsync(List<JournalPostingLine> lines, Invoice invoice, Guid? vatAccount, CancellationToken cancellationToken)
    {
        var label = ": Invoice " + invoice.InvoiceNumber;
        if (invoice.EnasarcoEnabled && invoice.EnasarcoAmount > 0m)
        {
            var enasarco = await accounts.ByCodeAsync("6470", "Contributi Enasarco (Enasarco contributions)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            lines.Add(SalesJournalLine.Of(invoice, enasarco, invoice.EnasarcoAmount, "Enasarco withheld" + label));
        }

        if (invoice.SplitPayment && invoice.TotalTax > 0m && vatAccount is { } vat)
        {
            lines.Add(SalesJournalLine.Of(invoice, vat, invoice.TotalTax, "Split payment VAT paid by the customer to the tax authority" + label));
        }

        var stampDuty = invoice.StampDutyApplied ? invoice.StampDutyAmount.GetValueOrDefault() : 0m;
        if (stampDuty <= 0m)
        {
            return;
        }

        var payable = await accounts.LiabilityAsync("2240", "Erario c/imposta di bollo (Stamp duty payable)", cancellationToken).ConfigureAwait(false);
        lines.Add(SalesJournalLine.Of(invoice, payable, -stampDuty, "Stamp duty" + label));
        if (!invoice.StampDutyCharged)
        {
            var expense = await accounts.StampDutyExpenseAsync(cancellationToken).ConfigureAwait(false);
            lines.Add(SalesJournalLine.Of(invoice, expense, stampDuty, "Stamp duty not charged to the customer" + label));
        }
    }

    private async Task<string?> TreatmentAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var italian = string.Equals(tenant?.Country, Italy, StringComparison.OrdinalIgnoreCase);
        return (italian, invoice.SplitPayment, invoice.ReverseCharge) switch
        {
            (true, true, _) => VatTreatments.SplitPayment,
            (true, _, true) => VatTreatments.ReverseCharge,
            _ => null,
        };
    }
}
