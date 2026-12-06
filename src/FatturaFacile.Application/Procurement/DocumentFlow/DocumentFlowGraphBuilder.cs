// <copyright file="DocumentFlowGraphBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// Turns the documents of a flow into nodes and edges (Laravel "DocumentFlowService::flow").
/// </summary>
/// <param name="requisitions">The purchase requisitions.</param>
/// <param name="rfqs">The requests for quotation.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="contracts">The supplier contracts.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="returns">The purchase returns.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="runs">The matching runs.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The builder reads eight document tables; a repository per table keeps each query explicit.")]
public sealed class DocumentFlowGraphBuilder(
    IRepository<PurchaseRequisition> requisitions,
    IRepository<Rfq> rfqs,
    IRepository<PurchaseOrder> orders,
    IRepository<SupplierContract> contracts,
    IRepository<PurchaseReceipt> receipts,
    IRepository<PurchaseReturn> returns,
    IRepository<PassiveInvoice> invoices,
    IRepository<InvoiceMatchingRun> runs)
{
    /// <summary>
    /// Builds the graph of a flow.
    /// </summary>
    /// <param name="type">The type of the document the flow was asked for.</param>
    /// <param name="anchor">The document the flow was asked for.</param>
    /// <param name="scope">The documents of the flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nodes, the edges and the orders.</returns>
    public Task<DocumentFlowGraph> BuildAsync(string type, Guid anchor, DocumentFlowScope scope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(scope);
        return BuildCoreAsync(type, anchor, scope, cancellationToken);
    }

    private static string? FormatDay(DateOnly? value) => value?.ToString(ProcurementInputs.DayFormat, CultureInfo.InvariantCulture);

    private static string? FormatDay(DateTime? moment) => moment?.ToString(ProcurementInputs.DayFormat, CultureInfo.InvariantCulture);

    private static string Key(string type, Guid id) => type + ":" + id.ToString();

    private async Task<DocumentFlowGraph> BuildCoreAsync(string type, Guid anchor, DocumentFlowScope scope, CancellationToken cancellationToken)
    {
        var requisitionIds = scope.Requisitions;
        var rfqIds = scope.Rfqs;
        var orderIds = scope.Orders;
        var requisitionRows = requisitionIds.Count == 0 ? [] : await requisitions.ListAsync(r => requisitionIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var rfqRows = rfqIds.Count == 0 ? [] : await rfqs.ListAsync(r => rfqIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var orderRows = orderIds.Count == 0 ? [] : await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false);
        var contractIds = orderRows.Select(o => o.SupplierContractId).OfType<Guid>().Distinct().ToList();
        var contractRows = contractIds.Count == 0 ? [] : await contracts.ListAsync(c => contractIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var receiptRows = orderIds.Count == 0 ? [] : await receipts.ListAsync(r => orderIds.Contains(r.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var returnRows = orderIds.Count == 0 ? [] : await returns.ListAsync(r => orderIds.Contains(r.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var invoiceIds = scope.Invoices.Concat(returnRows.Select(r => r.CreditNotePassiveInvoiceId).OfType<Guid>()).Distinct().ToList();
        var invoiceRows = invoiceIds.Count == 0 ? [] : await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var runRows = invoiceIds.Count == 0 ? [] : await runs.ListAsync(r => invoiceIds.Contains(r.PassiveInvoiceId), cancellationToken).ConfigureAwait(false);

        var nodes = new Dictionary<string, DocumentFlowNodeDto>(StringComparer.Ordinal);
        var edges = new Dictionary<string, DocumentFlowEdgeDto>(StringComparer.Ordinal);

        string Node(string kind, Guid id, Facts facts)
        {
            var key = Key(kind, id);
            nodes[key] = new DocumentFlowNodeDto(
                key,
                kind,
                id,
                string.IsNullOrEmpty(facts.Number) ? null : facts.Number,
                string.IsNullOrEmpty(facts.Status) ? null : facts.Status,
                facts.Date,
                facts.Amount is { } value ? ProcurementDecimal.Text(value) : null,
                string.IsNullOrEmpty(facts.Currency) ? null : facts.Currency,
                facts.SupplierId,
                facts.RunId,
                string.Equals(kind, type, StringComparison.Ordinal) && id == anchor);
            return key;
        }

        void Edge(string from, string to, string relation) => edges[from + ">" + to] = new DocumentFlowEdgeDto(from, to, relation);

        foreach (var row in requisitionRows.OrderBy(r => r.RequisitionNumber, StringComparer.Ordinal))
        {
            _ = Node(DocumentFlowTypes.Requisition, row.Id, new Facts(row.RequisitionNumber, row.Status, FormatDay(row.CreatedAt), row.TotalEstimatedAmount, row.Currency, SupplierId: null));
        }

        foreach (var row in rfqRows.OrderBy(r => r.RfqNumber, StringComparer.Ordinal))
        {
            _ = Node(DocumentFlowTypes.Rfq, row.Id, new Facts(row.RfqNumber, row.Status, FormatDay(row.IssueDate), Amount: null, row.Currency, row.AwardedSupplierId));
            if (row.PurchaseRequisitionId is { } requisition && requisitionRows.Any(r => r.Id == requisition))
            {
                Edge(Key(DocumentFlowTypes.Requisition, requisition), Key(DocumentFlowTypes.Rfq, row.Id), "sourced_by");
            }
        }

        foreach (var row in contractRows.OrderBy(c => c.ContractNumber, StringComparer.Ordinal))
        {
            _ = Node(DocumentFlowTypes.FrameworkAgreement, row.Id, new Facts(row.ContractNumber, row.Status, FormatDay(row.StartsAt), Amount: null, row.Currency, row.SupplierId));
        }

        foreach (var row in orderRows.OrderBy(o => o.Date).ThenBy(o => o.OrderNumber, StringComparer.Ordinal))
        {
            var key = Node(DocumentFlowTypes.PurchaseOrder, row.Id, new Facts(row.PoNumber ?? row.OrderNumber, row.Status, FormatDay(row.Date), row.TotalAmount, row.Currency, row.SupplierId));
            if (row.RfqId is { } rfq && rfqRows.Any(r => r.Id == rfq))
            {
                Edge(Key(DocumentFlowTypes.Rfq, rfq), key, "awarded_to");
            }
            else if (row.PurchaseRequisitionId is { } requisition && requisitionRows.Any(r => r.Id == requisition))
            {
                Edge(Key(DocumentFlowTypes.Requisition, requisition), key, "converted_to");
            }

            if (row.SupplierContractId is { } contract && contractRows.Any(c => c.Id == contract))
            {
                Edge(Key(DocumentFlowTypes.FrameworkAgreement, contract), key, "called_off_by");
            }
        }

        foreach (var row in receiptRows.OrderBy(r => r.ReceivedDate).ThenBy(r => r.ReceiptNumber, StringComparer.Ordinal))
        {
            var key = Node(DocumentFlowTypes.GoodsReceipt, row.Id, new Facts(row.ReceiptNumber, row.InspectionStatus, FormatDay(row.ReceivedDate), Amount: null, Currency: null, SupplierId: null));
            Edge(Key(DocumentFlowTypes.PurchaseOrder, row.PurchaseOrderId), key, "received_by");
        }

        var current = runRows.Where(r => r.IsCurrent).GroupBy(r => r.PassiveInvoiceId).ToDictionary(g => g.Key, g => g.First());
        foreach (var row in invoiceRows.OrderBy(i => i.Date).ThenBy(i => i.InvoiceNumber, StringComparer.Ordinal))
        {
            var run = current.GetValueOrDefault(row.Id);
            var key = Node(DocumentFlowTypes.SupplierInvoice, row.Id, new Facts(row.InvoiceNumber, run?.Status ?? row.MatchStatus, FormatDay(row.Date), row.TotalAmount, row.Currency, row.SupplierId, run?.Id));
            var linked = new List<Guid>();
            if (run?.PurchaseOrderId is { } runOrder)
            {
                linked.Add(runOrder);
            }

            if (row.PurchaseOrderId is { } direct)
            {
                linked.Add(direct);
            }

            linked.AddRange(runRows.Where(r => r.PassiveInvoiceId == row.Id).Select(r => r.PurchaseOrderId).OfType<Guid>());
            foreach (var orderId in linked.Distinct().Where(id => nodes.ContainsKey(Key(DocumentFlowTypes.PurchaseOrder, id))))
            {
                Edge(Key(DocumentFlowTypes.PurchaseOrder, orderId), key, run is not null ? "matched_by" : "invoiced_by");
            }
        }

        foreach (var row in returnRows.OrderBy(r => r.ReturnDate).ThenBy(r => r.ReturnNumber, StringComparer.Ordinal))
        {
            var key = Node(DocumentFlowTypes.PurchaseReturn, row.Id, new Facts(row.ReturnNumber, row.Status, FormatDay(row.ReturnDate), row.TotalAmount, Currency: null, row.SupplierId));
            var origin = row.PurchaseReceiptId is { } receipt && nodes.ContainsKey(Key(DocumentFlowTypes.GoodsReceipt, receipt))
                ? Key(DocumentFlowTypes.GoodsReceipt, receipt)
                : Key(DocumentFlowTypes.PurchaseOrder, row.PurchaseOrderId);
            Edge(origin, key, "returned_by");
            if (row.CreditNotePassiveInvoiceId is { } credit && nodes.ContainsKey(Key(DocumentFlowTypes.SupplierInvoice, credit)))
            {
                Edge(key, Key(DocumentFlowTypes.SupplierInvoice, credit), "credited_by");
            }
        }

        return new DocumentFlowGraph([.. nodes.Values], [.. edges.Values], orderRows.OrderBy(o => o.Date).ThenBy(o => o.OrderNumber, StringComparer.Ordinal).ToList());
    }

    private sealed record Facts(string? Number, string? Status, string? Date, decimal? Amount, string? Currency, Guid? SupplierId, Guid? RunId = null);
}
