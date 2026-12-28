// <copyright file="GetBranchProfitAndLossQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>
/// Handles <see cref="GetBranchProfitAndLossQuery"/>: revenues from the approved and posted invoices net of the credit notes (in the
/// accounting currency), costs from the ledger lines of the "cogs" and "expense" accounts. Documents without branch get their own
/// row only for the users that see every branch.
/// </summary>
/// <param name="branches">The branches.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="lines">The journal lines.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="executor">The query executor.</param>
/// <param name="scope">The company and branch scope.</param>
public sealed class GetBranchProfitAndLossQueryHandler(
    IRepository<Branch> branches,
    IRepository<Invoice> invoices,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    IQueryExecutor executor,
    ICompanyBranchProvider scope)
    : IRequestHandler<GetBranchProfitAndLossQuery, BranchProfitAndLossDto>
{
    /// <inheritdoc/>
    public Task<BranchProfitAndLossDto> Handle(GetBranchProfitAndLossQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BranchProfitAndLossDto> HandleCoreAsync(GetBranchProfitAndLossQuery query, CancellationToken cancellationToken)
    {
        var from = query.From!.Value;
        var to = query.To!.Value;
        var visible = scope.Branches.BranchIds;
        await EnsureKnownAsync(query.BranchIds, cancellationToken).ConfigureAwait(false);
        if (query.BranchIds is { } wanted && visible is not null && wanted.Any(id => !visible.Contains(id)))
        {
            throw MultiBranchErrors.ActiveBranchForbidden();
        }

        var selected = query.BranchIds ?? visible;
        var source = branches.Query();
        if (selected is not null)
        {
            source = source.Where(b => selected.Contains(b.Id));
        }

        var shown = await executor.ToListAsync(source.OrderByDescending(b => b.IsHeadquarters).ThenBy(b => b.BranchCode), cancellationToken).ConfigureAwait(false);
        var tallies = shown.ToDictionary(b => b.Id, static _ => new BranchPnlTally());
        var unassigned = selected is null ? new BranchPnlTally() : null;

        await RevenuesAsync(from, to, selected, tallies, unassigned, cancellationToken).ConfigureAwait(false);
        await CostsAsync(from, to, selected, tallies, unassigned, cancellationToken).ConfigureAwait(false);

        var rows = shown.Select(b => new BranchPnlRowDto(tallies[b.Id].ToFigures(), b.Id, b.BranchCode, b.Name)).ToList();
        var total = new BranchPnlTally();
        foreach (var tally in tallies.Values)
        {
            total.Add(tally);
        }

        if (unassigned is { IsEmpty: false })
        {
            rows.Add(new BranchPnlRowDto(unassigned.ToFigures(), branchId: null, branchCode: null, name: null));
            total.Add(unassigned);
        }

        return new BranchProfitAndLossDto(new BranchPnlPeriodDto(from, to), rows, total.ToFigures());
    }

    private async Task EnsureKnownAsync(IReadOnlyList<Guid>? wanted, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        for (var index = 0; index < (wanted?.Count ?? 0); index++)
        {
            var id = wanted![index];
            if (!await branches.AnyAsync(b => b.Id == id, cancellationToken).ConfigureAwait(false))
            {
                errors[string.Create(CultureInfo.InvariantCulture, $"branch_ids.{index}")] = ["The selected branch id is invalid."];
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private async Task RevenuesAsync(DateOnly from, DateOnly to, IReadOnlyList<Guid>? selected, Dictionary<Guid, BranchPnlTally> tallies, BranchPnlTally? unassigned, CancellationToken cancellationToken)
    {
        var source = invoices.Query().Where(i =>
            i.Status == InvoiceStatuses.Approved || i.Status == InvoiceStatuses.Posted).Where(i =>
            i.InvoiceType != InvoiceTypes.Proforma
            && i.Date >= from
            && i.Date <= to);
        if (selected is not null)
        {
            source = source.Where(i => i.BranchId != null && selected.Contains(i.BranchId.Value));
        }

        var found = await executor.ToListAsync(
            source.Select(i => new { i.BranchId, i.InvoiceType, i.TotalNet, i.TransportSurchargeAmount, i.ExchangeRate }),
            cancellationToken).ConfigureAwait(false);
        foreach (var invoice in found)
        {
            var tally = invoice.BranchId is { } id ? tallies.GetValueOrDefault(id) : unassigned;
            if (tally is null)
            {
                continue;
            }

            var sign = string.Equals(invoice.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) ? -1m : 1m;
            tally.Revenue += sign * Math.Abs(invoice.TotalNet * invoice.ExchangeRate);
            tally.TransportSurcharges += sign * Math.Abs(invoice.TransportSurchargeAmount * invoice.ExchangeRate);
        }
    }

    private async Task CostsAsync(DateOnly from, DateOnly to, IReadOnlyList<Guid>? selected, Dictionary<Guid, BranchPnlTally> tallies, BranchPnlTally? unassigned, CancellationToken cancellationToken)
    {
        // A reversed entry and its reversal are both in the ledger: they cancel each other.
        var posted = entries.Query().Where(e =>
            (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed)
            && e.PostingDate >= from
            && e.PostingDate <= to);
        if (selected is not null)
        {
            posted = posted.Where(e => e.BranchId != null && selected.Contains(e.BranchId.Value));
        }

        var costAccounts = accounts.Query().Where(a => a.AccountType == LedgerAccountTypes.Cogs || a.AccountType == LedgerAccountTypes.Expense);
        var found = await executor.ToListAsync(
            from line in lines.Query()
            join entry in posted on line.JournalEntryId equals entry.Id
            join account in costAccounts on line.AccountId equals account.Id
            select new { entry.BranchId, account.AccountType, line.DebitAmount, line.CreditAmount, line.FunctionalDebit, line.FunctionalCredit },
            cancellationToken).ConfigureAwait(false);
        foreach (var row in found)
        {
            var tally = row.BranchId is { } id ? tallies.GetValueOrDefault(id) : unassigned;
            if (tally is null)
            {
                continue;
            }

            var amount = (row.FunctionalDebit ?? row.DebitAmount) - (row.FunctionalCredit ?? row.CreditAmount);
            if (string.Equals(row.AccountType, LedgerAccountTypes.Cogs, StringComparison.Ordinal))
            {
                tally.Cogs += amount;
            }
            else
            {
                tally.DirectExpenses += amount;
            }
        }
    }
}
