// <copyright file="OpenPayablesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: open supplier payables grouped by currency.
/// </summary>
/// <param name="passiveInvoices">The passive invoice repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class OpenPayablesQuery(IRepository<PassiveInvoice> passiveInvoices, IQueryExecutor executor) : ICatalogueQuery
{
    private static readonly IReadOnlyDictionary<string, CatalogueParameterRule> EmptyParameters =
        new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public string Key => "open_payables";

    /// <inheritdoc/>
    public string Module => "treasury";

    /// <inheritdoc/>
    public string Description => "Total still due to suppliers, by currency";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "debiti verso fornitori",
        "dobbiamo ai fornitori",
        "da pagare",
        "fatture fornitori aperte",
        "open payables",
        "owe suppliers",
        "offene verbindlichkeiten",
        "dettes fournisseurs",
    ];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters => EmptyParameters;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken)
    {
        var query = passiveInvoices.Query()
            .Where(p => p.TenantId == tenantId
                && p.PaymentStatus != PassiveInvoiceStatuses.Paid
                && p.DocumentType != PassiveInvoiceStatuses.CreditNoteDocumentType)
            .Select(p => new { p.Currency, p.TotalAmount, p.TotalPaid });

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
                    ["open_amount"] = g.Sum(r => r.TotalAmount - r.TotalPaid),
                }),
        ];
    }
}
