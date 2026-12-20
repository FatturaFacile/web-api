// <copyright file="InvoicesAwaitingApprovalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: supplier invoices awaiting approval, grouped by approval status and currency.
/// </summary>
/// <param name="passiveInvoices">The passive invoice repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class InvoicesAwaitingApprovalQuery(IRepository<PassiveInvoice> passiveInvoices, IQueryExecutor executor) : ICatalogueQuery
{
    private static readonly IReadOnlyDictionary<string, CatalogueParameterRule> EmptyParameters =
        new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public string Key => "invoices_awaiting_approval";

    /// <inheritdoc/>
    public string Module => "treasury";

    /// <inheritdoc/>
    public string Description => "Supplier invoices waiting for approval, by state";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "da approvare",
        "in approvazione",
        "awaiting approval",
        "pending approval",
        "zur freigabe",
        "en attente d'approbation",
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
                && (p.ApprovalStatus == PassiveInvoiceStatuses.ApprovalPending
                    || p.ApprovalStatus == PassiveInvoiceStatuses.ApprovalInApproval))
            .Select(p => new { p.ApprovalStatus, p.Currency, p.TotalAmount });

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows
                .GroupBy(r => new { r.ApprovalStatus, r.Currency })
                .OrderBy(g => g.Key.ApprovalStatus, StringComparer.Ordinal)
                .ThenBy(g => g.Key.Currency, StringComparer.Ordinal)
                .Select(g => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["approval_status"] = g.Key.ApprovalStatus,
                    ["currency"] = g.Key.Currency,
                    ["invoices"] = g.Count(),
                    ["amount"] = g.Sum(r => r.TotalAmount),
                }),
        ];
    }
}
