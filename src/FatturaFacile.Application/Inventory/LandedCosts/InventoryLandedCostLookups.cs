// <copyright file="InventoryLandedCostLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The checks of a landed cost body that read the database: the receipts and the purchase orders must exist in the tenant.
/// </summary>
/// <param name="receipts">The purchase receipts.</param>
/// <param name="orders">The purchase orders.</param>
public sealed class InventoryLandedCostLookups(IRepository<PurchaseReceipt> receipts, IRepository<PurchaseOrder> orders)
{
    /// <summary>
    /// Checks that the receipts and the purchase orders exist.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, IInventoryLandedCostBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, cancellationToken);
    }

    private static IReadOnlyList<(int Index, Guid Id)> Parse(IReadOnlyList<string>? ids) =>
        ids is null
            ? []
            : [.. ids.Select((raw, index) => (Index: index, Parsed: Guid.TryParse(raw, out var id), Id: id)).Where(x => x.Parsed).Select(x => (x.Index, x.Id))];

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, IInventoryLandedCostBody body, CancellationToken cancellationToken)
    {
        var receiptIds = Parse(body.ReceiptIds.Value);
        if (receiptIds.Count > 0)
        {
            var keys = receiptIds.Select(r => r.Id).Distinct().ToArray();
            var found = (await receipts.ListAsync(r => keys.Contains(r.Id), cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToHashSet();
            foreach (var (index, _) in receiptIds.Where(r => !found.Contains(r.Id)))
            {
                ContractRules.Add(failures, "receipt_ids." + index.ToString(CultureInfo.InvariantCulture), "The selected receipt ids." + index.ToString(CultureInfo.InvariantCulture) + " is invalid.");
            }
        }

        var orderIds = Parse(body.PurchaseOrderIds.Value);
        if (orderIds.Count > 0)
        {
            var keys = orderIds.Select(r => r.Id).Distinct().ToArray();
            var found = (await orders.ListAsync(o => keys.Contains(o.Id), cancellationToken).ConfigureAwait(false)).Select(o => o.Id).ToHashSet();
            foreach (var (index, _) in orderIds.Where(o => !found.Contains(o.Id)))
            {
                ContractRules.Add(failures, "purchase_order_ids." + index.ToString(CultureInfo.InvariantCulture), "The selected purchase order ids." + index.ToString(CultureInfo.InvariantCulture) + " is invalid.");
            }
        }
    }
}
