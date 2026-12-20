// <copyright file="CashPositionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// Catalogue query: balance of active bank accounts grouped by currency.
/// </summary>
/// <param name="bankAccounts">The bank account repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class CashPositionQuery(IRepository<BankAccount> bankAccounts, IQueryExecutor executor) : ICatalogueQuery
{
    private static readonly IReadOnlyDictionary<string, CatalogueParameterRule> EmptyParameters =
        new Dictionary<string, CatalogueParameterRule>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public string Key => "cash_position";

    /// <inheritdoc/>
    public string Module => "treasury";

    /// <inheritdoc/>
    public string Description => "Balance of the active bank accounts, by currency";

    /// <inheritdoc/>
    public IReadOnlyList<string> Keywords { get; } =
    [
        "liquidità",
        "liquidita",
        "saldo banca",
        "saldi bancari",
        "quanti soldi",
        "cash position",
        "bank balance",
        "kontostand",
        "trésorerie",
    ];

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters => EmptyParameters;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken)
    {
        var query = bankAccounts.Query()
            .Where(b => b.TenantId == tenantId && b.IsActive)
            .Select(b => new { b.Currency, b.CurrentBalance });

        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);

        return
        [
            .. rows
                .GroupBy(r => r.Currency, StringComparer.Ordinal)
                .OrderBy(g => g.Key, StringComparer.Ordinal)
                .Select(g => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["currency"] = g.Key,
                    ["accounts"] = g.Count(),
                    ["balance"] = g.Sum(r => r.CurrentBalance),
                }),
        ];
    }
}
