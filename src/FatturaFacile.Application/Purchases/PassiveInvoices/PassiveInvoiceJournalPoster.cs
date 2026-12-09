// <copyright file="PassiveInvoiceJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Books the ledger entries of a received supplier document (Laravel "PostPassiveInvoiceAction" and
/// "ProcurementAccountingListener::handlePurchaseLiabilityReady"). A supplier invoice debits the cost account of its lines (the
/// purchase expense account when none is set), or the GR/IR clearing account with the price variance on purchase expense when
/// its current matching run cleared against received goods; then the input VAT and the stamp duty charged on top of net and VAT.
/// It credits the trade payables account (partner and due date, so it opens the open item that the payments settle) with the
/// total less the withholding tax, the contributions and the split payment VAT, which credit their own liability accounts. A
/// supplier credit note books the mirror image. A manual change of the cost account of a posted document is a reclassification
/// entry. The entries go through <see cref="LedgerSourcePoster"/>, so a document is booked once; a missing or locked fiscal
/// period, a foreign currency without exchange rate or totals that do not add up refuse the document with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="defaults">The configured or standard accounts, created on first use.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="matchingRuns">The invoice matching runs.</param>
public sealed class PassiveInvoiceJournalPoster(
    LedgerSourcePoster poster,
    LedgerDefaultAccounts defaults,
    IRepository<LedgerAccount> accounts,
    AccountingCurrency currency,
    ITenantCalendar calendar,
    IRepository<InvoiceMatchingRun> matchingRuns) : IPassiveInvoiceJournalPoster
{
    private const string SupplierPartner = "supplier";
    private const string EntryPrefix = "VEND-INV";
    private const string ReclassificationPrefix = "COST-RCL";

    /// <summary>
    /// The withholding types that are tax; the other codes are contributions to a fund (Laravel "TipoRitenuta::isTax").
    /// </summary>
    private static readonly string[] TaxWithholdingTypes = ["RT01", "RT02"];

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return PostCoreAsync(invoice, lines, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid?> ReclassifyAsync(PassiveInvoice invoice, IReadOnlyList<(Guid? OldAccountId, decimal Amount)> moves, Guid newAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(moves);
        return ReclassifyCoreAsync(invoice, moves, newAccountId, cancellationToken);
    }

    private static decimal Money(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    private static JournalPostingLine Side(Guid account, decimal amount, bool normalIsDebit, PassiveInvoice invoice, string description)
    {
        var debit = (amount >= 0m) == normalIsDebit;
        var absolute = Math.Abs(amount);
        return new JournalPostingLine
        {
            AccountId = account,
            DebitAmount = debit ? absolute : 0m,
            CreditAmount = debit ? 0m : absolute,
            Currency = invoice.Currency,
            ExchangeRate = invoice.ExchangeRate ?? 1m,
            Description = description,
        };
    }

    private static (decimal Tax, decimal Contributions) Withheld(PassiveInvoice document)
    {
        if (string.IsNullOrWhiteSpace(document.Withholdings))
        {
            return (0m, 0m);
        }

        var tax = 0m;
        var contributions = 0m;
        using var blocks = JsonDocument.Parse(document.Withholdings);
        using var items = blocks.RootElement.EnumerateArray();
        foreach (var block in items)
        {
            var value = block.GetProperty("amount");
            var amount = value.ValueKind == JsonValueKind.Number ? value.GetDecimal() : decimal.Parse(value.GetString()!, CultureInfo.InvariantCulture);
            var type = block.GetProperty("type").GetString();
            if (TaxWithholdingTypes.Contains(type, StringComparer.Ordinal))
            {
                tax += amount;
            }
            else
            {
                contributions += amount;
            }
        }

        return (Money(tax), Money(contributions));
    }

    private async Task<Guid?> PostCoreAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, CancellationToken cancellationToken)
    {
        var gross = Money(Math.Abs(invoice.TotalAmount));
        var tax = Money(Math.Abs(invoice.TotalTax));
        var net = Money(Math.Abs(invoice.TotalNet));
        if (gross == 0m && tax == 0m && net == 0m)
        {
            return null;
        }

        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(invoice.Currency, accounting, StringComparison.OrdinalIgnoreCase) && invoice.ExchangeRate is null)
        {
            throw JournalErrors.Posting($"Supplier document {invoice.InvoiceNumber} is in {invoice.Currency}: state the exchange rate to {accounting} to register it.");
        }

        var debitSide = !invoice.IsCreditNote;
        var number = invoice.InvoiceNumber;
        var postingLines = await CostLinesAsync(invoice, lines, net, cancellationToken).ConfigureAwait(false);
        if (tax > 0m)
        {
            var inputVat = await defaults.InputVatAsync(cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(inputVat, tax, debitSide, invoice, $"Input VAT for Invoice {number}") with
            {
                VatBaseAmount = net,
                VatTaxAmount = tax,
                VatRatePercent = net > 0m ? Money(tax * 100m / net) : null,
            });
        }

        // The stamp duty is posted only when the total carries it on top of net and VAT.
        var stamp = Money(Math.Abs(invoice.StampDutyAmount));
        if (stamp > 0m && stamp == gross - net - tax)
        {
            var stampExpense = await defaults.StampDutyExpenseAsync(cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(stampExpense, stamp, debitSide, invoice, $"Stamp duty charged on Invoice {number}"));
        }

        await AddCreditLinesAsync(postingLines, invoice, gross, tax, cancellationToken).ConfigureAwait(false);

        var source = invoice.IsCreditNote ? JournalTypes.VendorCreditNoteSource : JournalTypes.VendorInvoiceSource;
        var posted = await poster.PostAsync(
            new SourcePosting(source, invoice.Id, invoice.Date, $"Vendor Liability for Invoice {number}", postingLines, number, SourcePosting.NewEntryNumber(EntryPrefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    /// <summary>
    /// Adds what is owed: the supplier gets the total less what is kept for the tax authority and the funds.
    /// </summary>
    /// <param name="postingLines">The lines of the entry.</param>
    /// <param name="invoice">The document.</param>
    /// <param name="gross">The total of the document.</param>
    /// <param name="tax">Its VAT.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are added.</returns>
    private async Task AddCreditLinesAsync(List<JournalPostingLine> postingLines, PassiveInvoice invoice, decimal gross, decimal tax, CancellationToken cancellationToken)
    {
        var creditSide = invoice.IsCreditNote;
        var number = invoice.InvoiceNumber;
        var (withholding, contributions) = Withheld(invoice);
        var split = Math.Min(Money(Math.Abs(invoice.SplitPaymentTaxAmount)), tax);
        var payable = gross - withholding - contributions - split;
        if (payable != 0m)
        {
            var payables = await defaults.PayablesAsync(cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(payables, payable, creditSide, invoice, $"Supplier Payable: Invoice {number}") with
            {
                PartnerType = SupplierPartner,
                PartnerId = invoice.SupplierId,
                DueDate = invoice.DueDate,
            });
        }

        var withheld = $"Withheld on Invoice {number}";
        if (withholding > 0m)
        {
            var account = await defaults.WithholdingPayableAsync(cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(account, withholding, creditSide, invoice, withheld));
        }

        if (contributions > 0m)
        {
            var account = await defaults.ContributionsPayableAsync(cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(account, contributions, creditSide, invoice, withheld));
        }

        if (split > 0m)
        {
            // Split payment: the VAT is owed to the tax authority, not to the supplier.
            var outputVat = await defaults.OutputVatAsync(cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(outputVat, split, creditSide, invoice, withheld));
        }
    }

    /// <summary>
    /// The accrual a matched invoice clears (Laravel "GrIrAccountingService::clearingFor").
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount, or <see langword="null"/> when the document is a plain cost.</returns>
    private async Task<decimal?> ClearingAmountAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        if (invoice.IsCreditNote)
        {
            return null;
        }

        var id = invoice.Id;
        var run = (await matchingRuns.ListAsync(r => r.PassiveInvoiceId == id && r.IsCurrent, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return run is { PurchaseOrderId: not null, IsBlocking: false, GrIrAmount: > 0m } ? run.GrIrAmount : null;
    }

    private async Task<List<JournalPostingLine>> CostLinesAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, decimal net, CancellationToken cancellationToken)
    {
        var debitSide = !invoice.IsCreditNote;
        var number = invoice.InvoiceNumber;
        List<JournalPostingLine> result = [];
        if (await ClearingAmountAsync(invoice, cancellationToken).ConfigureAwait(false) is { } accrued)
        {
            var cleared = Money(Math.Min(net, accrued));
            var clearing = await defaults.GrIrClearingAsync(cancellationToken).ConfigureAwait(false);
            result.Add(Side(clearing, cleared, debitSide, invoice, $"Clear GR/IR: Invoice {number}"));
            if (net != cleared)
            {
                var variance = await defaults.PurchaseExpenseAsync(cancellationToken).ConfigureAwait(false);
                result.Add(Side(variance, net - cleared, debitSide, invoice, $"Purchase price variance: Invoice {number}"));
            }

            return result;
        }

        var requested = lines.Select(l => l.CostAccountId).Append(invoice.CostAccountId).OfType<Guid>().Distinct().ToList();
        var known = (await accounts.ListAsync(a => requested.Contains(a.Id), cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToHashSet();
        var expense = await defaults.PurchaseExpenseAsync(cancellationToken).ConfigureAwait(false);

        // Some files state the amounts of a credit note as negative numbers: the entry is built on their magnitude.
        var sign = invoice.TotalNet < 0m ? -1m : 1m;
        var allocated = lines.Where(l => l.CostAccountId is { } own && known.Contains(own)).Sum(l => Money(l.LineTotal * sign));

        // Lines that bill more on their own accounts than the net of the document cannot be allocated: all goes to purchases.
        var allocate = allocated <= net;
        Guid Resolve(Guid? id) => allocate && id is { } value && known.Contains(value) ? value : expense;

        var total = 0m;
        foreach (var line in lines)
        {
            var amount = Money(line.LineTotal * sign);
            if (amount == 0m)
            {
                continue;
            }

            total += amount;
            result.Add(Side(Resolve(line.CostAccountId ?? invoice.CostAccountId), amount, debitSide, invoice, $"Invoice {number}: {line.Description}") with
            {
                CompetenceStartDate = line.CompetenceStartDate,
                CompetenceEndDate = line.CompetenceEndDate,
            });
        }

        if (net != total)
        {
            result.Add(Side(Resolve(invoice.CostAccountId), net - total, debitSide, invoice, $"Invoice {number}"));
        }

        return result;
    }

    private async Task<Guid?> ReclassifyCoreAsync(PassiveInvoice invoice, IReadOnlyList<(Guid? OldAccountId, decimal Amount)> moves, Guid newAccountId, CancellationToken cancellationToken)
    {
        if (invoice.GlJournalEntryId is null || moves.Count == 0)
        {
            return null;
        }

        var requested = moves.Select(m => m.OldAccountId).OfType<Guid>().Distinct().ToList();
        var known = (await accounts.ListAsync(a => requested.Contains(a.Id), cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToHashSet();
        var expense = await defaults.PurchaseExpenseAsync(cancellationToken).ConfigureAwait(false);
        var sign = invoice.TotalNet < 0m ? -1m : 1m;
        var debitSide = !invoice.IsCreditNote;
        var label = $"Cost reclassification: invoice {invoice.InvoiceNumber}";
        var leaving = moves
            .GroupBy(m => m.OldAccountId is { } id && known.Contains(id) ? id : expense)
            .Select(g => (From: g.Key, Amount: Money(g.Sum(m => m.Amount) * sign)))
            .Where(m => m.From != newAccountId && m.Amount != 0m);
        List<JournalPostingLine> lines = [];
        foreach (var (from, amount) in leaving)
        {
            lines.Add(Side(newAccountId, amount, debitSide, invoice, label));
            lines.Add(Side(from, -amount, debitSide, invoice, label));
        }

        if (lines.Count == 0)
        {
            return null;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.PassiveInvoiceReclassificationSource, Guid.CreateVersion7(), today, label, lines, invoice.InvoiceNumber, SourcePosting.NewEntryNumber(ReclassificationPrefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
