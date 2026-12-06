// <copyright file="PaymentRunPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Works out a payment run from the open items that may be paid: which invoices are selected, the cash discount taken on each,
/// the supplier credit notes offset against them (oldest due date first, never more than what the supplier is paid) and the
/// bank transfers, one per supplier, creditor IBAN and currency. It only calculates: the caller decides which items are
/// eligible and saves the result.
/// An invoice is selected when it falls due by the cutoff date, or when its cash discount deadline falls on or before the
/// cutoff and the discount is still available on the execution date (the last run that earns it).
/// </summary>
public static class PaymentRunPlanner
{
    /// <summary>
    /// Plans a run.
    /// </summary>
    /// <param name="debits">The invoices that may be paid.</param>
    /// <param name="credits">The credit notes that may be offset.</param>
    /// <param name="terms">The cash-discount terms by open item.</param>
    /// <param name="criteria">The shape of the run.</param>
    /// <param name="excluded">The items already left out by the caller (held, not approved).</param>
    /// <returns>The plan.</returns>
    public static PaymentRunPlan Plan(
        IEnumerable<PayableOpenItem> debits,
        IEnumerable<PayableOpenItem> credits,
        IReadOnlyDictionary<Guid, SkontoTerms?> terms,
        PlanCriteria criteria,
        IReadOnlyList<PlannedExclusion> excluded)
    {
        ArgumentNullException.ThrowIfNull(debits);
        ArgumentNullException.ThrowIfNull(credits);
        ArgumentNullException.ThrowIfNull(terms);
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(excluded);

        var left = new List<PlannedExclusion>(excluded);
        var rows = new List<PlanRow>();
        foreach (var item in Ordered(debits))
        {
            var row = SelectRow(item, terms.GetValueOrDefault(item.Id), criteria, left);
            if (row is not null)
            {
                rows.Add(row);
            }
        }

        var offsets = new List<PlannedOffset>();
        var creditRows = new List<PlannedItem>();
        if (criteria.NetCredits)
        {
            Offset(rows, Ordered(credits), offsets, creditRows);
        }

        var transfers = Transfers(rows, criteria.Currency);
        var items = rows.Select(r => r.ToPlanned()).Concat(creditRows).ToList();
        var totals = new PlanTotals(
            Sum(rows, r => r.OpenAmount),
            Sum(rows, r => r.CreditApplied),
            Sum(rows, r => r.SkontoAmount),
            Sum(rows, r => r.Cash),
            items.Count,
            transfers.Count);
        return new PaymentRunPlan(items, offsets, transfers, left, totals);
    }

