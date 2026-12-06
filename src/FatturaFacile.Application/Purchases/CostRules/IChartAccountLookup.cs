// <copyright file="IChartAccountLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Answers whether an account of the chart of accounts exists for the active tenant (Laravel
/// "Rule::exists('chart_of_accounts')" scoped to the tenant). The chart of accounts belongs to the general ledger slice,
/// which is not ported yet: the infrastructure registers a stand-in until it is.
/// </summary>
public interface IChartAccountLookup
{
    /// <summary>
    /// Determines whether an account exists.
    /// </summary>
    /// <param name="accountId">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the account exists for the active tenant (or is a global one).</returns>
    public Task<bool> ExistsAsync(Guid accountId, CancellationToken cancellationToken);
}
