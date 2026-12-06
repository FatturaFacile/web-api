// <copyright file="PurchaseOrderLineStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Reads and writes the lines of a purchase order and computes the document totals from them.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class PurchaseOrderLineStore(IRepository<PurchaseOrderItem> items, ITenantProvider tenants)
{
    /// <summary>
    /// Lists the lines of an order in the order they were written.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<PurchaseOrderItem>> ListAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(i => i.Position).ThenBy(i => i.Id)];
    }

    /// <summary>
    /// Writes the lines of an order (replacing the stored ones when asked) and stores the computed totals on the order.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="inputs">The validated request lines.</param>
    /// <param name="replace">Whether the stored lines are removed first.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals stored on the order.</returns>
    public Task<DocumentTotals> WriteAsync(PurchaseOrder order, IReadOnlyList<PurchaseOrderLineInput> inputs, bool replace, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(inputs);
        return WriteCoreAsync(order, inputs, replace, cancellationToken);
    }

    private static PricedLine ToPricedLine(PurchaseOrderLineInput input) =>
        new(input.Quantity!.Value, input.UnitPrice!.Value, input.TaxRate!.Value, DiscountPercentage: 0m);

    private async Task<DocumentTotals> WriteCoreAsync(PurchaseOrder order, IReadOnlyList<PurchaseOrderLineInput> inputs, bool replace, CancellationToken cancellationToken)
    {
        if (replace)
        {
            foreach (var stale in await items.ListAsync(i => i.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false))
            {
                items.Remove(stale);
            }
        }

        var priced = inputs.Select(ToPricedLine).ToList();
        var lineNets = DocumentTotalsCalculator.LineNets(priced);
        var totals = DocumentTotalsCalculator.Calculate(priced);
        var tenant = order.TenantId ?? tenants.TenantId;
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var item = new PurchaseOrderItem(order.Id, input.Description!, input.Quantity!.Value, input.UnitPrice!.Value, input.TaxRate!.Value);
            item.AssignTenant(tenant);
            item.SetProduct(input.ProductId);
            item.SetLineTotal(lineNets[index]);
            item.SetPosition(index);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }

        order.SetTotals(totals.TotalNet, totals.TotalTax, totals.TotalGross);
        return totals;
    }
}
