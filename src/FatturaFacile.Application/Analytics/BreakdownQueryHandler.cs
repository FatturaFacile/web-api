// <copyright file="BreakdownQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Groups two years of sales or purchases.</summary>
/// <param name="issued">The issued invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="passive">The supplier invoices.</param>
/// <param name="context">The shared context.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class BreakdownQueryHandler(
    IssuedInvoices issued,
    IRepository<InvoiceItem> items,
    IRepository<PassiveInvoice> passive,
    KpiContext context,
    ITenantCalendar calendar)
    : IRequestHandler<BreakdownQuery, BreakdownDto>
{
    /// <inheritdoc/>
    public Task<BreakdownDto> Handle(BreakdownQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<BreakdownRowDto> Rows(IEnumerable<BreakdownAmount> amounts, int year) =>
    [
        .. amounts
            .GroupBy(a => a.Key, StringComparer.Ordinal)
            .Select(g => (
                g.Key,
                Label: g.Min(a => a.Label),
                Current: g.Where(a => a.Year == year).Sum(a => a.Amount),
                Previous: g.Where(a => a.Year != year).Sum(a => a.Amount)))
            .OrderByDescending(g => g.Current)
            .ThenBy(g => g.Label, StringComparer.Ordinal)
            .Select(g => new BreakdownRowDto(
                g.Key.Length == 0 ? null : g.Key,
                g.Label,
                KpiAmounts.Text(g.Current),
                KpiAmounts.Text(g.Previous),
                YearOverYear.Change(g.Current, g.Previous))),
    ];

    private async Task<BreakdownDto> HandleCoreAsync(BreakdownQuery request, CancellationToken cancellationToken)
    {
        if (request.Dimension is not (BreakdownDimensions.CustomerType or BreakdownDimensions.Product or BreakdownDimensions.Purchases))
        {
            throw AnalyticsErrors.UnknownDimension();
        }

        var year = AnalyticsRules.ParseYear(request.Year) ?? (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).Year;
        var amounts = request.Dimension switch
        {
            BreakdownDimensions.CustomerType => await ByCustomerTypeAsync(year, cancellationToken).ConfigureAwait(false),
            BreakdownDimensions.Product => await ByProductAsync(year, cancellationToken).ConfigureAwait(false),
            _ => await BySupplierAsync(year, cancellationToken).ConfigureAwait(false),
        };

        return new BreakdownDto(request.Dimension, year, year - 1, Rows(amounts, year));
    }

    private async Task<List<BreakdownAmount>> ByCustomerTypeAsync(int year, CancellationToken cancellationToken)
    {
        var documents = await issued.LoadAsync(year, cancellationToken).ConfigureAwait(false);
        var contacts = await context.ContactsAsync(documents.Select(d => d.Invoice.ContactId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. documents.Select(d =>
            {
                var type = string.IsNullOrWhiteSpace(contacts.GetValueOrDefault(d.Invoice.ContactId)?.VatNumber) ? "private" : "business";
                return new BreakdownAmount(type, type, d.Invoice.Date.Year, IssuedInvoices.SignedAmount(d.Invoice, d.Invoice.TotalNet) * d.Rate);
            }),
        ];
    }

    private async Task<List<BreakdownAmount>> ByProductAsync(int year, CancellationToken cancellationToken)
    {
        var documents = (await issued.LoadAsync(year, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Invoice.Id);
        var ids = documents.Keys.ToList();
        var lines = await items.ListAsync(i => ids.Contains(i.InvoiceId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. lines.Select(line =>
            {
                var (invoice, rate) = documents[line.InvoiceId];
                return new BreakdownAmount(
                    line.ProductId?.ToString() ?? line.Description,
                    line.Description,
                    invoice.Date.Year,
                    IssuedInvoices.SignedAmount(invoice, line.LineTotal) * rate);
            }),
        ];
    }

    private async Task<List<BreakdownAmount>> BySupplierAsync(int year, CancellationToken cancellationToken)
    {
        var accounting = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var from = new DateOnly(year - 1, 1, 1);
        var to = new DateOnly(year, 12, 31);
        var documents = await passive.ListAsync(i => i.Date >= from && i.Date <= to, cancellationToken).ConfigureAwait(false);
        var contacts = await context.ContactsAsync(documents.Select(d => d.SupplierId), cancellationToken).ConfigureAwait(false);
        var amounts = new List<BreakdownAmount>();
        foreach (var document in documents)
        {
            if (KpiAmounts.Factor(document.Currency, document.ExchangeRate, accounting) is { } factor)
            {
                amounts.Add(new BreakdownAmount(
                    document.SupplierId.ToString(),
                    contacts.GetValueOrDefault(document.SupplierId)?.DisplayName,
                    document.Date.Year,
                    PurchasesKpiCalculator.SignedNet(document) * factor));
            }
        }

        return amounts;
    }
}
