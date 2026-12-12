// <copyright file="SerialGraphBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Builds the genealogy graph of a serial number (the legacy "LotTraceabilityService@bidirectionalGraph" for a serial): the graph of its
/// lot one level up, the serial itself at the root and, downstream, the delivery note it shipped on, the invoice that billed it and the
/// customer that received it. The component links between serial numbers are not ported.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="lotGraphs">The lot graph builder.</param>
/// <param name="references">The item and supplier reader.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
public sealed class SerialGraphBuilder(
    IRepository<StockLot> lots,
    LotGraphBuilder lotGraphs,
    LotReferenceReader references,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts)
{
    private const string Downstream = "downstream";
    private const string Outbound = "outbound";

    /// <summary>
    /// Builds the graph of a serial number.
    /// </summary>
    /// <param name="serial">The serial number.</param>
    /// <param name="direction">"backward", "forward" or "both"; anything else means "both".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The graph.</returns>
    public Task<LotGraphDto> BuildAsync(StockSerialNumber serial, string? direction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(serial);
        var normalized = string.Equals(direction, LotGraphBuilder.Backward, StringComparison.Ordinal) || string.Equals(direction, LotGraphBuilder.Forward, StringComparison.Ordinal)
            ? direction!
            : LotGraphBuilder.Both;
        return BuildCoreAsync(serial, normalized, cancellationToken);
    }

    private static string SerialNodeId(Guid id) => "serial:" + id;

    private static int CountOf(IEnumerable<LotGraphNodeDto> nodes, string nodeType) =>
        nodes.Count(n => string.Equals(n.NodeType, nodeType, StringComparison.Ordinal));

    private static LotGraphDto Assemble(StockSerialNumber serial, LotGraphNodeDto root, string direction, Dictionary<string, LotGraphNodeDto> nodes, List<LotGraphEdgeDto> edges, Stopwatch watch)
    {
        var numbered = edges.Select((e, index) => e with { Id = "edge-" + index.ToString(CultureInfo.InvariantCulture) }).ToList();
        var all = nodes.Values.ToList();
        watch.Stop();
        var summary = new LotGraphSummaryDto(
            all.Count,
            numbered.Count,
            all.Count == 0 ? 0 : Math.Abs(Math.Min(0, all.Min(n => n.Level))),
            all.Count == 0 ? 0 : Math.Max(0, all.Max(n => n.Level)),
            CountOf(all, "raw_lot"),
            CountOf(all, "production_order"),
            all.Count(n => string.Equals(n.NodeType, "raw_lot", StringComparison.Ordinal) || string.Equals(n.NodeType, "finished_lot", StringComparison.Ordinal)),
            CountOf(all, "serial"),
            CountOf(all, "customer"),
            CountOf(all, "delivery_note"),
            CountOf(all, "invoice"),
            all.Count(n => n.IsQuarantined),
            Math.Round(watch.Elapsed.TotalMilliseconds, 2, MidpointRounding.AwayFromZero));
        var rootDto = new LotGraphRootDto(serial.Id, root.Id, "serial", serial.SerialNumber, serial.SerialNumber, root.Sku, root.ItemName, root.ComplianceStatus);
        return new LotGraphDto(rootDto, direction, all, numbered, summary);
    }

    private async Task<LotGraphDto> BuildCoreAsync(StockSerialNumber serial, string direction, CancellationToken cancellationToken)
    {
        var watch = Stopwatch.StartNew();
        var item = await references.ItemAsync(serial.StockItemId, cancellationToken).ConfigureAwait(false);
        var status = string.IsNullOrEmpty(serial.ComplianceStatus) ? StockLot.ComplianceReleased : serial.ComplianceStatus;
        var rootId = SerialNodeId(serial.Id);
        var nodes = new Dictionary<string, LotGraphNodeDto>(StringComparer.Ordinal);
        var edges = new List<LotGraphEdgeDto>();
        var lot = serial.LotId is { } lotId ? await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) : null;
        if (lot is not null)
        {
            var lotGraph = await lotGraphs.BuildAsync(lot, direction, cancellationToken).ConfigureAwait(false);
            foreach (var node in lotGraph.Nodes)
            {
                var upstream = string.Equals(node.Direction, LotGraphNodeDto.RootDirection, StringComparison.Ordinal);
                nodes[node.Id] = node with { Level = node.Level - 1, Direction = upstream ? "upstream" : node.Direction };
            }

            edges.AddRange(lotGraph.Edges);
        }

        var root = new LotGraphNodeDto
        {
            Id = rootId,
            EntityId = serial.Id.ToString(),
            NodeType = "serial",
            Direction = LotGraphNodeDto.RootDirection,
            Level = 0,
            Label = serial.SerialNumber,
            Sublabel = item?.Name,
            Sku = item?.Sku,
            ItemName = item?.Name,
            LotNumber = lot?.LotNumber,
            SerialNumber = serial.SerialNumber,
            ComplianceStatus = status,
            IsQuarantined = StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal),
            BlockReason = serial.BlockReason,
            Quantity = 1m,
            Uom = item?.Uom ?? StockItem.DefaultUom,
            Date = serial.WarrantyStartDate,
            ExpirationDate = serial.WarrantyEndDate,
            DocumentNumber = serial.SerialNumber,
            LifecycleStatus = serial.Status,
        };
        nodes[rootId] = root;
        if (lot is not null && !edges.Exists(e => string.Equals(e.Source, "lot:" + lot.Id, StringComparison.Ordinal) && string.Equals(e.Target, rootId, StringComparison.Ordinal)))
        {
            edges.Add(new LotGraphEdgeDto(string.Empty, "lot:" + lot.Id, rootId, "serial_assignment", "Lot -> Serial", 1m, root.Uom, DocumentNumber: null, OccurredAt: null));
        }

        if (!string.Equals(direction, LotGraphBuilder.Backward, StringComparison.Ordinal))
        {
            await AddDeliveryAsync(serial, rootId, nodes, edges, cancellationToken).ConfigureAwait(false);
        }

        return Assemble(serial, root, direction, nodes, edges, watch);
    }

    private async Task AddDeliveryAsync(StockSerialNumber serial, string rootId, Dictionary<string, LotGraphNodeDto> nodes, List<LotGraphEdgeDto> edges, CancellationToken cancellationToken)
    {
        var anchor = rootId;
        var level = 0;
        if (serial.SalesDeliveryNoteId is { } noteId && await deliveryNotes.GetByIdAsync(noteId, cancellationToken).ConfigureAwait(false) is { } note)
        {
            level++;
            var noteNodeId = "ddt:" + note.Id;
            nodes[noteNodeId] = new LotGraphNodeDto
            {
                Id = noteNodeId,
                EntityId = note.Id.ToString(),
                NodeType = "delivery_note",
                Direction = Downstream,
                Level = level,
                Label = note.DdtNumber,
                Sublabel = "Delivery Note",
                Date = note.Date,
                DocumentNumber = note.DdtNumber,
            };
            edges.Add(new LotGraphEdgeDto(string.Empty, rootId, noteNodeId, Outbound, "Shipped on DDT", 1m, Uom: null, note.DdtNumber, note.Date));
            anchor = noteNodeId;
        }

        if (serial.InvoiceId is { } invoiceId && await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) is { } invoice)
        {
            level++;
            var invoiceNodeId = "invoice:" + invoice.Id;
            nodes[invoiceNodeId] = new LotGraphNodeDto
            {
                Id = invoiceNodeId,
                EntityId = invoice.Id.ToString(),
                NodeType = "invoice",
                Direction = Downstream,
                Level = level,
                Label = invoice.InvoiceNumber,
                Sublabel = "Sales Invoice",
                Date = invoice.Date,
                DocumentNumber = invoice.InvoiceNumber,
            };
            edges.Add(new LotGraphEdgeDto(string.Empty, anchor, invoiceNodeId, Outbound, "Billed", Quantity: null, Uom: null, invoice.InvoiceNumber, invoice.Date));
            anchor = invoiceNodeId;
        }

        if (serial.ContactId is { } contactId && await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) is { } customer)
        {
            var customerNodeId = "customer:" + customer.Id;
            nodes[customerNodeId] = new LotGraphNodeDto
            {
                Id = customerNodeId,
                EntityId = customer.Id.ToString(),
                NodeType = "customer",
                Direction = Downstream,
                Level = level + 1,
                Label = customer.DisplayName,
                Sublabel = serial.WarrantyEndDate is { } until ? "Warranty until " + until.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
            };
            edges.Add(new LotGraphEdgeDto(string.Empty, anchor, customerNodeId, Outbound, "Delivered", 1m, Uom: null, DocumentNumber: null, OccurredAt: null));
        }
    }
}
