// <copyright file="DssReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Compares the balance per account of the ledger with that of the analytical facts.</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="master">The master data.</param>
public sealed class DssReconciler(DssLedgerReader ledger, DssMasterData master)
{
    private const decimal Tolerance = 0.005m;

    /// <summary>Reconciles the whole history.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<DssReconciliationDto> ReconcileAsync(CancellationToken cancellationToken)
    {
        var directory = await master.DirectoryAsync(cancellationToken).ConfigureAwait(false);
        var balances = await ledger.AccountBalancesAsync(cancellationToken).ConfigureAwait(false);
        var facts = await ledger.FactsAsync(DateOnly.MaxValue, directory.TenantCurrency, directory, new DssFxRates([]), cancellationToken).ConfigureAwait(false);
        var mart = facts.GroupBy(f => f.AccountId).ToDictionary(g => g.Key, g => g.Sum(f => f.AmountFunctional));
        var mismatches = balances.Keys.Union(mart.Keys)
            .Select(id => new DssMismatchDto(id, Round(balances.GetValueOrDefault(id)), Round(mart.GetValueOrDefault(id)), Round(balances.GetValueOrDefault(id) - mart.GetValueOrDefault(id))))
            .Where(m => Math.Abs(m.Variance) > Tolerance)
            .OrderBy(m => m.AccountId)
            .ToList();

        return new DssReconciliationDto(Round(mismatches.Sum(m => Math.Abs(m.Variance))), balances.Count, mismatches, 0m);
    }

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
