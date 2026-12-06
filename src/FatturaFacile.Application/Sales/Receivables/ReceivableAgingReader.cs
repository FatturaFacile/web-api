// <copyright file="ReceivableAgingReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Builds the aging of the receivables (Laravel "ReceivableAgingService"): the open amount by days past due, in total and
/// by customer, with the aging bucket engine of the domain. The buckets use the default bounds (30, 60, 90 and 120 days):
/// the tenant preference group that customizes them is not migrated.
/// </summary>
/// <param name="synchronizer">Keeps the open items aligned with the invoices.</param>
/// <param name="items">The open items.</param>
/// <param name="contacts">The customers.</param>
/// <param name="settings">The settings of the tenant.</param>
public sealed class ReceivableAgingReader(
    ReceivableItemSynchronizer synchronizer,
    IRepository<ReceivableOpenItem> items,
    IRepository<Contact> contacts,
    ReceivablesSettings settings)
{
    /// <summary>
    /// Gets the aging engine of the tenant.
    /// </summary>
    /// <returns>The engine with the default bounds.</returns>
    public static AgingBucketEngine Engine() => new();

    /// <summary>
    /// Builds the aging on a day.
    /// </summary>
    /// <param name="today">The reference day.</param>
    /// <param name="customerId">Restricts the aging to a customer.</param>
    /// <param name="currency">The currency; the default currency of the tenant when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aging.</returns>
    public async Task<ReceivablesAgingDto> AgingAsync(DateOnly today, Guid? customerId, string? currency, CancellationToken cancellationToken)
    {
        var engine = Engine();
        var code = currency ?? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false);
        await synchronizer.SyncAsync(customerId, cancellationToken).ConfigureAwait(false);
        var open = await OpenItemsAsync(customerId, cancellationToken).ConfigureAwait(false);
        var currencies = open.Select(i => i.Currency).Distinct(StringComparer.Ordinal).ToList();
        var inCurrency = open.Where(i => string.Equals(i.Currency, code, StringComparison.Ordinal)).ToList();
        var totals = engine.Totals(inCurrency.Select(i => i.ToCalculatorItem(today)), today);
        var groups = inCurrency.GroupBy(i => i.CustomerId).ToDictionary(g => g.Key, g => g.ToList());
        var customerIds = groups.Keys.ToList();
        var names = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        var customers = groups
            .Select(group => Row(engine, today, group.Key, group.Value, names.GetValueOrDefault(group.Key)))
            .OrderByDescending(r => r.TotalOverdue)
            .ToList();
        var overdue = totals.Where(t => !IsCurrent(t.Key)).Sum(t => t.Value);
        var over90 = engine.KeysOver(90).Sum(key => totals[key]);
        return new ReceivablesAgingDto(
            today,
            code,
            currencies,
            [.. engine.Buckets.Select(b => new AgingBucketDto(b.Key, b.From, b.To))],
            Format(totals),
            ReceivablesMath.Round(totals.Values.Sum()),
            ReceivablesMath.Round(overdue),
            ReceivablesMath.Round(over90),
            customers);
    }

    /// <summary>
    /// Lists the open items that still have something to collect.
    /// </summary>
    /// <param name="customerId">Restricts the items to a customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    public Task<IReadOnlyList<ReceivableOpenItem>> OpenItemsAsync(Guid? customerId, CancellationToken cancellationToken)
    {
        var writtenOff = ReceivableStatus.WrittenOff.ToWire();
        return items.ListAsync(
            i => i.OpenAmount > 0m && i.Status != writtenOff && (customerId == null || i.CustomerId == customerId),
            cancellationToken);
    }

    private static bool IsCurrent(string key) => string.Equals(key, AgingBucketEngine.Current, StringComparison.Ordinal);

    private static Dictionary<string, string> Format(IReadOnlyDictionary<string, decimal> totals) =>
        totals.ToDictionary(t => t.Key, t => ReceivablesText.Money(t.Value), StringComparer.Ordinal);

    private static AgingCustomerDto Row(AgingBucketEngine engine, DateOnly today, Guid customer, List<ReceivableOpenItem> rows, string? name)
    {
        var totals = engine.Totals(rows.Select(i => i.ToCalculatorItem(today)), today);
        var open = totals.Values.Sum();
        var overdue = totals.Where(t => !IsCurrent(t.Key)).Sum(t => t.Value);
        return new AgingCustomerDto(customer, Format(totals), ReceivablesMath.Round(open), ReceivablesMath.Round(overdue), rows.Count, name);
    }
}
