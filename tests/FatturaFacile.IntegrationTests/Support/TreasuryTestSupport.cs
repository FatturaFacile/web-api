// <copyright file="TreasuryTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers of the treasury tests: ledger accounts and balance snapshots seeded straight into the database.
/// </summary>
public static class TreasuryTestSupport
{
    /// <summary>
    /// Adds a ledger account to a tenant.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="code">The account code.</param>
    /// <param name="type">The account type.</param>
    /// <returns>The identifier of the account.</returns>
    public static Task<Guid> AddLedgerAccountAsync(this ApiFactory factory, Guid tenantId, string code, string type)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var debitSide = string.Equals(type, "asset", StringComparison.Ordinal) || string.Equals(type, "expense", StringComparison.Ordinal);
            var account = new LedgerAccount(code, "Account " + code, type, debitSide ? NormalBalances.Debit : NormalBalances.Credit);
            account.AssignTenant(tenantId);
            _ = ctx.Set<LedgerAccount>().Add(account);
            _ = await ctx.SaveChangesAsync();
            return account.Id;
        });
    }

    /// <summary>
    /// Adds the balance the bank reported for a day.
    /// </summary>
    /// <param name="factory">The API host.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="date">The day.</param>
    /// <param name="ledgerBalance">The booked balance.</param>
    /// <returns>The identifier of the snapshot.</returns>
    public static Task<Guid> AddBalanceSnapshotAsync(this ApiFactory factory, Guid tenantId, Guid bankAccountId, DateOnly date, decimal ledgerBalance)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var snapshot = new BankAccountBalance(bankAccountId, date, ledgerBalance, ledgerBalance);
            snapshot.AssignTenant(tenantId);
            _ = ctx.Set<BankAccountBalance>().Add(snapshot);
            _ = await ctx.SaveChangesAsync();
            return snapshot.Id;
        });
    }
}
