// <copyright file="SalesOrderLineStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Reads and writes the lines of a sales order and computes the document totals from them.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class SalesOrderLineStore(IRepository<SalesOrderItem> items, ITenantProvider tenants)
{
    /// <summary>
    /// Lists the lines of an order in the order they were written.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<SalesOrderItem>> ListAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.SalesOrderId == orderId, cancellationToken).ConfigureAwait(false);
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
    public Task<DocumentTotals> WriteAsync(SalesOrder order, IReadOnlyList<SalesOrderLineInput> inputs, bool replace, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(inputs);
        return WriteCoreAsync(order, inputs, replace, cancellationToken);
    }

    private static PricedLine ToPricedLine(SalesOrderLineInput input) =>
        new(input.Quantity!.Value, input.UnitPrice!.Value, input.TaxRate!.Value, input.DiscountPercentage ?? 0m);

    private static SalesOrderItem Build(Guid orderId, Guid? tenant, SalesOrderLineInput input, decimal lineNet)
    {
        var item = new SalesOrderItem(orderId, input.Description!, input.Quantity!.Value, input.UnitPrice!.Value, input.TaxRate!.Value);
        item.AssignTenant(tenant);
        item.SetProduct(input.ProductId);
        item.SetAmounts(input.DiscountPercentage ?? 0m, lineNet);
        item.SetCostPrice(input.CostPrice ?? 0m);
        item.SetUom(input.Uom);
        item.SetNotes(input.Notes);
        item.LinkBlanketLine(input.BlanketAgreementLineId);
        return item;
    }

    private async Task<DocumentTotals> WriteCoreAsync(SalesOrder order, IReadOnlyList<SalesOrderLineInput> inputs, bool replace, CancellationToken cancellationToken)
    {
        if (replace)
        {
            foreach (var stale in await items.ListAsync(i => i.SalesOrderId == order.Id, cancellationToken).ConfigureAwait(false))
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
            var item = Build(order.Id, tenant, inputs[index], lineNets[index]);
            item.SetPosition(index);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }

        order.SetTotals(totals.Subtotal, totals.DiscountTotal, totals.TotalNet, totals.TotalTax, totals.TotalGross);
        return totals;
    }
}
