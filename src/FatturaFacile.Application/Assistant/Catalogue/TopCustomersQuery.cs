// <copyright file="TopCustomersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: customers with the highest invoiced amount in a given year.
/// </summary>
/// <param name="invoices">The sales invoice repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The date/time provider.</param>
public sealed class TopCustomersQuery(
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    IQueryExecutor executor,
    IDateTimeProvider clock) : ICatalogueQuery
{
    /// <inheritdoc/>
    public string Key => "top_customers";

    /// <inheritdoc/>
    public string Module => "invoicing";

    /// <inheritdoc/>
    public string Description => "Customers with the highest invoiced amount in a year";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "migliori clienti",
        "clienti principali",
        "top clienti",
        "top customers",
        "best customers",
        "beste kunden",
        "meilleurs clients",
    ];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters => new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal)
    {
        ["year"] = new(2000, 2100, clock.UtcNow.Year),
        ["limit"] = new(1, 50, 10),
    };

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken)
    {
        var year = parameters.GetValueOrDefault("year", clock.UtcNow.Year);
        var limit = parameters.GetValueOrDefault("limit", 10);
        var from = new DateOnly(year, 1, 1);
        var to = new DateOnly(year, 12, 31);

        var invoiceQuery = invoices.Query()
            .Where(i => i.TenantId == tenantId)
            .Where(i => i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote)
            .Where(i => i.Date >= from && i.Date <= to)
            .Select(i => new { i.ContactId, i.Currency, i.TotalGross });

        var invoiceRows = await executor.ToListAsync(invoiceQuery, cancellationToken).ConfigureAwait(false);
        if (invoiceRows.Count == 0)
        {
            return [];
        }

        var contactIds = invoiceRows.Select(r => r.ContactId).Distinct().ToList();
        var contactRows = await executor.ToListAsync(
            contacts.Query()
                .Where(c => c.TenantId == tenantId && contactIds.Contains(c.Id))
                .Select(c => new { c.Id, c.CompanyName }),
            cancellationToken).ConfigureAwait(false);
        var names = contactRows.ToDictionary(c => c.Id, c => c.CompanyName);

        return
        [
            .. invoiceRows
                .Where(r => names.ContainsKey(r.ContactId))
                .GroupBy(r => new { Customer = names[r.ContactId], r.Currency })
                .Select(g => new
                {
                    g.Key.Customer,
                    g.Key.Currency,
                    Invoiced = g.Sum(r => r.TotalGross),
                })
                .OrderByDescending(x => x.Invoiced)
                .Take(limit)
                .Select(x => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["customer"] = x.Customer,
                    ["currency"] = x.Currency,
                    ["invoiced"] = x.Invoiced,
                }),
        ];
    }
}
