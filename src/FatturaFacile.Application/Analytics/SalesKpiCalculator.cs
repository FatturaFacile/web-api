// <copyright file="SalesKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Analytics;

/// <summary>Net sales of the period from posted invoices, credit notes subtracted.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="context">The shared context.</param>
public sealed class SalesKpiCalculator(IRepository<Invoice> invoices, KpiContext context) : IKpiCalculator
{
    /// <inheritdoc/>
    public string Key => AnalyticsVocabulary.Sales;

    /// <inheritdoc/>
    public string Label => "Net sales";

    /// <inheritdoc/>
    public string Unit => AnalyticsVocabulary.UnitCurrency;

    /// <inheritdoc/>
    public string Kind => AnalyticsVocabulary.KindPeriod;

    /// <inheritdoc/>
    public string RequiredModule => "invoicing";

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

    private static decimal Signed(Invoice invoice, decimal amount) => invoice.IsCreditNote && amount >= 0m ? -amount : amount;

    private static List<(Guid ContactId, decimal Net, decimal Tax)> Converted(IEnumerable<Invoice> posted, string accounting)
    {
        var converted = new List<(Guid ContactId, decimal Net, decimal Tax)>();
        foreach (var invoice in posted)
        {
            if (KpiAmounts.Factor(invoice.Currency, invoice.ExchangeRate, accounting) is { } factor)
            {
                converted.Add((invoice.ContactId, CommissionInvoices.SignedNet(invoice) * factor, Signed(invoice, invoice.TotalTax) * factor));
            }
        }

        return converted;
    }

    private async Task<KpiTable> BuildTableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        var accounting = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var converted = Converted(await PostedAsync(period, cancellationToken).ConfigureAwait(false), accounting);
        var contacts = await context.ContactsAsync(converted.Select(c => c.ContactId), cancellationToken).ConfigureAwait(false);
        return new KpiTable(
            ["customer_id", "customer", "net", "documents"],
            [
                .. converted
                    .GroupBy(c => c.ContactId)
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
                ["tax"] = converted.Count == 0 ? null : KpiAmounts.Text(converted.Sum(c => c.Tax)),
                ["excluded_without_exchange_rate"] = posted.Count - converted.Count,
            });
    }

    private Task<IReadOnlyList<Invoice>> PostedAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var from = period.From;
        var to = period.To;
        return invoices.ListAsync(
            i => i.PostedAt != null && i.Date >= from && i.Date <= to && i.InvoiceType != InvoiceTypes.Proforma,
            cancellationToken);
    }
}