    private static IOrderedEnumerable<PayableOpenItem> Ordered(IEnumerable<PayableOpenItem> items) =>
        items.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber, StringComparer.Ordinal);

    private static decimal Sum(List<PlanRow> rows, Func<PlanRow, decimal> field) =>
        rows.Aggregate(0m, (sum, row) => PayableMoney.Round(sum + field(row)));

    private static PlanRow? SelectRow(PayableOpenItem item, SkontoTerms? terms, PlanCriteria criteria, List<PlannedExclusion> excluded)
    {
        var result = SkontoCalculator.Calculate(terms, item.DocumentDate, item.OpenAmount, isCreditNote: false, item.IsPartiallyPaid, criteria.Execution);
        var skontoTaken = criteria.IncludeSkonto && result.Eligible;
        var due = item.DueDate <= criteria.Cutoff;
        var lastChance = skontoTaken && result.DeadlineDate is { } deadline && deadline <= criteria.Cutoff;
        if (!criteria.SelectAll && !due && !lastChance)
        {
            return null;
        }

        if (string.IsNullOrEmpty(item.CreditorIban))
        {
            excluded.Add(new PlannedExclusion(item.Id, item.DocumentNumber, item.SupplierId, "missing_iban"));
            return null;
        }

        return new PlanRow(item)
        {
            Reason = skontoTaken ? PayableSelectionReasons.Skonto : PayableSelectionReasons.Due,
            OpenAmount = PayableMoney.Round(item.OpenAmount),
            SkontoPercentage = skontoTaken ? result.Percentage : null,
            SkontoDeadline = skontoTaken ? result.DeadlineDate : null,
            SkontoAmount = skontoTaken ? result.SavingsAmount : 0m,
            Cash = skontoTaken ? result.NetPayableWithSkonto : PayableMoney.Round(item.OpenAmount),
            Iban = item.CreditorIban.ToUpperInvariant(),
        };
    }

    private static void Offset(List<PlanRow> rows, IEnumerable<PayableOpenItem> credits, List<PlannedOffset> offsets, List<PlannedItem> creditRows)
    {
        var pools = new Dictionary<string, List<CreditPool>>(StringComparer.Ordinal);
        foreach (var credit in credits)
        {
            var key = PoolKey(credit.SupplierId, credit.PassiveInvoiceId is not null);
            if (!pools.TryGetValue(key, out var pool))
            {
                pool = [];
                pools[key] = pool;
            }

            pool.Add(new CreditPool(credit, PayableMoney.Round(credit.OpenAmount)));
        }

        foreach (var row in rows)
        {
            if (pools.TryGetValue(PoolKey(row.Item.SupplierId, row.Item.PassiveInvoiceId is not null), out var pool))
            {
                Apply(row, pool, offsets);
            }
        }

        foreach (var entry in pools.Values.SelectMany(pool => pool).Where(entry => entry.Used > 0m))
        {
            var credit = entry.Item;
            creditRows.Add(new PlannedItem(
                credit.Id,
                credit.SupplierId,
                PayableKinds.CreditNote,
                credit.DocumentNumber,
                credit.DueDate,
                PayableSelectionReasons.CreditNote,
                PayableMoney.Round(credit.OpenAmount),
                SkontoPercentage: null,
                SkontoDeadline: null,
                SkontoAmount: 0m,
                CreditAppliedAmount: 0m,
                CashAmount: 0m,
                entry.Used,
                credit.CreditorIban?.ToUpperInvariant()));
        }
    }

    private static void Apply(PlanRow row, List<CreditPool> pool, List<PlannedOffset> offsets)
    {
        foreach (var entry in pool)
        {
            if (row.Cash <= 0m)
            {
                break;
            }

            if (entry.Remaining <= 0m)
            {
                continue;
            }

            var take = Math.Min(entry.Remaining, row.Cash);
            entry.Remaining = PayableMoney.Round(entry.Remaining - take);
            entry.Used = PayableMoney.Round(entry.Used + take);
            row.CreditApplied = PayableMoney.Round(row.CreditApplied + take);
            row.Cash = PayableMoney.Round(row.Cash - take);
            offsets.Add(new PlannedOffset(row.Item.Id, entry.Item.Id, take));
        }
    }

    private static string PoolKey(Guid supplierId, bool linked) => supplierId.ToString("D") + "|" + (linked ? "linked" : "manual");

    private static List<PlannedTransfer> Transfers(List<PlanRow> rows, string currency)
    {
        var groups = new Dictionary<string, List<PlanRow>>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var key = row.Item.SupplierId.ToString("D") + "|" + row.Iban + "|" + currency;
            if (!groups.TryGetValue(key, out var group))
            {
                group = [];
                groups[key] = group;
            }

            group.Add(row);
        }

        return
        [
            .. groups.Values.Select(group => new PlannedTransfer(
                group[0].Item.SupplierId,
                group[0].Iban,
                currency,
                Sum(group, r => r.OpenAmount),
                Sum(group, r => r.SkontoAmount),
                Sum(group, r => r.CreditApplied),
                Sum(group, r => r.Cash),
                [.. group.Select(r => r.Item.Id)],
                [.. group.Select(r => r.Item.DocumentNumber)])),
        ];
    }

    private sealed class CreditPool(PayableOpenItem item, decimal remaining)
    {
        public PayableOpenItem Item { get; } = item;

        public decimal Remaining { get; set; } = remaining;

        public decimal Used { get; set; }
    }

    private sealed class PlanRow(PayableOpenItem item)
    {
        public PayableOpenItem Item { get; } = item;

        public string Reason { get; init; } = PayableSelectionReasons.Due;

        public decimal OpenAmount { get; init; }

        public decimal? SkontoPercentage { get; init; }

        public DateOnly? SkontoDeadline { get; init; }

        public decimal SkontoAmount { get; init; }

        public decimal CreditApplied { get; set; }

        public decimal Cash { get; set; }

        public string? Iban { get; init; }

        public PlannedItem ToPlanned() => new(
            Item.Id,
            Item.SupplierId,
            PayableKinds.Invoice,
            Item.DocumentNumber,
            Item.DueDate,
            Reason,
            OpenAmount,
            SkontoPercentage,
            SkontoDeadline,
            SkontoAmount,
            CreditApplied,
            Cash,
            0m,
            Iban);
    }
}
