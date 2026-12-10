// <copyright file="ClmConsumedValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.Links;

/// <summary>
/// Recalculates the consumed value of a contract from its linked records (Laravel "refreshConsumedContractValue"): the
/// vendor bills, blanket orders and subscriptions count, the accruals do not.
/// </summary>
/// <param name="links">The linked records.</param>
public sealed class ClmConsumedValue(IRepository<ClmLinkedRecord> links)
{
    private static readonly string[] CountedModules = [ClmLinkedModules.VendorBill, ClmLinkedModules.BlanketPurchaseOrder, ClmLinkedModules.Subscription];

    /// <summary>Stores the consumed value on the contract; the caller saves it.</summary>
    /// <param name="contract">The tracked contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the value is set.</returns>
    public Task RefreshAsync(ClmContractAgreement contract, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return RefreshCoreAsync(contract, cancellationToken);
    }

    private async Task RefreshCoreAsync(ClmContractAgreement contract, CancellationToken cancellationToken)
    {
        var rows = await links.ListAsync(l => l.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        contract.SetConsumedValue(rows.Where(l => CountedModules.Contains(l.ModuleCode, StringComparer.Ordinal)).Sum(l => l.ConsumedAmount));
    }
}
