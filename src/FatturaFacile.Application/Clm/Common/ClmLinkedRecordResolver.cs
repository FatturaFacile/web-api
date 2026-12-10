// <copyright file="ClmLinkedRecordResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Reads the linked records from the tables of the modules that own them. A subscription is read but not repriced: its
/// recurring amounts follow their own indexation (see the README known gaps).
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="supplierContracts">The supplier contracts (blanket agreements).</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="bills">The vendor bills.</param>
/// <param name="accruals">The accruals.</param>
public sealed class ClmLinkedRecordResolver(
    IRepository<SbcRecurringSubscription> subscriptions,
    IRepository<SupplierContract> supplierContracts,
    IRepository<PurchaseOrder> orders,
    IRepository<PassiveInvoice> bills,
    IRepository<Accrual> accruals) : IClmLinkedRecordResolver
{
    private const string DefaultCurrency = "CHF";
    private const decimal Hundred = 100m;

    /// <inheritdoc/>
    public Task<ClmLinkedRecordSnapshot?> ResolveAsync(string moduleCode, Guid entityId, CancellationToken cancellationToken) =>
        moduleCode switch
        {
            ClmLinkedModules.Subscription => ResolveSubscriptionAsync(entityId, cancellationToken),
            ClmLinkedModules.BlanketPurchaseOrder => ResolveBlanketAsync(entityId, cancellationToken),
            ClmLinkedModules.VendorBill => ResolveBillAsync(entityId, cancellationToken),
            ClmLinkedModules.Accrual => ResolveAccrualAsync(entityId, cancellationToken),
            _ => Task.FromResult<ClmLinkedRecordSnapshot?>(null),
        };

    /// <inheritdoc/>
    public Task<int> PropagateIndexationAsync(IReadOnlyList<ClmLinkedRecord> links, decimal percentage, DateTime syncedAt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(links);
        return PropagateCoreAsync(links, percentage, syncedAt, cancellationToken);
    }

    private static string CurrencyOf(string? currency) => string.IsNullOrWhiteSpace(currency) ? DefaultCurrency : currency;

    private async Task<int> PropagateCoreAsync(IReadOnlyList<ClmLinkedRecord> links, decimal percentage, DateTime syncedAt, CancellationToken cancellationToken)
    {
        if (percentage == 0m)
        {
            return 0;
        }

        var factor = 1m + (percentage / Hundred);
        var updated = 0;
        foreach (var link in links.Where(l => l.SyncIndexation && string.Equals(l.ModuleCode, ClmLinkedModules.BlanketPurchaseOrder, StringComparison.Ordinal)))
        {
            var supplierContract = await supplierContracts.GetByIdAsync(link.LinkedEntityId, cancellationToken).ConfigureAwait(false);
            if (supplierContract is null)
            {
                continue;
            }

            var committed = Math.Max(0m, Math.Round(supplierContract.TotalCommittedAmount * factor, 2, MidpointRounding.AwayFromZero));
            supplierContract.SetAmounts(committed, supplierContract.ConsumedAmount, supplierContract.MinimumSpendAmount);
            supplierContracts.Update(supplierContract);
            link.Reprice(committed, syncedAt);
            updated++;
        }

        return updated;
    }

    private async Task<ClmLinkedRecordSnapshot?> ResolveSubscriptionAsync(Guid id, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return subscription is null
            ? null
            : new ClmLinkedRecordSnapshot("Subscription", subscription.ContractCode, subscription.ArrAmount, subscription.MrrAmount, CurrencyOf(subscription.Currency));
    }

    private async Task<ClmLinkedRecordSnapshot?> ResolveBlanketAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = await supplierContracts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (contract is not null)
        {
            return new ClmLinkedRecordSnapshot("SupplierContract", contract.ContractNumber, contract.TotalCommittedAmount, contract.ConsumedAmount, CurrencyOf(contract.Currency));
        }

        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return order is null
            ? null
            : new ClmLinkedRecordSnapshot("PurchaseOrder", order.PoNumber ?? order.OrderNumber, order.TotalAmount, order.TotalAmount, CurrencyOf(order.Currency));
    }

    private async Task<ClmLinkedRecordSnapshot?> ResolveBillAsync(Guid id, CancellationToken cancellationToken)
    {
        var bill = await bills.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return bill is null
            ? null
            : new ClmLinkedRecordSnapshot("PassiveInvoice", bill.InvoiceNumber, bill.TotalAmount, bill.TotalAmount, CurrencyOf(bill.Currency));
    }

    private async Task<ClmLinkedRecordSnapshot?> ResolveAccrualAsync(Guid id, CancellationToken cancellationToken)
    {
        var accrual = await accruals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return accrual is null
            ? null
            : new ClmLinkedRecordSnapshot("Accrual", accrual.AccrualType, accrual.TotalAmount, accrual.RecognizedAmount ?? 0m, CurrencyOf(accrual.Currency));
    }
}
