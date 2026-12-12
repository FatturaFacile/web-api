// <copyright file="RmaReturnedQuantities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.RmaEngine;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// What other returns already took back of a source line (Laravel "RmaService::alreadyReturned"): the quantity requested while a
/// return is requested or approved, the quantity received once it arrived, plus the sales returns of the sales module on the same
/// invoice line and the returns of the RMA engine on the same invoice or sales order line.
/// </summary>
/// <param name="rmas">The return authorisations.</param>
/// <param name="rmaLines">The lines of the return authorisations.</param>
/// <param name="salesReturns">The sales returns.</param>
/// <param name="salesReturnItems">The lines of the sales returns.</param>
/// <param name="engineRmas">The RMA authorisations of the RMA engine.</param>
/// <param name="engineLines">The lines of the RMA authorisations of the RMA engine.</param>
public sealed class RmaReturnedQuantities(
    IRepository<Rma> rmas,
    IRepository<RmaLine> rmaLines,
    IRepository<SalesReturn> salesReturns,
    IRepository<SalesReturnItem> salesReturnItems,
    IRepository<RmaAuthorization> engineRmas,
    IRepository<RmaAuthorizationLine> engineLines)
{
    /// <summary>
    /// Sums the quantity of a source line that other returns took back.
    /// </summary>
    /// <param name="invoiceItemId">The invoice line, when the source is an invoice.</param>
    /// <param name="salesOrderItemId">The sales order line, when the source is a sales order.</param>
    /// <param name="exceptRmaId">The return being changed, which does not count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity already returned.</returns>
    public Task<decimal> OfAsync(Guid? invoiceItemId, Guid? salesOrderItemId, Guid? exceptRmaId, CancellationToken cancellationToken) =>
        OfCoreAsync(invoiceItemId, salesOrderItemId, exceptRmaId, cancellationToken);

    private async Task<decimal> OfCoreAsync(Guid? invoiceItemId, Guid? salesOrderItemId, Guid? exceptRmaId, CancellationToken cancellationToken)
    {
        var sourced = invoiceItemId is { } invoiceItem
            ? await rmaLines.ListAsync(l => l.InvoiceItemId == invoiceItem, cancellationToken).ConfigureAwait(false)
            : await rmaLines.ListAsync(l => l.SalesOrderItemId == salesOrderItemId, cancellationToken).ConfigureAwait(false);
        var lines = sourced.Where(l => l.RmaId != exceptRmaId).ToList();
        var total = 0m;
        if (lines.Count > 0)
        {
            var ids = lines.Select(l => l.RmaId).Distinct().ToList();
            string[] counting = [.. RmaStatuses.Counting];
            var owners = (await rmas.ListAsync(r => ids.Contains(r.Id) && counting.Contains(r.Status), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
            foreach (var line in lines.Where(l => owners.ContainsKey(l.RmaId)))
            {
                var status = owners[line.RmaId].Status;
                total += string.Equals(status, RmaStatuses.Requested, StringComparison.Ordinal) || string.Equals(status, RmaStatuses.Approved, StringComparison.Ordinal)
                    ? line.Quantity
                    : line.QuantityReceived;
            }
        }

        return total
            + await SalesReturnedAsync(invoiceItemId, cancellationToken).ConfigureAwait(false)
            + await EngineReturnedAsync(invoiceItemId, salesOrderItemId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> EngineReturnedAsync(Guid? invoiceItemId, Guid? salesOrderItemId, CancellationToken cancellationToken)
    {
        var sourced = invoiceItemId is { } invoiceItem
            ? await engineLines.ListAsync(l => l.OriginalInvoiceLineId == invoiceItem, cancellationToken).ConfigureAwait(false)
            : await engineLines.ListAsync(l => l.OriginalOrderLineId == salesOrderItemId, cancellationToken).ConfigureAwait(false);
        if (sourced.Count == 0)
        {
            return 0m;
        }

        var ids = sourced.Select(l => l.RmaId).Distinct().ToList();
        var owners = (await engineRmas.ListAsync(r => ids.Contains(r.Id) && r.Status != RmaEngineStatuses.Rejected, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        return sourced.Where(l => owners.ContainsKey(l.RmaId)).Sum(l => owners[l.RmaId].Status switch
        {
            RmaEngineStatuses.Requested => l.RequestedQty,
            RmaEngineStatuses.Approved or RmaEngineStatuses.InTransit => l.ApprovedQty,
            _ => l.ReceivedQty,
        });
    }

    private async Task<decimal> SalesReturnedAsync(Guid? invoiceItemId, CancellationToken cancellationToken)
    {
        if (invoiceItemId is not { } itemId)
        {
            return 0m;
        }

        var items = await salesReturnItems.ListAsync(i => i.InvoiceItemId == itemId, cancellationToken).ConfigureAwait(false);
        if (items.Count == 0)
        {
            return 0m;
        }

        var ids = items.Select(i => i.SalesReturnId).Distinct().ToList();
        string[] active = [.. SalesReturnStatus.Active];
        var counted = (await salesReturns.ListAsync(r => ids.Contains(r.Id) && active.Contains(r.Status), cancellationToken).ConfigureAwait(false)).Select(r => r.Id).ToHashSet();
        return items.Where(i => counted.Contains(i.SalesReturnId)).Sum(i => i.Quantity);
    }
}
