// <copyright file="DocumentFlowResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// Finds every document that belongs to the flow of one document: upstream (requisition and request for quotation) and downstream
/// (orders, invoices and the other orders the same invoices settle), as Laravel "DocumentFlowService" does.
/// </summary>
/// <param name="requisitions">The purchase requisitions.</param>
/// <param name="rfqs">The requests for quotation.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="returns">The purchase returns.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="runs">The matching runs.</param>
public sealed class DocumentFlowResolver(
    IRepository<PurchaseRequisition> requisitions,
    IRepository<Rfq> rfqs,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReturn> returns,
    IRepository<PassiveInvoice> invoices,
    IRepository<InvoiceMatchingRun> runs)
{
    private const int ExpansionPasses = 2;

    /// <summary>
    /// Resolves the documents of the flow of a document.
    /// </summary>
    /// <param name="type">The type of the document (see <see cref="DocumentFlowTypes.Entry"/>).</param>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents of the flow.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The document does not exist.</exception>
    public Task<DocumentFlowScope> ResolveAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        return ResolveCoreAsync(type, id, cancellationToken);
    }

    private static List<Guid> Merge(IEnumerable<Guid> left, IEnumerable<Guid?> right) => [.. left.Concat(right.OfType<Guid>()).Distinct()];

    private static void Dedupe(List<Guid> ids)
    {
        var unique = ids.Distinct().ToList();
        ids.Clear();
        ids.AddRange(unique);
    }

    private async Task<DocumentFlowScope> ResolveCoreAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        var scope = await StartAsync(type, id, cancellationToken).ConfigureAwait(false);
        var (requisitionIds, rfqIds, orderIds, invoiceIds) = (scope.Requisitions.ToList(), scope.Rfqs.ToList(), scope.Orders.ToList(), scope.Invoices.ToList());
        if (requisitionIds.Count == 0 && rfqIds.Count == 0 && orderIds.Count == 0)
        {
            throw ProcurementErrors.DocumentFlowMissing();
        }

        for (var pass = 0; pass < ExpansionPasses; pass++)
        {
            await ExpandAsync(requisitionIds, rfqIds, orderIds, cancellationToken).ConfigureAwait(false);
        }

        if (orderIds.Count > 0)
        {
            var ids = orderIds;
            var matched = (await runs.ListAsync(r => r.PurchaseOrderId != null && ids.Contains(r.PurchaseOrderId.Value), cancellationToken).ConfigureAwait(false)).Select(r => (Guid?)r.PassiveInvoiceId);
            var direct = (await invoices.ListAsync(i => i.PurchaseOrderId != null && ids.Contains(i.PurchaseOrderId.Value), cancellationToken).ConfigureAwait(false)).Select(i => (Guid?)i.Id);
            invoiceIds = Merge(invoiceIds, matched.Concat(direct));
            if (invoiceIds.Count > 0)
            {
                var found = invoiceIds;
                var settled = await runs.ListAsync(r => found.Contains(r.PassiveInvoiceId), cancellationToken).ConfigureAwait(false);
                orderIds = Merge(orderIds, settled.Select(r => r.PurchaseOrderId));
            }
        }

        return new DocumentFlowScope(requisitionIds, rfqIds, orderIds, invoiceIds);
    }

    private async Task<DocumentFlowScope> StartAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        List<Guid> requisitionIds = [];
        List<Guid> rfqIds = [];
        List<Guid> orderIds = [];
        List<Guid> invoiceIds = [];
        switch (type)
        {
            case DocumentFlowTypes.Requisition:
                requisitionIds = await requisitions.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false) ? [id] : [];
                break;
            case DocumentFlowTypes.Rfq:
                rfqIds = await rfqs.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false) ? [id] : [];
                break;
            case DocumentFlowTypes.PurchaseOrder:
                orderIds = await orders.AnyAsync(o => o.Id == id, cancellationToken).ConfigureAwait(false) ? [id] : [];
                break;
            case DocumentFlowTypes.GoodsReceipt:
                orderIds = Merge([], (await receipts.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).Select(r => (Guid?)r.PurchaseOrderId));
                break;
            case DocumentFlowTypes.PurchaseReturn:
                orderIds = Merge([], (await returns.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).Select(r => (Guid?)r.PurchaseOrderId));
                break;
            default:
                var invoice = (await invoices.ListAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
                if (invoice is not null)
                {
                    invoiceIds = [id];
                    var matched = await runs.ListAsync(r => r.PassiveInvoiceId == id, cancellationToken).ConfigureAwait(false);
                    var credited = await returns.ListAsync(r => r.CreditNotePassiveInvoiceId == id, cancellationToken).ConfigureAwait(false);
                    orderIds = Merge(
                        [],
                        new Guid?[] { invoice.PurchaseOrderId }.Concat(matched.Select(r => r.PurchaseOrderId)).Concat(credited.Select(r => (Guid?)r.PurchaseOrderId)));
                }

                break;
        }

        return new DocumentFlowScope(requisitionIds, rfqIds, orderIds, invoiceIds);
    }

    private async Task ExpandAsync(List<Guid> requisitionIds, List<Guid> rfqIds, List<Guid> orderIds, CancellationToken cancellationToken)
    {
        if (orderIds.Count > 0)
        {
            var ids = orderIds.ToList();
            var rows = await orders.ListAsync(o => ids.Contains(o.Id), cancellationToken).ConfigureAwait(false);
            requisitionIds.AddRange(rows.Select(o => o.PurchaseRequisitionId).OfType<Guid>());
            rfqIds.AddRange(rows.Select(o => o.RfqId).OfType<Guid>());
        }

        if (rfqIds.Count > 0)
        {
            var ids = rfqIds.Distinct().ToList();
            var rows = await rfqs.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false);
            requisitionIds.AddRange(rows.Select(r => r.PurchaseRequisitionId).OfType<Guid>());
            orderIds.AddRange(rows.Select(r => r.PurchaseOrderId).OfType<Guid>());
        }

        if (requisitionIds.Count > 0)
        {
            var ids = requisitionIds.Distinct().ToList();
            rfqIds.AddRange((await rfqs.ListAsync(r => r.PurchaseRequisitionId != null && ids.Contains(r.PurchaseRequisitionId.Value), cancellationToken).ConfigureAwait(false)).Select(r => r.Id));
            orderIds.AddRange((await orders.ListAsync(o => o.PurchaseRequisitionId != null && ids.Contains(o.PurchaseRequisitionId.Value), cancellationToken).ConfigureAwait(false)).Select(o => o.Id));
        }

        if (rfqIds.Count > 0)
        {
            var ids = rfqIds.Distinct().ToList();
            orderIds.AddRange((await orders.ListAsync(o => o.RfqId != null && ids.Contains(o.RfqId.Value), cancellationToken).ConfigureAwait(false)).Select(o => o.Id));
        }

        Dedupe(requisitionIds);
        Dedupe(rfqIds);
        Dedupe(orderIds);
    }
}
