// <copyright file="LedgerChartAccountLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Looks the account up in the chart of accounts of the active tenant.
/// </summary>
/// <param name="accounts">The ledger accounts.</param>
public sealed class LedgerChartAccountLookup(IRepository<LedgerAccount> accounts) : IChartAccountLookup
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid accountId, CancellationToken cancellationToken) =>
        accounts.AnyAsync(a => a.Id == accountId, cancellationToken);
}
