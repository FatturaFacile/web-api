// <copyright file="InventoryClosingAccounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// Finds, or creates, the ledger accounts of an inventory closing journal (the legacy "InventoryClosingAccounts"): the inventory, gain
/// and loss accounts named by the counting policy of the tenant (or its defaults).
/// </summary>
/// <param name="policies">The counting policies.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InventoryClosingAccounts(IRepository<InventoryCountPolicy> policies, IRepository<LedgerAccount> accounts, IUnitOfWork unitOfWork)
{
    private const string InventoryName = "Inventory";
    private const string GainName = "Inventory valuation gain";
    private const string LossName = "Inventory valuation loss";

    /// <summary>
    /// Ensures the accounts exist.
    /// </summary>
    /// <param name="companyId">The company of the closing, if scoped.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    public Task<InventoryClosingAccountSet> EnsureAsync(Guid? companyId, CancellationToken cancellationToken) =>
        EnsureCoreAsync(companyId, cancellationToken);

    private async Task<InventoryClosingAccountSet> EnsureCoreAsync(Guid? companyId, CancellationToken cancellationToken)
    {
        var policy = (await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var inventory = await FindOrCreateAsync(policy?.InventoryAccountCode ?? InventoryCountPolicy.DefaultInventoryAccount, InventoryName, LedgerAccountTypes.Asset, NormalBalances.Debit, companyId, cancellationToken).ConfigureAwait(false);
        var gain = await FindOrCreateAsync(policy?.GainAccountCode ?? InventoryCountPolicy.DefaultGainAccount, GainName, LedgerAccountTypes.Revenue, NormalBalances.Credit, companyId, cancellationToken).ConfigureAwait(false);
        var loss = await FindOrCreateAsync(policy?.LossAccountCode ?? InventoryCountPolicy.DefaultLossAccount, LossName, LedgerAccountTypes.Expense, NormalBalances.Debit, companyId, cancellationToken).ConfigureAwait(false);
        return new InventoryClosingAccountSet(inventory, gain, loss);
    }

    private async Task<Guid> FindOrCreateAsync(string code, string name, string type, string normalBalance, Guid? companyId, CancellationToken cancellationToken)
    {
        var found = await accounts.ListAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false);
        if (found.Count > 0)
        {
            return found[0].Id;
        }

        var account = new LedgerAccount(code, name, type, normalBalance);
        account.SetAccountClass(type);
        account.AssignCompany(companyId);
        await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return account.Id;
    }
}
