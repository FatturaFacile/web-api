// <copyright file="LotGraphBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Lots;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Builds the genealogy graph of a lot (the legacy "LotTraceabilityService@bidirectionalGraph" for a lot): upstream its
/// supplier, production orders and component lots, downstream its stock, serial numbers, production orders and derived lots.
/// Goods receipts, delivery notes, invoices and customers are not part of the graph yet because those documents are not linked
/// to lots.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="links">The genealogy links.</param>
/// <param name="quants">The stock records.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="directory">The bin directory.</param>
/// <param name="references">The item and supplier reader.</param>
/// <param name="clock">The clock.</param>
public sealed class LotGraphBuilder(
    IRepository<StockLot> lots,
    IRepository<StockLotLink> links,
    IRepository<StockQuant> quants,
    IRepository<StockSerialNumber> serials,
    StockLotBinDirectory directory,
    LotReferenceReader references,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The direction that walks to the lots the subject comes from.
    /// </summary>
    public const string Backward = "backward";

    /// <summary>
    /// The direction that walks to the lots made from the subject.
    /// </summary>
    public const string Forward = "forward";

    /// <summary>
    /// The direction that walks both ways (the default).
    /// </summary>
    public const string Both = "both";

    private const string UpstreamDirection = "upstream";
    private const string DownstreamDirection = "downstream";

    private readonly IRepository<StockLot> _lots = lots;
    private readonly IRepository<StockLotLink> _links = links;
    private readonly IRepository<StockQuant> _quants = quants;
    private readonly IRepository<StockSerialNumber> _serials = serials;
    private readonly StockLotBinDirectory _directory = directory;
    private readonly LotReferenceReader _references = references;
    private readonly IDateTimeProvider _clock = clock;

    /// <summary>
    /// Builds the graph of a lot.
    /// </summary>
    /// <param name="lot">The lot.</param>
    /// <param name="direction">"backward", "forward" or "both"; anything else means "both".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The graph.</returns>
    public Task<LotGraphDto> BuildAsync(StockLot lot, string? direction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lot);
        var normalized = string.Equals(direction, Backward, StringComparison.Ordinal) || string.Equals(direction, Forward, StringComparison.Ordinal) ? direction! : Both;
        var nodes = new Dictionary<string, LotGraphNodeDto>(StringComparer.Ordinal);
        var edgeKeys = new HashSet<string>(StringComparer.Ordinal);
        return new Graph(this, nodes, edgeKeys).BuildAsync(lot, normalized, cancellationToken);
    }

    private sealed class Graph(LotGraphBuilder owner, Dictionary<string, LotGraphNodeDto> nodeIndex, HashSet<string> seenEdgeKeys)
    {
        private static readonly string[] RestrictedStatuses = [StockLot.ComplianceQuarantine, StockLot.ComplianceBlocked, StockLot.ComplianceExpired];
        private static readonly string[] LotTypes = ["raw_lot", "intermediate_lot", "finished_lot"];

        private readonly Dictionary<string, LotGraphNodeDto> _nodes = nodeIndex;
        private readonly List<LotGraphEdgeDto> _edges = [];
        private readonly HashSet<string> _edgeKeys = seenEdgeKeys;
        private readonly DateOnly _today = DateOnly.FromDateTime(owner._clock.UtcNow);

        public async Task<LotGraphDto> BuildAsync(StockLot lot, string direction, CancellationToken cancellationToken)
        {
            var watch = Stopwatch.StartNew();
            var item = await owner._references.ItemAsync(lot.StockItemId, cancellationToken).ConfigureAwait(false);
            var upstream = 0;
            var downstream = 0;
            AddNode(await LotNodeAsync(lot, LotGraphNodeDto.RootDirection, 0, cancellationToken).ConfigureAwait(false));
            if (!string.Equals(direction, Forward, StringComparison.Ordinal))
            {
                upstream = Math.Abs(await UpstreamAsync(lot, 0, [lot.Id], cancellationToken).ConfigureAwait(false));
            }

            if (!string.Equals(direction, Backward, StringComparison.Ordinal))
            {
                downstream = await DownstreamAsync(lot, 0, [lot.Id], cancellationToken).ConfigureAwait(false);
            }

            var nodes = _nodes.Values.ToList();
            var root = new LotGraphRootDto(lot.Id, LotNodeId(lot.Id), "lot", lot.LotNumber, lot.LotNumber, item?.Sku, item?.Name, lot.EffectiveComplianceStatus(_today));
            watch.Stop();
            var summary = new LotGraphSummaryDto(
                nodes.Count,
                _edges.Count,
                upstream,
                downstream,
                CountOf(nodes, "raw_lot"),
                CountOf(nodes, "production_order"),
                nodes.Count(n => LotTypes.Contains(n.NodeType, StringComparer.Ordinal)),
                CountOf(nodes, "serial"),
                AffectedCustomersCount: 0,
                AffectedDdtsCount: 0,
                AffectedInvoicesCount: 0,
                nodes.Count(n => RestrictedStatuses.Contains(n.ComplianceStatus, StringComparer.Ordinal)),
                Math.Round(watch.Elapsed.TotalMilliseconds, 2, MidpointRounding.AwayFromZero));
            return new LotGraphDto(root, direction, nodes, _edges, summary);
        }

        private static string LotNodeId(Guid id) => "lot:" + id.ToString();

        private static string NodeTypeOf(StockLot lot) =>
            string.Equals(lot.LotLevel, StockLot.LevelPackaged, StringComparison.Ordinal) ? "finished_lot" : "raw_lot";

        private static DateOnly? DayOf(DateTime? value) => value is { } moment ? DateOnly.FromDateTime(moment) : null;

        private static LotGraphNodeDto ProductionOrderNode(StockLotLink link, string direction, int level) =>
            new()
            {
                Id = "mo:" + link.ProductionOrderId,
                EntityId = link.ProductionOrderId!.Value.ToString(),
                NodeType = "production_order",
                Direction = direction,
                Level = level,
                Label = "MO-" + link.ProductionOrderId.Value.ToString()[..8],
                Sublabel = "Production Order",
                Quantity = link.QuantityConsumed,
                Date = DayOf(link.CreatedAt),
            };

        private static int CountOf(List<LotGraphNodeDto> nodes, string nodeType) =>
            nodes.Count(n => string.Equals(n.NodeType, nodeType, StringComparison.Ordinal));

        private void AddNode(LotGraphNodeDto node) =>
            _nodes[node.Id] = _nodes.TryGetValue(node.Id, out var existing) ? existing.MergeWith(node) : node;

        private void AddEdge(LotGraphEdgeDto edge)
        {
            if (_edgeKeys.Add($"{edge.Source}->{edge.Target}:{edge.EventType}:{edge.DocumentNumber}"))
            {
                _edges.Add(edge with { Id = "edge-" + _edges.Count.ToString(CultureInfo.InvariantCulture) });
            }
        }

        private void AddEdge(string source, string target, string eventType, string label, decimal? quantity = null, string? documentNumber = null, DateOnly? occurredAt = null) =>
            AddEdge(new LotGraphEdgeDto(string.Empty, source, target, eventType, label, quantity, Uom: null, documentNumber, occurredAt));

        private async Task<LotGraphNodeDto> LotNodeAsync(StockLot lot, string direction, int level, CancellationToken cancellationToken)
        {
            var item = await owner._references.ItemAsync(lot.StockItemId, cancellationToken).ConfigureAwait(false);
            return new LotGraphNodeDto
            {
                Id = LotNodeId(lot.Id),
                EntityId = lot.Id.ToString(),
                NodeType = NodeTypeOf(lot),
                Direction = direction,
                Level = level,
                Label = lot.LotNumber,
                Sublabel = item?.Name,
                Sku = item?.Sku,
                ItemName = item?.Name,
                LotNumber = lot.LotNumber,
                ComplianceStatus = lot.EffectiveComplianceStatus(_today),
                IsQuarantined = lot.IsQuarantined,
                BlockReason = lot.BlockReason,
                Uom = item?.Uom ?? StockItem.DefaultUom,
                Date = lot.ProductionDate ?? lot.ManufacturingDate ?? DayOf(lot.ReceivedAt),
                ExpirationDate = lot.ExpirationDate,
                CoaReference = lot.CoaReference,
                HasCoa = lot.HasCoa,
                DocumentNumber = lot.LotNumber,
            };
        }

        private async Task AddSupplierAsync(StockLot lot, Guid supplierId, int level, CancellationToken cancellationToken)
        {
            var supplier = await owner._references.SupplierAsync(supplierId, cancellationToken).ConfigureAwait(false);
            var receivedDay = DayOf(lot.ReceivedAt);
            var node = new LotGraphNodeDto
            {
                Id = "supplier:" + supplierId,
                EntityId = supplierId.ToString(),
                NodeType = "supplier",
                Direction = UpstreamDirection,
                Level = level - 1,
                Label = supplier is null || string.IsNullOrWhiteSpace(supplier.DisplayName) ? "Supplier" : supplier.DisplayName,
                Sublabel = lot.SupplierLotNumber is null ? null : "Supplier Lot: " + lot.SupplierLotNumber,
                ItemName = supplier?.VatNumber,
                LotNumber = lot.SupplierLotNumber,
                Date = receivedDay,
                CoaReference = lot.CoaReference,
                HasCoa = false,
                DocumentNumber = lot.SupplierLotNumber,
            };
            AddNode(node);
            AddEdge(node.Id, LotNodeId(lot.Id), "inbound", "Supplier Origin", documentNumber: lot.SupplierLotNumber, occurredAt: receivedDay);
        }

        private async Task<int> UpstreamAsync(StockLot lot, int level, HashSet<Guid> visited, CancellationToken cancellationToken)
        {
            if (Math.Abs(level) >= LotTraceabilityBuilder.MaxDepth)
            {
                return level;
            }

            var minLevel = level;
            var lotNodeId = LotNodeId(lot.Id);
            if (lot.SupplierId is { } supplierId)
            {
                await AddSupplierAsync(lot, supplierId, level, cancellationToken).ConfigureAwait(false);
                minLevel = Math.Min(minLevel, level - 1);
            }

            var lotId = lot.Id;
            var componentLinks = await owner._links.ListAsync(l => l.LotId == lotId, cancellationToken).ConfigureAwait(false);
            foreach (var link in componentLinks.OrderBy(l => l.Id))
            {
                if (await owner._lots.GetByIdAsync(link.ComponentLotId, cancellationToken).ConfigureAwait(false) is not { } component)
                {
                    continue;
                }

                var componentNodeId = LotNodeId(component.Id);
                int nextLevel;
                if (link.ProductionOrderId is not null)
                {
                    var orderNode = ProductionOrderNode(link, UpstreamDirection, level - 1);
                    AddNode(orderNode);
                    AddEdge(orderNode.Id, lotNodeId, "transformation", "Production Output", link.QuantityConsumed);
                    AddEdge(componentNodeId, orderNode.Id, "transformation", "Consumed Material", link.QuantityConsumed);
                    nextLevel = level - 2;
                }
                else
                {
                    AddEdge(componentNodeId, lotNodeId, "transformation", "Component Consumed", link.QuantityConsumed);
                    nextLevel = level - 1;
                }

                AddNode(await LotNodeAsync(component, UpstreamDirection, nextLevel, cancellationToken).ConfigureAwait(false));
                minLevel = Math.Min(minLevel, nextLevel);
                if (!visited.Contains(component.Id))
                {
                    var sub = await UpstreamAsync(component, nextLevel, [.. visited, component.Id], cancellationToken).ConfigureAwait(false);
                    minLevel = Math.Min(minLevel, sub);
                }
            }

            return minLevel;
        }

        private async Task<int> AddStockAsync(StockLot lot, string uom, int level, CancellationToken cancellationToken)
        {
            var lotId = lot.Id;
            var stock = (await owner._quants.ListAsync(q => q.LotId == lotId && q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false)).OrderBy(q => q.Id).ToList();
            var bins = await owner._directory.DescribeAsync([.. stock.Select(q => q.WarehouseBinId).Distinct()], cancellationToken).ConfigureAwait(false);
            foreach (var quant in stock)
            {
                _ = bins.TryGetValue(quant.WarehouseBinId, out var bin);
                var stockNodeId = $"stock:{lot.Id}:{quant.WarehouseBinId}";
                AddNode(new LotGraphNodeDto
                {
                    Id = stockNodeId,
                    EntityId = quant.Id.ToString(),
                    NodeType = "warehouse_stock",
                    Direction = DownstreamDirection,
                    Level = level + 1,
                    Label = (bin?.WarehouseName ?? "Warehouse") + " / " + (bin?.Barcode ?? "Bin"),
                    Sublabel = "On Hand: " + quant.QuantityOnHand.ToString("0.0000", CultureInfo.InvariantCulture),
                    ComplianceStatus = lot.EffectiveComplianceStatus(_today),
                    IsQuarantined = lot.IsQuarantined,
                    Quantity = quant.QuantityOnHand,
                    Uom = uom,
                });
                AddEdge(new LotGraphEdgeDto(string.Empty, LotNodeId(lot.Id), stockNodeId, "internal", "In Stock", quant.QuantityOnHand, uom, DocumentNumber: null, OccurredAt: null));
            }

            return stock.Count > 0 ? level + 1 : level;
        }

        private async Task<int> AddSerialsAsync(StockLot lot, StockItem? item, string uom, int level, CancellationToken cancellationToken)
        {
            var lotId = lot.Id;
            var serialRows = await owner._serials.ListAsync(s => s.LotId == lotId, cancellationToken).ConfigureAwait(false);
            foreach (var serial in serialRows.OrderBy(s => s.SerialNumber, StringComparer.Ordinal))
            {
                var status = string.IsNullOrEmpty(serial.ComplianceStatus) ? StockLot.ComplianceReleased : serial.ComplianceStatus;
                var serialNodeId = "serial:" + serial.Id;
                AddNode(new LotGraphNodeDto
                {
                    Id = serialNodeId,
                    EntityId = serial.Id.ToString(),
                    NodeType = "serial",
                    Direction = DownstreamDirection,
                    Level = level + 1,
                    Label = serial.SerialNumber,
                    Sublabel = item?.Name,
                    Sku = item?.Sku,
                    ItemName = item?.Name,
                    LotNumber = lot.LotNumber,
                    SerialNumber = serial.SerialNumber,
                    ComplianceStatus = status,
                    IsQuarantined = StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal),
                    BlockReason = serial.BlockReason,
                    Quantity = 1m,
                    Uom = uom,
                    Date = serial.WarrantyStartDate,
                    ExpirationDate = serial.WarrantyEndDate,
                    DocumentNumber = serial.SerialNumber,
                    LifecycleStatus = serial.Status,
                });
                AddEdge(new LotGraphEdgeDto(string.Empty, LotNodeId(lot.Id), serialNodeId, "serial_assignment", "Serialized Unit", 1m, uom, DocumentNumber: null, OccurredAt: null));
            }

            return serialRows.Count > 0 ? level + 1 : level;
        }

        private async Task<int> DownstreamAsync(StockLot lot, int level, HashSet<Guid> visited, CancellationToken cancellationToken)
        {
            if (level >= LotTraceabilityBuilder.MaxDepth)
            {
                return level;
            }

            var lotNodeId = LotNodeId(lot.Id);
            var item = await owner._references.ItemAsync(lot.StockItemId, cancellationToken).ConfigureAwait(false);
            var uom = item?.Uom ?? StockItem.DefaultUom;
            var maxLevel = Math.Max(
                await AddStockAsync(lot, uom, level, cancellationToken).ConfigureAwait(false),
                await AddSerialsAsync(lot, item, uom, level, cancellationToken).ConfigureAwait(false));
            var lotId = lot.Id;
            var derivedLinks = await owner._links.ListAsync(l => l.ComponentLotId == lotId, cancellationToken).ConfigureAwait(false);
            foreach (var link in derivedLinks.OrderBy(l => l.Id))
            {
                if (await owner._lots.GetByIdAsync(link.LotId, cancellationToken).ConfigureAwait(false) is not { } derived)
                {
                    continue;
                }

                var derivedNodeId = LotNodeId(derived.Id);
                int nextLevel;
                if (link.ProductionOrderId is not null)
                {
                    var orderNode = ProductionOrderNode(link, DownstreamDirection, level + 1);
                    AddNode(orderNode);
                    AddEdge(lotNodeId, orderNode.Id, "transformation", "Consumed in MO", link.QuantityConsumed);
                    AddEdge(orderNode.Id, derivedNodeId, "transformation", "Produced Lot");
                    nextLevel = level + 2;
                }
                else
                {
                    AddEdge(lotNodeId, derivedNodeId, "transformation", "Transformed Into", link.QuantityConsumed);
                    nextLevel = level + 1;
                }

                AddNode(await LotNodeAsync(derived, DownstreamDirection, nextLevel, cancellationToken).ConfigureAwait(false));
                maxLevel = Math.Max(maxLevel, nextLevel);
                if (!visited.Contains(derived.Id))
                {
                    var sub = await DownstreamAsync(derived, nextLevel, [.. visited, derived.Id], cancellationToken).ConfigureAwait(false);
                    maxLevel = Math.Max(maxLevel, sub);
                }
            }

            return maxLevel;
        }
    }
}
