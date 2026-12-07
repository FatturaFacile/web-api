// <copyright file="PassiveInvoiceJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Books the ledger entries of a received supplier document (Laravel "PassiveInvoicePostingService"). A supplier invoice debits the
/// cost account of each line (the account the cost rules chose; the purchase expense account when none is set or the account is not
/// in the chart), the stamp duty (purchase expense) and the input VAT, and credits the trade payables account (the line carries the
/// supplier and the due date, so it opens the open item that the payments settle) for everything but the split payment VAT, which
/// credits the output VAT account because the tax goes to the revenue office instead of the supplier. The tax withheld stays on the
/// payables account until the withholding settlement pays it. A supplier credit note books the mirror image. A manual change of the
/// cost account of a posted document is a reclassification entry (debit the new account, credit the old one). The entries go through
/// <see cref="LedgerSourcePoster"/>, so a document is booked once; a missing role account, fiscal period or lock refuses the
/// document with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="roles">The default posting accounts.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class PassiveInvoiceJournalPoster(
    LedgerSourcePoster poster,
    LedgerPostingAccounts roles,
    IRepository<LedgerAccount> accounts,
    ITenantCalendar calendar) : IPassiveInvoiceJournalPoster
{
    private const string SupplierPartner = "supplier";

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return PostCoreAsync(invoice, lines, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<Guid?> ReclassifyAsync(PassiveInvoice invoice, IReadOnlyList<(PassiveInvoiceLine Line, Guid? OldAccountId)> changes, Guid newAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(changes);
        return ReclassifyCoreAsync(invoice, changes, newAccountId, cancellationToken);
    }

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
            ExchangeRate = invoice.ExchangeRate,
            Description = description,
        };
    }

    private async Task<Guid?> PostCoreAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, CancellationToken cancellationToken)
    {
        var creditNote = invoice.IsCreditNote;
        var label = (creditNote ? "Supplier credit note " : "Supplier invoice ") + invoice.InvoiceNumber;
        var costs = await CostItemsAsync(invoice, lines, label, cancellationToken).ConfigureAwait(false);
        List<JournalPostingLine> postingLines = [];
        foreach (var cost in costs)
        {
            postingLines.Add(Side(cost.AccountId, cost.Amount, normalIsDebit: !creditNote, invoice, cost.Description) with
            {
                CompetenceStartDate = cost.Start,
                CompetenceEndDate = cost.End,
            });
        }

        var total = costs.Sum(c => c.Amount);
        if (invoice.TotalTax != 0m)
        {
            var inputVat = await roles.RequireAsync(PostingAccountRoles.InputVat, cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(inputVat.Id, invoice.TotalTax, !creditNote, invoice, label + ": VAT"));
            total += invoice.TotalTax;
        }

        if (total <= 0m)
        {
            return null;
        }

        var payables = await roles.RequireAsync(PostingAccountRoles.Payables, cancellationToken).ConfigureAwait(false);
        var split = Math.Min(invoice.SplitPaymentTaxAmount, total);
        postingLines.Add(Side(payables.Id, total - split, normalIsDebit: creditNote, invoice, label) with
        {
            PartnerType = SupplierPartner,
            PartnerId = invoice.SupplierId,
            DueDate = invoice.DueDate,
        });
        if (split > 0m)
        {
            var outputVat = await roles.RequireAsync(PostingAccountRoles.OutputVat, cancellationToken).ConfigureAwait(false);
            postingLines.Add(Side(outputVat.Id, split, normalIsDebit: creditNote, invoice, label + ": split payment VAT"));
        }

        var source = creditNote ? JournalTypes.VendorCreditNoteSource : JournalTypes.VendorInvoiceSource;
        var posted = await poster.PostAsync(new SourcePosting(source, invoice.Id, invoice.Date, label, postingLines, invoice.InvoiceNumber), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<List<CostItem>> CostItemsAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, string label, CancellationToken cancellationToken)
    {
        var requested = lines.Select(l => l.CostAccountId ?? invoice.CostAccountId).Append(invoice.CostAccountId).OfType<Guid>().Distinct().ToList();
        var known = (await accounts.ListAsync(a => requested.Contains(a.Id), cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToHashSet();
        var expense = await roles.RequireAsync(PostingAccountRoles.PurchaseExpense, cancellationToken).ConfigureAwait(false);
        Guid Resolve(Guid? id) => id is { } value && known.Contains(value) ? value : expense.Id;

        var items = lines
            .Where(l => l.LineTotal != 0m)
            .Select(l => new CostItem(Resolve(l.CostAccountId ?? invoice.CostAccountId), l.LineTotal, $"{label}: {l.Description}", l.CompetenceStartDate, l.CompetenceEndDate))
            .ToList();
        var residual = invoice.TotalNet + invoice.StampDutyAmount - items.Sum(i => i.Amount);
        if (residual != 0m)
        {
            items.Add(new CostItem(Resolve(invoice.CostAccountId), residual, label, Start: null, End: null));
        }

        return items;
    }

    private async Task<Guid?> ReclassifyCoreAsync(PassiveInvoice invoice, IReadOnlyList<(PassiveInvoiceLine Line, Guid? OldAccountId)> changes, Guid newAccountId, CancellationToken cancellationToken)
    {
        if (invoice.GlJournalEntryId is null)
        {
            return null;
        }

        var expense = await roles.RequireAsync(PostingAccountRoles.PurchaseExpense, cancellationToken).ConfigureAwait(false);
        var oldIds = changes.Select(c => c.OldAccountId).OfType<Guid>().Distinct().ToList();
        var known = (await accounts.ListAsync(a => oldIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToHashSet();
        var label = $"Cost reclassification of supplier document {invoice.InvoiceNumber}";
        List<JournalPostingLine> lines = [];
        foreach (var (line, oldAccountId) in changes)
        {
            var old = oldAccountId is { } id && known.Contains(id) ? id : expense.Id;
            if (old == newAccountId || line.LineTotal == 0m)
            {
                continue;
            }

            var normalIsDebit = !invoice.IsCreditNote;
            lines.Add(Side(newAccountId, line.LineTotal, normalIsDebit, invoice, label));
            lines.Add(Side(old, -line.LineTotal, normalIsDebit, invoice, label));
        }

        if (lines.Count == 0)
        {
            return null;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.PassiveInvoiceReclassificationSource, Guid.CreateVersion7(), today, label, lines, invoice.InvoiceNumber), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private sealed record CostItem(Guid AccountId, decimal Amount, string Description, DateOnly? Start, DateOnly? End);
}
