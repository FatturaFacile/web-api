// <copyright file="RevenueByMonthQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: invoiced net revenue by month of a given year.
/// </summary>
/// <param name="invoices">The sales invoice repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The date/time provider.</param>
public sealed class RevenueByMonthQuery(
    IRepository<Invoice> invoices,
    IQueryExecutor executor,
    IDateTimeProvider clock) : ICatalogueQuery
{
    /// <inheritdoc/>
    public string Key => "revenue_by_month";

    /// <inheritdoc/>
    public string Module => "invoicing";

    /// <inheritdoc/>
    public string Description => "Invoiced amount by month of a year, before tax";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "fatturato",
        "ricavi",
        "revenue",
        "turnover",
        "umsatz",
        "chiffre d'affaires",
    ];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters => new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal)
    {
        ["year"] = new(2000, 2100, clock.UtcNow.Year),
    };

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken)
    {
        var year = parameters.GetValueOrDefault("year", clock.UtcNow.Year);
        var from = new DateOnly(year, 1, 1);
        var to = new DateOnly(year, 12, 31);

        var query = invoices.Query()
            .Where(i => i.TenantId == tenantId)
            .Where(i => i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote)
            .Where(i => i.Date >= from && i.Date <= to)
            .Select(i => new { i.Date, i.Currency, i.TotalNet });

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows
                .GroupBy(r => new { r.Date.Month, r.Currency })
                .OrderBy(g => g.Key.Month)
                .ThenBy(g => g.Key.Currency, StringComparer.Ordinal)
                .Select(g => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["month"] = g.Key.Month,
                    ["currency"] = g.Key.Currency,
                    ["revenue"] = g.Sum(r => r.TotalNet),
                }),
        ];
    }
}
