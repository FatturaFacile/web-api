// <copyright file="PayablesAgingReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Aging of the payables (Laravel "PayablesAgingService"): what is owed to each supplier by days past the due date, for the
/// cash-flow plan. The buckets hold the supplier invoices only; the credit notes are reported next to them and subtracted in the
/// net total. Items in dispute or under block are still debt: they are in the buckets and also shown as held. Amounts are in one
/// currency (the company currency unless asked otherwise): items in another currency are not mixed in.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="names">The supplier names.</param>
/// <param name="settings">The settings of the tenant.</param>
/// <param name="synchronizer">The synchronization with the received documents.</param>
public sealed class PayablesAgingReader(
    IRepository<PayableOpenItem> items,
    PayableSupplierNames names,
    ReceivablesSettings settings,
    PayableOpenItemSynchronizer synchronizer)
{
    /// <summary>
    /// Builds the aging.
    /// </summary>
    /// <param name="asOf">The report date.</param>
    /// <param name="supplierId">Restricts the report to a supplier.</param>
    /// <param name="currency">The currency; the default currency of the tenant when absent.</param>
    /// <param name="withDetail">Whether every supplier carries its detail lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<PayablesAgingReport> ReportAsync(DateOnly asOf, Guid? supplierId, string? currency, bool withDetail, CancellationToken cancellationToken)
    {
        await synchronizer.EnsureAsync(supplierId, cancellationToken).ConfigureAwait(false);
        var code = (string.IsNullOrWhiteSpace(currency) ? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false) : currency).ToUpperInvariant();
        var open = (await items.ListAsync(
                i => i.OpenAmount > 0m && i.Status != PayableItemStatuses.Paid && (supplierId == null || i.SupplierId == supplierId),
                cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.DueDate)
            .ThenBy(i => i.DocumentNumber, StringComparer.Ordinal)
            .ToList();
        var currencies = open.Select(i => i.Currency).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        var inCurrency = open.Where(i => string.Equals(i.Currency, code, StringComparison.Ordinal)).ToList();
        var contacts = await names.LoadAsync([.. inCurrency.Select(i => i.SupplierId)], cancellationToken).ConfigureAwait(false);

        var summary = new Accumulator();
        var rows = new Dictionary<Guid, Accumulator>();
        foreach (var item in inCurrency)
        {
            if (!rows.TryGetValue(item.SupplierId, out var row))
            {
                row = new Accumulator();
                rows[item.SupplierId] = row;
            }

            var days = item.DaysPastDue(asOf);
            var line = new PayablesAgingLine(
                item.Id,
                item.DocumentNumber,
                item.Kind,
                item.DocumentDate,
                item.DueDate,
                Math.Max(0, days),
                PayablesAgingBucket.ForDaysPastDue(days),
                PayableMoney.Round(item.OpenAmount),
                item.Status,
                item.IsHeld);
            row.Add(line, item.IsCreditNote, withDetail);
            summary.Add(line, item.IsCreditNote, withDetail: false);
        }

        var suppliers = rows
            .Select(pair => pair.Value.ToSupplier(pair.Key, contacts.GetValueOrDefault(pair.Key)))
            .OrderByDescending(s => s.TotalOverdue)
            .ThenByDescending(s => s.TotalOpen)
            .ThenBy(s => s.SupplierName ?? string.Empty, StringComparer.Ordinal)
            .ToList();
        return new PayablesAgingReport(asOf, code, currencies, summary.ToSummary(suppliers.Count), suppliers);
    }

    private sealed class Accumulator
    {
        private readonly Dictionary<string, decimal> _buckets = PayablesAgingBucket.Keys.ToDictionary(k => k, _ => 0m, StringComparer.Ordinal);
        private readonly List<PayablesAgingLine> _lines = [];
        private decimal _totalOpen;
        private decimal _totalOverdue;
        private decimal _creditNotes;
        private decimal _held;
        private int _count;

        public void Add(PayablesAgingLine line, bool creditNote, bool withDetail)
        {
            if (creditNote)
            {
                _creditNotes = PayableAmounts.Add(_creditNotes, line.Amount);
            }
            else
            {
                _buckets[line.Bucket] = PayableAmounts.Add(_buckets[line.Bucket], line.Amount);
                _totalOpen = PayableAmounts.Add(_totalOpen, line.Amount);
                if (!string.Equals(line.Bucket, PayablesAgingBucket.Current, StringComparison.Ordinal))
                {
                    _totalOverdue = PayableAmounts.Add(_totalOverdue, line.Amount);
                }

                if (line.OnHold)
                {
                    _held = PayableAmounts.Add(_held, line.Amount);
                }
            }

            _count++;
            if (withDetail)
            {
                _lines.Add(line);
            }
        }

        public PayablesAgingSupplier ToSupplier(Guid supplierId, Contact? contact)
        {
            var name = PayableSupplierNames.Of(contact);
            var taxId = !string.IsNullOrEmpty(contact?.VatNumber) ? contact.VatNumber : contact?.FiscalCode;
            return new PayablesAgingSupplier(
                supplierId,
                string.IsNullOrEmpty(name) ? null : name,
                string.IsNullOrEmpty(taxId) ? null : taxId,
                _buckets,
                _totalOpen,
                _totalOverdue,
                _creditNotes,
                _held,
                _count,
                _lines);
        }

        public PayablesAgingSummary ToSummary(int suppliers) =>
            new(_buckets, _totalOpen, _totalOverdue, _creditNotes, _held, _count, suppliers);
    }
}
