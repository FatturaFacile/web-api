// <copyright file="PurchasesKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>Net purchases of the period from supplier invoices posted to the ledger.</summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="context">The shared context.</param>
public sealed class PurchasesKpiCalculator(IRepository<PassiveInvoice> invoices, KpiContext context) : IKpiCalculator
{
    /// <inheritdoc/>
    public string Key => AnalyticsVocabulary.Purchases;

    /// <inheritdoc/>
    public string Label => "Net purchases";

    /// <inheritdoc/>
    public string Unit => AnalyticsVocabulary.UnitCurrency;

    /// <inheritdoc/>
    public string Kind => AnalyticsVocabulary.KindPeriod;

    /// <inheritdoc/>
    public string RequiredModule => "procurement";

    /// <summary>The net amount of a supplier document, negative for a credit note.</summary>
    /// <param name="invoice">The document.</param>
    /// <returns>The signed net amount.</returns>
    public static decimal SignedNet(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return invoice.IsCreditNote ? -Math.Abs(invoice.TotalNet) : invoice.TotalNet;
    }

    /// <inheritdoc/>
    public Task<KpiFigure> CalculateAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildFigureAsync(period, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<KpiTable> TableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildTableAsync(period, limit, cancellationToken);
    }

    private static List<(Guid SupplierId, decimal Net)> Converted(IEnumerable<PassiveInvoice> posted, string accounting)
    {
        var converted = new List<(Guid SupplierId, decimal Net)>();
        foreach (var invoice in posted)
        {
            if (KpiAmounts.Factor(invoice.Currency, invoice.ExchangeRate, accounting) is { } factor)
            {
                converted.Add((invoice.SupplierId, SignedNet(invoice) * factor));
            }
        }

        return converted;
    }

    private async Task<KpiTable> BuildTableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        var accounting = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var converted = Converted(await PostedAsync(period, cancellationToken).ConfigureAwait(false), accounting);
        var contacts = await context.ContactsAsync(converted.Select(c => c.SupplierId), cancellationToken).ConfigureAwait(false);
        return new KpiTable(
            ["supplier_id", "supplier", "net", "documents"],
            [
                .. converted
                    .GroupBy(c => c.SupplierId)
                    .Select(g => (Id: g.Key, Net: g.Sum(c => c.Net), Count: g.Count()))
                    .OrderByDescending(g => g.Net)
                    .Take(limit)
                    .Select(g => (IReadOnlyList<object?>)[g.Id, contacts.GetValueOrDefault(g.Id)?.DisplayName, KpiAmounts.Text(g.Net), g.Count]),
            ]);
    }

    private async Task<KpiFigure> BuildFigureAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var accounting = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var posted = await PostedAsync(period, cancellationToken).ConfigureAwait(false);
        var converted = Converted(posted, accounting);
        return new KpiFigure(
            converted.Count == 0 ? null : KpiAmounts.Text(converted.Sum(c => c.Net)),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["currency"] = accounting,
                ["document_count"] = converted.Count,
                ["excluded_without_exchange_rate"] = posted.Count - converted.Count,
            });
    }

    private Task<IReadOnlyList<PassiveInvoice>> PostedAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var from = period.From;
        var to = period.To;
        return invoices.ListAsync(i => i.GlJournalEntryId != null && i.Date >= from && i.Date <= to, cancellationToken);
    }
}
