// <copyright file="RevenueScheduler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The scheduling of the revenue of the subscriptions (Laravel "RevenueRecognitionService::scheduleDocument" and "releaseCredit"). The lines
/// of an issued invoice become performance obligations of the revenue contract of the subscription, spread over their service period in
/// monthly slices by days (point in time lines, such as setup fees and usage billed in arrears, in one slice), and the revenue the
/// invoice booked moves to the deferred revenue with an entry of its own. A refund credit note releases its share of the deferred revenue
/// at once and adds negative slices. The caller saves.
/// </summary>
/// <param name="contracts">The revenue contracts.</param>
/// <param name="obligations">The performance obligations.</param>
/// <param name="slices">The revenue slices.</param>
/// <param name="ledgerAccounts">The ledger accounts.</param>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The default accounts.</param>
public sealed class RevenueScheduler(
    IRepository<RevenueContract> contracts,
    IRepository<PerformanceObligation> obligations,
    IRepository<RevenueSchedule> slices,
    IRepository<LedgerAccount> ledgerAccounts,
    LedgerSourcePoster poster,
    LedgerDefaultAccounts accounts)
{
    /// <summary>The code of the deferred revenue account created when the chart has none.</summary>
    public const string DeferredRevenueCode = "2300";

    /// <summary>The code of the sales returns account the credit notes debit.</summary>
    public const string SalesReturnsCode = "4090";

    private readonly Dictionary<Guid, RevenueContract> _tracked = [];

    /// <summary>Gets the last day of the month of a day.</summary>
    /// <param name="date">The day.</param>
    /// <returns>The last day of its month.</returns>
    public static DateOnly MonthEnd(DateOnly date) => new(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));

    /// <summary>Spreads the lines of an issued invoice over their service period and defers the revenue the invoice booked.</summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="invoice">The invoice.</param>
    /// <param name="schedule">The billed period of the invoice.</param>
    /// <param name="lines">The lines, with their net amounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task ScheduleInvoiceAsync(Subscription subscription, SubscriptionPlan plan, Invoice invoice, InvoiceSchedule? schedule, IReadOnlyList<RevenueLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return RunAsync();

        async Task RunAsync()
        {
            var total = await ScheduleAsync(subscription, plan, invoice, "invoice", schedule, lines, cancellationToken).ConfigureAwait(false);
            if (total <= 0m)
            {
                return;
            }

            var deferred = await DeferredAccountAsync(plan, cancellationToken).ConfigureAwait(false);
            var revenue = await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false);
            await PostAsync(invoice, subscription, revenue, deferred, total, $"Revenue deferred by invoice {invoice.InvoiceNumber} ({subscription.SubscriptionNumber})", cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Spreads a credit note (negative obligations) and releases at once the deferred revenue it gave back, so the sales returns the credit
    /// note booked are offset and the liability only holds what is still owed.
    /// </summary>
    /// <param name="subscription">The subscription.</param>
    /// <param name="plan">The plan.</param>
    /// <param name="creditNote">The credit note.</param>
    /// <param name="schedule">The billed period of the credit note.</param>
    /// <param name="line">The credited line, with its (positive) net amount.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are staged.</returns>
    public Task ScheduleCreditAsync(Subscription subscription, SubscriptionPlan plan, Invoice creditNote, InvoiceSchedule? schedule, RevenueLine line, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subscription);
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(creditNote);
        ArgumentNullException.ThrowIfNull(line);
        return RunAsync();

        async Task RunAsync()
        {
            var credit = SubscriptionMoney.Round2(Math.Abs(line.Amount));
            _ = await ScheduleAsync(subscription, plan, creditNote, "credit_note", schedule, [line with { Amount = -credit }], cancellationToken).ConfigureAwait(false);
            if (credit == 0m)
            {
                return;
            }

            var deferred = await DeferredAccountAsync(plan, cancellationToken).ConfigureAwait(false);
            var returns = await accounts.ByCodeAsync(SalesReturnsCode, "Sales Returns & Allowances (Resi su Vendite)", LedgerAccountTypes.Revenue, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            await PostAsync(creditNote, subscription, deferred, returns, credit, $"Deferred revenue released by credit note {creditNote.InvoiceNumber} ({subscription.SubscriptionNumber})", cancellationToken).ConfigureAwait(false);
        }
    }

    private static IReadOnlyList<(DateOnly Month, decimal Amount)> Slice(RevenueLine line)
    {
        if (line.PointInTime || line.End < line.Start)
        {
            return [(MonthEnd(line.Start), line.Amount)];
        }

        var days = BillingCalendar.Days(line.Start, line.End);
        var result = new List<(DateOnly, decimal)>();
        var allocated = 0m;
        var cursor = line.Start;
        while (cursor <= line.End)
        {
            var monthEnd = MonthEnd(cursor);
            var segmentEnd = monthEnd < line.End ? monthEnd : line.End;
            var share = segmentEnd >= line.End
                ? SubscriptionMoney.Round2(line.Amount - allocated)
                : SubscriptionMoney.Round2(line.Amount * SubscriptionMoney.Divide(BillingCalendar.Days(cursor, segmentEnd), days));
            allocated += share;
            result.Add((monthEnd, share));
            cursor = segmentEnd.AddDays(1);
        }

        return result;
    }

    private async Task<decimal> ScheduleAsync(Subscription subscription, SubscriptionPlan plan, Invoice document, string documentType, InvoiceSchedule? schedule, IReadOnlyList<RevenueLine> lines, CancellationToken cancellationToken)
    {
        var contract = await ContractOfAsync(subscription, cancellationToken).ConfigureAwait(false);
        var deferred = await DeferredAccountAsync(plan, cancellationToken).ConfigureAwait(false);
        var revenue = await RevenueAccountAsync(plan, cancellationToken).ConfigureAwait(false);
        var prefix = documentType[..3].ToUpperInvariant();
        var suffix = document.Id.ToString("N", CultureInfo.InvariantCulture)[^8..];
        var added = 0m;
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var amount = SubscriptionMoney.Round2(line.Amount);
            if (amount == 0m)
            {
                continue;
            }

            var code = string.Create(CultureInfo.InvariantCulture, $"{prefix}-{suffix}-{index + 1}");
            var method = line.PointInTime ? PerformanceObligation.PointInTime : PerformanceObligation.OverTime;
            var obligation = new PerformanceObligation(contract.Id, code, new ObligationTerms(line.Description, amount, method, line.Start, line.End, revenue, deferred, schedule?.Id, documentType, document.Id));
            await obligations.AddAsync(obligation, cancellationToken).ConfigureAwait(false);
            foreach (var (month, share) in Slice(line with { Amount = amount }))
            {
                await slices.AddAsync(new RevenueSchedule(obligation.Id, month, share), cancellationToken).ConfigureAwait(false);
            }

            added += amount;
        }

        contract.AddTransactionPrice(added, subscription.TermEndDate);
        return SubscriptionMoney.Round2(added);
    }

    private async Task<RevenueContract> ContractOfAsync(Subscription subscription, CancellationToken cancellationToken)
    {
        if (_tracked.TryGetValue(subscription.Id, out var known))
        {
            return known;
        }

        var stored = (await contracts.ListAsync(c => c.SubscriptionId == subscription.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var contract = stored is null ? null : await contracts.GetByIdAsync(stored.Id, cancellationToken).ConfigureAwait(false);
        if (contract is null)
        {
            contract = new RevenueContract("REV-" + subscription.SubscriptionNumber, subscription.Id, subscription.Currency, subscription.StartDate, subscription.TermEndDate);
            await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        }

        _tracked[subscription.Id] = contract;
        return contract;
    }

    private async Task<Guid> DeferredAccountAsync(SubscriptionPlan plan, CancellationToken cancellationToken)
    {
        var id = plan.DeferredRevenueAccountId ?? Guid.Empty;
        var usable = id != Guid.Empty && await ledgerAccounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false);
        return usable ? id : await accounts.ByCodeAsync(DeferredRevenueCode, "Deferred revenue (Ratei e risconti passivi)", LedgerAccountTypes.Liability, NormalBalances.Credit, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> RevenueAccountAsync(SubscriptionPlan plan, CancellationToken cancellationToken)
    {
        var id = plan.RevenueAccountId ?? Guid.Empty;
        var usable = id != Guid.Empty && await ledgerAccounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false);
        return usable ? id : await accounts.SalesRevenueAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task PostAsync(Invoice document, Subscription subscription, Guid debit, Guid credit, decimal amount, string description, CancellationToken cancellationToken)
    {
        JournalPostingLine[] lines =
        [
            new() { AccountId = debit, DebitAmount = amount, Currency = subscription.Currency, Description = description },
            new() { AccountId = credit, CreditAmount = amount, Currency = subscription.Currency, Description = description },
        ];
        _ = await poster.PostAsync(
            new SourcePosting(JournalTypes.SubscriptionDeferralSource, document.Id, document.Date, description, lines, document.InvoiceNumber, SourcePosting.NewEntryNumber("SUB-DEF")),
            cancellationToken).ConfigureAwait(false);
    }
}
