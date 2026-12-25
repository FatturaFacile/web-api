// <copyright file="AgingKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>Open items by days past due, as of today.</summary>
/// <param name="context">The shared context.</param>
public abstract class AgingKpiCalculator(KpiContext context) : IKpiCalculator
{
    private static readonly string[] Buckets = ["not_due", "days_1_30", "days_31_60", "days_61_90", "over_90"];

    /// <inheritdoc/>
    public abstract string Key { get; }

    /// <inheritdoc/>
    public abstract string Label { get; }

    /// <inheritdoc/>
    public string Unit => AnalyticsVocabulary.UnitCurrency;

    /// <inheritdoc/>
    public string Kind => AnalyticsVocabulary.KindSnapshot;

    /// <inheritdoc/>
    public abstract string RequiredModule { get; }

    /// <summary>The bucket of a document.</summary>
    /// <param name="dueDate">The due date.</param>
    /// <param name="today">Today.</param>
    /// <returns>The index of the bucket, from not yet due to the oldest.</returns>
    public static int Bucket(DateOnly dueDate, DateOnly today) => (today.DayNumber - dueDate.DayNumber) switch
    {
        <= 0 => 0,
        <= 30 => 1,
        <= 60 => 2,
        <= 90 => 3,
        _ => 4,
    };

    /// <inheritdoc/>
    public async Task<KpiFigure> CalculateAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var (today, accounting, open, converted) = await ReadAsync(cancellationToken).ConfigureAwait(false);
        var totals = Totals(converted.Select(c => (c.Item, c.Amount)), today);
        var empty = converted.Count == 0;
        return new KpiFigure(
            empty ? null : KpiAmounts.Text(totals.Sum()),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["as_of"] = today,
                ["currency"] = accounting,
                ["document_count"] = converted.Count,
                ["buckets"] = empty ? null : Buckets.Select((name, i) => (name, i)).ToDictionary(b => b.name, b => KpiAmounts.Text(totals[b.i]), StringComparer.Ordinal),
                ["overdue"] = empty ? null : KpiAmounts.Text(totals.Skip(1).Sum()),
                ["excluded_without_exchange_rate"] = open - converted.Count,
            });
    }

    /// <inheritdoc/>
    public async Task<KpiTable> TableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        var (today, _, _, converted) = await ReadAsync(cancellationToken).ConfigureAwait(false);
        var contacts = await context.ContactsAsync(converted.Select(c => c.Item.ContactId), cancellationToken).ConfigureAwait(false);
        return new KpiTable(
            ["counterparty_id", "counterparty", .. Buckets, "outstanding"],
            [
                .. converted
                    .GroupBy(c => c.Item.ContactId)
                    .Select(g => (Id: g.Key, Totals: Totals(g.Select(c => (c.Item, c.Amount)), today)))
                    .OrderByDescending(g => g.Totals.Sum())
                    .Take(limit)
                    .Select(g => (IReadOnlyList<object?>)[
                        g.Id,
                        contacts.GetValueOrDefault(g.Id)?.DisplayName,
                        .. g.Totals.Select(t => (object?)KpiAmounts.Text(t)),
                        KpiAmounts.Text(g.Totals.Sum()),
                    ]),
            ]);
    }

    /// <summary>Reads the open documents.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents with something left to settle.</returns>
    protected abstract Task<IReadOnlyList<AgingItem>> OpenItemsAsync(CancellationToken cancellationToken);

    private static decimal[] Totals(IEnumerable<(AgingItem Item, decimal Amount)> items, DateOnly today)
    {
        var totals = new decimal[Buckets.Length];
        foreach (var (item, amount) in items)
        {
            totals[Bucket(item.DueDate, today)] += amount;
        }

        return totals;
    }

    private async Task<(DateOnly Today, string Currency, int Open, List<(AgingItem Item, decimal Amount)> Converted)> ReadAsync(CancellationToken cancellationToken)
    {
        var today = await context.TodayAsync(cancellationToken).ConfigureAwait(false);
        var accounting = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var open = await OpenItemsAsync(cancellationToken).ConfigureAwait(false);
        var converted = new List<(AgingItem Item, decimal Amount)>();
        foreach (var item in open)
        {
            if (KpiAmounts.Factor(item.Currency, item.ExchangeRate, accounting) is { } factor)
            {
                converted.Add((item, item.Outstanding * factor));
            }
        }

        return (today, accounting, open.Count, converted);
    }
}
