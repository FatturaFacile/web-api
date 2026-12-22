// <copyright file="OpenReceivablesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: open receivables grouped by currency.
/// </summary>
/// <param name="invoices">The sales invoice repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class OpenReceivablesQuery(IRepository<Invoice> invoices, IQueryExecutor executor) : ICatalogueQuery
{
    private static readonly IReadOnlyDictionary<string, CatalogueParameterRule> EmptyParameters =
        new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public string Key => "open_receivables";

    /// <inheritdoc/>
    public string Module => "invoicing";

    /// <inheritdoc/>
    public string Description => "Total still due from customers, by currency";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "crediti aperti",
        "crediti verso clienti",
        "ci devono i clienti",
        "da incassare",
        "open receivables",
        "customers owe",
        "offene forderungen",
        "créances ouvertes",
    ];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters => EmptyParameters;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken)
    {
        var query = invoices.Query()
            .Where(i => i.TenantId == tenantId
                && i.PaymentStatus != InvoiceStatuses.Paid
                && i.InvoiceType != InvoiceTypes.Proforma
                && i.InvoiceType != InvoiceTypes.CreditNote)
            .Select(i => new { i.Currency, i.TotalGross, i.TotalPaid });

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows
                .GroupBy(r => r.Currency, StringComparer.Ordinal)
                .OrderBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["currency"] = g.Key,
                    ["invoices"] = g.Count(),
                    ["open_amount"] = g.Sum(r => r.TotalGross - r.TotalPaid),
                }),
        ];
    }
}
