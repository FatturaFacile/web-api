<?php

declare(strict_types=1);

namespace Modules\Inventory\Services;

use App\Models\DeliveryNote;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\Inventory\Enums\TraceabilityEventType;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockLotLink;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockSerialNumber;
use Modules\Inventory\Models\StockTraceabilityLink;
use Modules\Inventory\Support\Quantity;

/**
 * Bidirectional Lot & Serial Genealogy Graph Engine (Mod 053).
 *
 * Walks the genealogy of a lot or serial number: back (upstream) from a finished lot, serial, or DDT
 * to raw materials, production orders, goods receipts, purchase orders, and origin suppliers; or forward
 * (downstream) to derived sub-assemblies, finished goods, warehouse stock, outbound DDTs, invoices, and customers.
 */
final class LotTraceabilityService
{
    /** Deeper chains than this are refused rather than walked: real genealogies are a few levels deep. */
    private const int MAX_DEPTH = 25;

    /**
     * @param  array<string, mixed>  $attributes
     */
    public function link(StockLot $lot, StockLot $component, array $attributes = []): StockLotLink
    {
        if ((string) $lot->id === (string) $component->id || $this->reaches($component, (string) $lot->id)) {
            $translated = __('inventory_errors.lot_cycle_detected');
            throw new StockRuleViolation(is_string($translated) && $translated !== 'inventory_errors.lot_cycle_detected'
                ? $translated
                : 'A lot cannot be a component of itself, directly or through other lots.');
        }

        $link = StockLotLink::create([
            'tenant_id' => $lot->tenant_id,
            'lot_id' => $lot->id,
            'component_lot_id' => $component->id,
            'quantity_consumed' => $attributes['quantity_consumed'] ?? null,
            'production_order_id' => $attributes['production_order_id'] ?? null,
            'notes' => $attributes['notes'] ?? null,
        ]);

        if (Schema::hasTable('stock_traceability_links')) {
            StockTraceabilityLink::create([
                'tenant_id' => $lot->tenant_id,
                'company_id' => $lot->company_id,
                'event_type' => TraceabilityEventType::Transformation->value,
                'parent_lot_id' => $component->id,
                'child_lot_id' => $lot->id,
                'stock_item_id' => $lot->stock_item_id,
                'quantity' => (float) ($attributes['quantity_consumed'] ?? 0),
                'uom' => (string) ($attributes['uom'] ?? 'PCE'),
                'production_order_id' => $attributes['production_order_id'] ?? null,
                'reference_type' => $attributes['reference_type'] ?? 'production_order',
                'reference_id' => $attributes['production_order_id'] ?? null,
                'document_number' => $attributes['document_number'] ?? null,
                'occurred_at' => now(),
                'actor_user_id' => $attributes['actor_user_id'] ?? null,
                'notes' => $attributes['notes'] ?? null,
            ]);
        }

        return $link;
    }

    /**
     * Record a general traceability DAG edge with cycle detection.
     *
     * @param  array<string, mixed>  $attributes
     */
    public function recordEdge(array $attributes): ?StockTraceabilityLink
    {
        if (! Schema::hasTable('stock_traceability_links')) {
            return null;
        }

        $parentLotId = isset($attributes['parent_lot_id']) ? (string) $attributes['parent_lot_id'] : null;
        $childLotId = isset($attributes['child_lot_id']) ? (string) $attributes['child_lot_id'] : null;
        $parentSerialId = isset($attributes['parent_serial_id']) ? (string) $attributes['parent_serial_id'] : null;
        $childSerialId = isset($attributes['child_serial_id']) ? (string) $attributes['child_serial_id'] : null;

        if ($parentLotId !== null && $childLotId !== null) {
            if ($parentLotId === $childLotId) {
                throw new StockRuleViolation('A lot cannot reference itself in the traceability graph.');
            }
            $childLot = StockLot::query()->find($childLotId);
            if ($childLot instanceof StockLot && $this->reaches($childLot, $parentLotId)) {
                throw new StockRuleViolation('Cycle detected in lot traceability graph.');
            }
        }

        if ($parentSerialId !== null && $childSerialId !== null) {
            if ($parentSerialId === $childSerialId || $this->serialReaches($childSerialId, $parentSerialId)) {
                throw new StockRuleViolation('Cycle detected in serial traceability graph.');
            }
        }

        return StockTraceabilityLink::create([
            'tenant_id' => $attributes['tenant_id'] ?? null,
            'company_id' => $attributes['company_id'] ?? null,
            'event_type' => (string) ($attributes['event_type'] ?? TraceabilityEventType::Internal->value),
            'parent_lot_id' => $parentLotId,
            'child_lot_id' => $childLotId,
            'parent_serial_id' => $parentSerialId,
            'child_serial_id' => $childSerialId,
            'stock_item_id' => $attributes['stock_item_id'] ?? null,
            'quantity' => (float) ($attributes['quantity'] ?? 0),
            'uom' => (string) ($attributes['uom'] ?? 'PCE'),
            'source_warehouse_id' => $attributes['source_warehouse_id'] ?? null,
            'source_bin_id' => $attributes['source_bin_id'] ?? null,
            'destination_warehouse_id' => $attributes['destination_warehouse_id'] ?? null,
            'destination_bin_id' => $attributes['destination_bin_id'] ?? null,
            'reference_type' => $attributes['reference_type'] ?? null,
            'reference_id' => $attributes['reference_id'] ?? null,
            'document_number' => $attributes['document_number'] ?? null,
            'purchase_order_id' => $attributes['purchase_order_id'] ?? null,
            'goods_receipt_id' => $attributes['goods_receipt_id'] ?? null,
            'production_order_id' => $attributes['production_order_id'] ?? null,
            'delivery_note_id' => $attributes['delivery_note_id'] ?? null,
            'invoice_id' => $attributes['invoice_id'] ?? null,
            'rma_id' => $attributes['rma_id'] ?? null,
            'supplier_id' => $attributes['supplier_id'] ?? null,
            'customer_id' => $attributes['customer_id'] ?? null,
            'stock_movement_id' => $attributes['stock_movement_id'] ?? null,
            'occurred_at' => $attributes['occurred_at'] ?? now(),
            'actor_user_id' => $attributes['actor_user_id'] ?? null,
            'notes' => $attributes['notes'] ?? null,
        ]);
    }

    /**
     * The tree of lots the given lot comes from.
     *
     * @return array<string, mixed>
     */
    public function backward(StockLot $lot): array
    {
        return $this->node($lot, null, 'component', [(string) $lot->id => true], 0);
    }

    /**
     * The tree of lots made from the given lot, each with the deliveries that shipped it.
     *
     * @return array<string, mixed>
     */
    public function forward(StockLot $lot): array
    {
        return $this->node($lot, null, 'derived', [(string) $lot->id => true], 0);
    }

    /**
     * High-performance normalized DAG payload for interactive upstream/downstream rendering.
     *
     * @return array<string, mixed>
     */
    public function bidirectionalGraph(StockLot|StockSerialNumber $subject, string $direction = 'both'): array
    {
        $startedAt = microtime(true);
        $normalizedDirection = in_array($direction, ['backward', 'forward', 'both'], true) ? $direction : 'both';

        $nodes = [];
        $edges = [];
        $edgeSeen = [];
        $upstreamDepth = 0;
        $downstreamDepth = 0;

        $addNode = static function (array $node) use (&$nodes): void {
            $id = (string) $node['id'];
            if (! isset($nodes[$id])) {
                $nodes[$id] = $node;

                return;
            }
            // Keep metadata merged without losing root designation
            if (($nodes[$id]['direction'] ?? '') === 'root') {
                $node['direction'] = 'root';
                $node['level'] = 0;
            }
            $nodes[$id] = array_merge($nodes[$id], array_filter($node, static fn ($v) => $v !== null));
        };

        $addEdge = static function (string $source, string $target, string $eventType, array $extra = []) use (&$edges, &$edgeSeen): void {
            $key = $source.'->'.$target.':'.$eventType.':'.($extra['document_number'] ?? '');
            if (isset($edgeSeen[$key])) {
                return;
            }
            $edgeSeen[$key] = true;
            $edges[] = array_merge([
                'id' => 'edge-'.count($edges),
                'source' => $source,
                'target' => $target,
                'event_type' => $eventType,
                'label' => $extra['label'] ?? $eventType,
                'quantity' => $extra['quantity'] ?? null,
                'uom' => $extra['uom'] ?? null,
                'document_number' => $extra['document_number'] ?? null,
                'occurred_at' => $extra['occurred_at'] ?? null,
            ], $extra);
        };

        if ($subject instanceof StockSerialNumber) {
            $subject->loadMissing(['item', 'lot.item', 'lot.supplier', 'bin.rack.aisle.zone.warehouse', 'warehouse', 'customer', 'salesDdt', 'invoice']);
            $rootNodeId = 'serial:'.$subject->id;
            $rootInfo = [
                'id' => (string) $subject->id,
                'node_id' => $rootNodeId,
                'type' => 'serial',
                'label' => $subject->serial_number,
                'code' => $subject->serial_number,
                'sku' => $subject->item?->sku,
                'item_name' => $subject->item?->name,
                'compliance_status' => $subject->compliance_status ?: 'released',
            ];

            $addNode($this->formatSerialNode($subject, 'root', 0));

            if ($subject->lot instanceof StockLot) {
                $lotNodeId = 'lot:'.$subject->lot->id;
                $addNode($this->formatLotNode($subject->lot, 'upstream', -1));
                $addEdge($lotNodeId, $rootNodeId, 'serial_assignment', [
                    'label' => 'Lot -> Serial',
                    'quantity' => '1',
                    'uom' => $subject->item !== null ? (string) ($subject->item->uom ?? 'PCE') : 'PCE',
                ]);
                $upstreamDepth = max($upstreamDepth, 1);

                if (in_array($normalizedDirection, ['backward', 'both'], true)) {
                    $depth = $this->walkLotUpstream($subject->lot, -1, $addNode, $addEdge, [(string) $subject->lot->id => true]);
                    $upstreamDepth = max($upstreamDepth, abs($depth));
                }

                if (in_array($normalizedDirection, ['forward', 'both'], true)) {
                    $depth = $this->walkLotDownstream($subject->lot, 0, $addNode, $addEdge, [(string) $subject->lot->id => true]);
                    $downstreamDepth = max($downstreamDepth, $depth);
                }
            }

            if (in_array($normalizedDirection, ['forward', 'both'], true)) {
                $depth = $this->walkSerialDownstream($subject, 0, $addNode, $addEdge);
                $downstreamDepth = max($downstreamDepth, $depth);
            }

            if (in_array($normalizedDirection, ['backward', 'both'], true)) {
                $depth = $this->walkSerialUpstream($subject, 0, $addNode, $addEdge);
                $upstreamDepth = max($upstreamDepth, abs($depth));
            }
        } else {
            $subject->loadMissing(['item', 'supplier', 'serialNumbers.customer', 'serialNumbers.salesDdt', 'serialNumbers.invoice']);
            $rootNodeId = 'lot:'.$subject->id;
            $rootInfo = [
                'id' => (string) $subject->id,
                'node_id' => $rootNodeId,
                'type' => 'lot',
                'label' => $subject->lot_number,
                'code' => $subject->lot_number,
                'sku' => $subject->item?->sku,
                'item_name' => $subject->item?->name,
                'compliance_status' => $subject->effectiveComplianceStatus(),
            ];

            $addNode($this->formatLotNode($subject, 'root', 0));

            if (in_array($normalizedDirection, ['backward', 'both'], true)) {
                $depth = $this->walkLotUpstream($subject, 0, $addNode, $addEdge, [(string) $subject->id => true]);
                $upstreamDepth = max($upstreamDepth, abs($depth));
            }

            if (in_array($normalizedDirection, ['forward', 'both'], true)) {
                $depth = $this->walkLotDownstream($subject, 0, $addNode, $addEdge, [(string) $subject->id => true]);
                $downstreamDepth = max($downstreamDepth, $depth);
            }
        }

        $nodeList = array_values($nodes);
        $rawLots = count(array_filter($nodeList, static fn (array $n): bool => ($n['node_type'] ?? '') === 'raw_lot'));
        $productionOrders = count(array_filter($nodeList, static fn (array $n): bool => ($n['node_type'] ?? '') === 'production_order'));
        $affectedLots = count(array_filter($nodeList, static fn (array $n): bool => in_array($n['node_type'] ?? '', ['raw_lot', 'intermediate_lot', 'finished_lot'], true)));
        $affectedSerials = count(array_filter($nodeList, static fn (array $n): bool => ($n['node_type'] ?? '') === 'serial'));
        $affectedCustomers = count(array_filter($nodeList, static fn (array $n): bool => ($n['node_type'] ?? '') === 'customer'));
        $affectedDdts = count(array_filter($nodeList, static fn (array $n): bool => ($n['node_type'] ?? '') === 'delivery_note'));
        $affectedInvoices = count(array_filter($nodeList, static fn (array $n): bool => ($n['node_type'] ?? '') === 'invoice'));
        $restrictedCount = count(array_filter($nodeList, static fn (array $n): bool => in_array($n['compliance_status'] ?? '', ['quarantine', 'blocked', 'expired'], true)));

        $elapsedMs = round((microtime(true) - $startedAt) * 1000, 2);

        return [
            'root' => $rootInfo,
            'direction' => $normalizedDirection,
            'nodes' => $nodeList,
            'edges' => $edges,
            'summary' => [
                'total_nodes' => count($nodeList),
                'total_edges' => count($edges),
                'upstream_depth' => $upstreamDepth,
                'downstream_depth' => $downstreamDepth,
                'raw_material_lots_count' => $rawLots,
                'production_orders_count' => $productionOrders,
                'affected_lots_count' => $affectedLots,
                'affected_serials_count' => $affectedSerials,
                'affected_customers_count' => $affectedCustomers,
                'affected_ddts_count' => $affectedDdts,
                'affected_invoices_count' => $affectedInvoices,
                'blocked_or_quarantined_count' => $restrictedCount,
                'elapsed_ms' => $elapsedMs,
            ],
        ];
    }

    /**
     * Build a genealogy DAG starting from a Sales Delivery Note (DDT).
     *
     * @return array<string, mixed>
     */
    public function graphFromDeliveryNote(string $tenantId, string $deliveryNoteId, string $direction = 'backward'): array
    {
        $startedAt = microtime(true);
        $note = DeliveryNote::query()
            ->where('tenant_id', $tenantId)
            ->with(['contact', 'items'])
            ->findOrFail($deliveryNoteId);

        $lotIds = collect();
        foreach ($note->items as $item) {
            if ($item->batch_number) {
                $matchingLotId = StockLot::query()
                    ->where('tenant_id', $tenantId)
                    ->where('lot_number', $item->batch_number)
                    ->value('id');
                if ($matchingLotId) {
                    $lotIds->push((string) $matchingLotId);
                }
            }
        }

        $serialLots = StockSerialNumber::query()
            ->where('tenant_id', $tenantId)
            ->where('sales_ddt_id', $note->id)
            ->whereNotNull('lot_id')
            ->pluck('lot_id');

        $lotIds = $lotIds->merge($serialLots)->unique()->values();

        if ($lotIds->isNotEmpty()) {
            $firstLot = StockLot::query()->find((string) $lotIds->first());
            if ($firstLot instanceof StockLot) {
                $graph = $this->bidirectionalGraph($firstLot, $direction === 'both' ? 'both' : 'backward');
                $graph['root'] = [
                    'id' => (string) $note->id,
                    'node_id' => 'ddt:'.$note->id,
                    'type' => 'delivery_note',
                    'label' => (string) $note->ddt_number,
                    'code' => (string) $note->ddt_number,
                    'sku' => null,
                    'item_name' => $note->contact !== null ? (string) ($note->contact->getAttribute('business_name') ?? $note->contact->getAttribute('company_name') ?? $note->contact->getAttribute('name') ?? 'DDT') : 'DDT',
                    'compliance_status' => 'released',
                ];

                return $graph;
            }
        }

        return [
            'root' => [
                'id' => (string) $note->id,
                'node_id' => 'ddt:'.$note->id,
                'type' => 'delivery_note',
                'label' => (string) $note->ddt_number,
                'code' => (string) $note->ddt_number,
                'sku' => null,
                'item_name' => $note->contact !== null ? (string) ($note->contact->getAttribute('business_name') ?? $note->contact->getAttribute('company_name') ?? $note->contact->getAttribute('name') ?? 'DDT') : 'DDT',
                'compliance_status' => 'released',
            ],
            'direction' => $direction,
            'nodes' => [$this->formatDdtNode($note, 'root', 0)],
            'edges' => [],
            'summary' => [
                'total_nodes' => 1,
                'total_edges' => 0,
                'upstream_depth' => 0,
                'downstream_depth' => 0,
                'raw_material_lots_count' => 0,
                'production_orders_count' => 0,
                'affected_lots_count' => 0,
                'affected_serials_count' => 0,
                'affected_customers_count' => $note->contact_id ? 1 : 0,
                'affected_ddts_count' => 1,
                'affected_invoices_count' => 0,
                'blocked_or_quarantined_count' => 0,
                'elapsed_ms' => round((microtime(true) - $startedAt) * 1000, 2),
            ],
        ];
    }

    /**
     * @param  callable(array<string, mixed>): void  $addNode
     * @param  callable(string, string, string, array<string, mixed>): void  $addEdge
     * @param  array<string, bool>  $visited
     */
    private function walkLotUpstream(StockLot $lot, int $level, callable $addNode, callable $addEdge, array $visited): int
    {
        if (abs($level) >= self::MAX_DEPTH) {
            return $level;
        }

        $minLevel = $level;
        $lotNodeId = 'lot:'.$lot->id;

        // 1. Origin supplier & purchase / receipt metadata
        if ($lot->supplier_id !== null) {
            $lot->loadMissing('supplier');
            $supplierNodeId = 'supplier:'.$lot->supplier_id;
            $addNode([
                'id' => $supplierNodeId,
                'entity_id' => (string) $lot->supplier_id,
                'node_type' => 'supplier',
                'direction' => 'upstream',
                'level' => $level - 1,
                'label' => $lot->supplier !== null ? (string) ($lot->supplier->getAttribute('business_name') ?? $lot->supplier->getAttribute('company_name') ?? $lot->supplier->getAttribute('name') ?? 'Supplier') : 'Supplier',
                'sublabel' => $lot->supplier_lot_number ? 'Supplier Lot: '.$lot->supplier_lot_number : null,
                'sku' => null,
                'item_name' => $lot->supplier?->vat_number,
                'lot_number' => $lot->supplier_lot_number,
                'serial_number' => null,
                'compliance_status' => 'released',
                'is_quarantined' => false,
                'quantity' => null,
                'uom' => null,
                'date' => $lot->received_at?->toDateString(),
                'expiration_date' => null,
                'coa_reference' => $lot->coa_reference,
                'has_coa' => $lot->coa_document_path !== null,
                'document_number' => $lot->supplier_lot_number,
            ]);
            $addEdge($supplierNodeId, $lotNodeId, 'inbound', [
                'label' => 'Supplier Origin',
                'document_number' => $lot->supplier_lot_number,
                'occurred_at' => $lot->received_at?->toDateString(),
            ]);
            $minLevel = min($minLevel, $level - 1);
        }

        // 2. Inbound traceability links (PO / Goods Receipt)
        if (Schema::hasTable('stock_traceability_links')) {
            $inboundLinks = StockTraceabilityLink::query()
                ->where('tenant_id', $lot->tenant_id)
                ->where('child_lot_id', $lot->id)
                ->where('event_type', TraceabilityEventType::Inbound->value)
                ->with(['purchaseOrder', 'goodsReceipt', 'supplier'])
                ->get();

            foreach ($inboundLinks as $inbound) {
                $targetAnchor = $lotNodeId;
                if ($inbound->goods_receipt_id !== null) {
                    $grId = 'gr:'.$inbound->goods_receipt_id;
                    $grNumber = $inbound->goodsReceipt !== null ? $inbound->goodsReceipt->receipt_number : $inbound->document_number;
                    $addNode([
                        'id' => $grId,
                        'entity_id' => (string) $inbound->goods_receipt_id,
                        'node_type' => 'goods_receipt',
                        'direction' => 'upstream',
                        'level' => $level - 1,
                        'label' => $grNumber ?? 'GR',
                        'sublabel' => 'Goods Receipt',
                        'compliance_status' => 'released',
                        'is_quarantined' => false,
                        'quantity' => Quantity::of((string) $inbound->quantity),
                        'uom' => $inbound->uom,
                        'date' => $inbound->occurred_at?->toDateString(),
                        'document_number' => $grNumber,
                    ]);
                    $addEdge($grId, $lotNodeId, 'inbound', [
                        'label' => 'Goods Receipt',
                        'quantity' => Quantity::of((string) $inbound->quantity),
                        'uom' => $inbound->uom,
                        'document_number' => $grNumber,
                        'occurred_at' => $inbound->occurred_at?->toIso8601String(),
                    ]);
                    $targetAnchor = $grId;
                    $minLevel = min($minLevel, $level - 1);
                }

                if ($inbound->purchase_order_id !== null) {
                    $poId = 'po:'.$inbound->purchase_order_id;
                    $poLevel = $inbound->goods_receipt_id !== null ? $level - 2 : $level - 1;
                    $poNumber = $inbound->purchaseOrder !== null ? $inbound->purchaseOrder->order_number : null;
                    $addNode([
                        'id' => $poId,
                        'entity_id' => (string) $inbound->purchase_order_id,
                        'node_type' => 'purchase_order',
                        'direction' => 'upstream',
                        'level' => $poLevel,
                        'label' => $poNumber ?? 'PO',
                        'sublabel' => 'Purchase Order',
                        'compliance_status' => 'released',
                        'is_quarantined' => false,
                        'date' => $inbound->purchaseOrder?->order_date?->toDateString(),
                        'document_number' => $poNumber,
                    ]);
                    $addEdge($poId, $targetAnchor, 'inbound', [
                        'label' => 'Purchase Order',
                        'document_number' => $poNumber,
                    ]);
                    $minLevel = min($minLevel, $poLevel);
                }
            }
        }

        // 3. Component lots (StockLotLink + StockTraceabilityLink)
        $componentLinks = StockLotLink::query()
            ->where('lot_id', $lot->id)
            ->with(['componentLot.item', 'componentLot.supplier', 'productionOrder'])
            ->orderBy('id')
            ->get();

        foreach ($componentLinks as $link) {
            $component = $link->componentLot;
            if ($component === null) {
                continue;
            }

            $compNodeId = 'lot:'.$component->id;
            $sourceAnchor = $compNodeId;

            if ($link->production_order_id !== null) {
                $moNodeId = 'mo:'.$link->production_order_id;
                $moNumber = $link->productionOrder !== null ? $link->productionOrder->order_number : null;
                $addNode([
                    'id' => $moNodeId,
                    'entity_id' => (string) $link->production_order_id,
                    'node_type' => 'production_order',
                    'direction' => 'upstream',
                    'level' => $level - 1,
                    'label' => $moNumber ?? ('MO-'.substr((string) $link->production_order_id, 0, 8)),
                    'sublabel' => 'Production Order',
                    'compliance_status' => 'released',
                    'is_quarantined' => false,
                    'quantity' => $link->quantity_consumed !== null ? Quantity::of((string) $link->quantity_consumed) : null,
                    'date' => $link->created_at?->toDateString(),
                    'document_number' => $moNumber,
                ]);
                $addEdge($moNodeId, $lotNodeId, 'transformation', [
                    'label' => 'Production Output',
                    'quantity' => $link->quantity_consumed !== null ? Quantity::of((string) $link->quantity_consumed) : null,
                    'document_number' => $moNumber,
                ]);
                $addEdge($compNodeId, $moNodeId, 'transformation', [
                    'label' => 'Consumed Material',
                    'quantity' => $link->quantity_consumed !== null ? Quantity::of((string) $link->quantity_consumed) : null,
                    'document_number' => $moNumber,
                ]);
                $nextLevel = $level - 2;
            } else {
                $addEdge($sourceAnchor, $lotNodeId, 'transformation', [
                    'label' => 'Component Consumed',
                    'quantity' => $link->quantity_consumed !== null ? Quantity::of((string) $link->quantity_consumed) : null,
                ]);
                $nextLevel = $level - 1;
            }

            $addNode($this->formatLotNode($component, 'upstream', $nextLevel));
            $minLevel = min($minLevel, $nextLevel);

            if (! isset($visited[(string) $component->id])) {
                $subMin = $this->walkLotUpstream($component, $nextLevel, $addNode, $addEdge, $visited + [(string) $component->id => true]);
                $minLevel = min($minLevel, $subMin);
            }
        }

        return $minLevel;
    }

    /**
     * @param  callable(array<string, mixed>): void  $addNode
     * @param  callable(string, string, string, array<string, mixed>): void  $addEdge
     * @param  array<string, bool>  $visited
     */
    private function walkLotDownstream(StockLot $lot, int $level, callable $addNode, callable $addEdge, array $visited): int
    {
        if ($level >= self::MAX_DEPTH) {
            return $level;
        }

        $maxLevel = $level;
        $lotNodeId = 'lot:'.$lot->id;

        // 1. Current warehouse stock balances
        $quants = StockQuant::query()
            ->where('lot_id', $lot->id)
            ->where('quantity_on_hand', '>', 0)
            ->with('bin.rack.aisle.zone.warehouse')
            ->get();

        foreach ($quants as $quant) {
            $warehouse = $quant->bin?->rack?->aisle?->zone?->warehouse;
            $whName = $warehouse !== null ? $warehouse->name : 'Warehouse';
            $binCode = $quant->bin !== null ? ($quant->bin->barcode ?? $quant->bin->getAttribute('code') ?? 'Bin') : 'Bin';
            $lotUom = $lot->item !== null ? (string) ($lot->item->uom ?? 'PCE') : 'PCE';
            $whNodeId = 'stock:'.$lot->id.':'.$quant->warehouse_bin_id;
            $addNode([
                'id' => $whNodeId,
                'entity_id' => (string) $quant->id,
                'node_type' => 'warehouse_stock',
                'direction' => 'downstream',
                'level' => $level + 1,
                'label' => $whName.' / '.$binCode,
                'sublabel' => 'On Hand: '.Quantity::of((string) $quant->quantity_on_hand),
                'compliance_status' => $lot->effectiveComplianceStatus(),
                'is_quarantined' => (bool) $lot->is_quarantined,
                'quantity' => Quantity::of((string) $quant->quantity_on_hand),
                'uom' => $lotUom,
            ]);
            $addEdge($lotNodeId, $whNodeId, 'internal', [
                'label' => 'In Stock',
                'quantity' => Quantity::of((string) $quant->quantity_on_hand),
                'uom' => $lotUom,
            ]);
            $maxLevel = max($maxLevel, $level + 1);
        }

        // 2. Serials linked to this lot
        $serials = StockSerialNumber::query()
            ->where('lot_id', $lot->id)
            ->with(['item', 'customer', 'salesDdt', 'invoice', 'bin.rack.aisle.zone.warehouse', 'warehouse'])
            ->get();

        foreach ($serials as $serial) {
            $serialNodeId = 'serial:'.$serial->id;
            $addNode($this->formatSerialNode($serial, 'downstream', $level + 1));
            $addEdge($lotNodeId, $serialNodeId, 'serial_assignment', [
                'label' => 'Serialized Unit',
                'quantity' => '1',
                'uom' => $serial->item !== null ? (string) ($serial->item->uom ?? 'PCE') : 'PCE',
            ]);
            $subMax = $this->walkSerialDownstream($serial, $level + 1, $addNode, $addEdge);
            $maxLevel = max($maxLevel, $level + 1, $subMax);
        }

        // 3. Outbound Sales DDTs + Invoices + Customers
        foreach ($this->deliveriesWithInvoices($lot) as $delivery) {
            $ddtNodeId = 'ddt:'.$delivery['delivery_note_id'];
            $addNode([
                'id' => $ddtNodeId,
                'entity_id' => $delivery['delivery_note_id'],
                'node_type' => 'delivery_note',
                'direction' => 'downstream',
                'level' => $level + 1,
                'label' => $delivery['ddt_number'],
                'sublabel' => 'Sales DDT',
                'compliance_status' => 'released',
                'is_quarantined' => false,
                'quantity' => $delivery['quantity'],
                'date' => $delivery['date'],
                'document_number' => $delivery['ddt_number'],
            ]);
            $addEdge($lotNodeId, $ddtNodeId, 'outbound', [
                'label' => 'Shipped on DDT',
                'quantity' => $delivery['quantity'],
                'document_number' => $delivery['ddt_number'],
                'occurred_at' => $delivery['date'],
            ]);
            $maxLevel = max($maxLevel, $level + 1);

            $customerAnchor = $ddtNodeId;
            if (! empty($delivery['invoice_id'])) {
                $invNodeId = 'invoice:'.$delivery['invoice_id'];
                $addNode([
                    'id' => $invNodeId,
                    'entity_id' => (string) $delivery['invoice_id'],
                    'node_type' => 'invoice',
                    'direction' => 'downstream',
                    'level' => $level + 2,
                    'label' => (string) ($delivery['invoice_number'] ?? 'Invoice'),
                    'sublabel' => 'Sales Invoice',
                    'compliance_status' => 'released',
                    'is_quarantined' => false,
                    'date' => $delivery['invoice_date'] ?? null,
                    'document_number' => $delivery['invoice_number'] ?? null,
                ]);
                $addEdge($ddtNodeId, $invNodeId, 'outbound', [
                    'label' => 'Billed',
                    'document_number' => $delivery['invoice_number'] ?? null,
                ]);
                $customerAnchor = $invNodeId;
                $maxLevel = max($maxLevel, $level + 2);
            }

            if (! empty($delivery['contact_id'])) {
                $custNodeId = 'customer:'.$delivery['contact_id'];
                $custLevel = ! empty($delivery['invoice_id']) ? $level + 3 : $level + 2;
                $addNode([
                    'id' => $custNodeId,
                    'entity_id' => (string) $delivery['contact_id'],
                    'node_type' => 'customer',
                    'direction' => 'downstream',
                    'level' => $custLevel,
                    'label' => (string) ($delivery['customer_name'] ?? 'Customer'),
                    'sublabel' => $delivery['customer_vat'] ?? null,
                    'compliance_status' => 'released',
                    'is_quarantined' => false,
                    'quantity' => $delivery['quantity'],
                    'date' => $delivery['date'],
                ]);
                $addEdge($customerAnchor, $custNodeId, 'outbound', [
                    'label' => 'Delivered to Customer',
                    'quantity' => $delivery['quantity'],
                    'document_number' => $delivery['ddt_number'],
                ]);
                $maxLevel = max($maxLevel, $custLevel);
            }
        }

        // 4. Derived lots (production outputs / sub-assemblies / finished goods)
        $derivedLinks = StockLotLink::query()
            ->where('component_lot_id', $lot->id)
            ->with(['lot.item', 'lot.supplier', 'productionOrder'])
            ->orderBy('id')
            ->get();

        foreach ($derivedLinks as $link) {
            $derived = $link->lot;
            if ($derived === null) {
                continue;
            }

            $derivedNodeId = 'lot:'.$derived->id;
            if ($link->production_order_id !== null) {
                $moNodeId = 'mo:'.$link->production_order_id;
                $moNumber = $link->productionOrder !== null ? $link->productionOrder->order_number : null;
                $addNode([
                    'id' => $moNodeId,
                    'entity_id' => (string) $link->production_order_id,
                    'node_type' => 'production_order',
                    'direction' => 'downstream',
                    'level' => $level + 1,
                    'label' => $moNumber ?? ('MO-'.substr((string) $link->production_order_id, 0, 8)),
                    'sublabel' => 'Production Order',
                    'compliance_status' => 'released',
                    'is_quarantined' => false,
                    'quantity' => $link->quantity_consumed !== null ? Quantity::of((string) $link->quantity_consumed) : null,
                    'date' => $link->created_at?->toDateString(),
                    'document_number' => $moNumber,
                ]);
                $addEdge($lotNodeId, $moNodeId, 'transformation', [
                    'label' => 'Consumed in MO',
                    'quantity' => $link->quantity_consumed !== null ? Quantity::of((string) $link->quantity_consumed) : null,
                    'document_number' => $moNumber,
                ]);
                $addEdge($moNodeId, $derivedNodeId, 'transformation', [
                    'label' => 'Produced Lot',
                    'document_number' => $moNumber,
                ]);
                $nextLevel = $level + 2;
            } else {
                $addEdge($lotNodeId, $derivedNodeId, 'transformation', [
                    'label' => 'Transformed Into',
                    'quantity' => $link->quantity_consumed !== null ? Quantity::of((string) $link->quantity_consumed) : null,
                ]);
                $nextLevel = $level + 1;
            }

            $addNode($this->formatLotNode($derived, 'downstream', $nextLevel));
            $maxLevel = max($maxLevel, $nextLevel);

            if (! isset($visited[(string) $derived->id])) {
                $subMax = $this->walkLotDownstream($derived, $nextLevel, $addNode, $addEdge, $visited + [(string) $derived->id => true]);
                $maxLevel = max($maxLevel, $subMax);
            }
        }

        return $maxLevel;
    }

    /**
     * @param  callable(array<string, mixed>): void  $addNode
     * @param  callable(string, string, string, array<string, mixed>): void  $addEdge
     */
    private function walkSerialUpstream(StockSerialNumber $serial, int $level, callable $addNode, callable $addEdge): int
    {
        if (! Schema::hasTable('stock_traceability_links') || abs($level) >= self::MAX_DEPTH) {
            return $level;
        }

        $minLevel = $level;
        $serialNodeId = 'serial:'.$serial->id;

        $links = StockTraceabilityLink::query()
            ->where('tenant_id', $serial->tenant_id)
            ->where('child_serial_id', $serial->id)
            ->with(['parentSerial.item', 'parentLot.item'])
            ->get();

        foreach ($links as $link) {
            if ($link->parentSerial instanceof StockSerialNumber) {
                $pNodeId = 'serial:'.$link->parentSerial->id;
                $addNode($this->formatSerialNode($link->parentSerial, 'upstream', $level - 1));
                $addEdge($pNodeId, $serialNodeId, $link->event_type, [
                    'label' => 'Parent Serial',
                    'document_number' => $link->document_number,
                ]);
                $minLevel = min($minLevel, $level - 1);
            }
            if ($link->parentLot instanceof StockLot) {
                $lNodeId = 'lot:'.$link->parentLot->id;
                $addNode($this->formatLotNode($link->parentLot, 'upstream', $level - 1));
                $addEdge($lNodeId, $serialNodeId, $link->event_type, [
                    'label' => 'Component Lot',
                    'quantity' => Quantity::of((string) $link->quantity),
                    'document_number' => $link->document_number,
                ]);
                $minLevel = min($minLevel, $level - 1);
            }
        }

        return $minLevel;
    }

    /**
     * @param  callable(array<string, mixed>): void  $addNode
     * @param  callable(string, string, string, array<string, mixed>): void  $addEdge
     */
    private function walkSerialDownstream(StockSerialNumber $serial, int $level, callable $addNode, callable $addEdge): int
    {
        $maxLevel = $level;
        $serialNodeId = 'serial:'.$serial->id;
        $anchor = $serialNodeId;

        if ($serial->sales_ddt_id !== null && $serial->salesDdt !== null) {
            $ddtNodeId = 'ddt:'.$serial->sales_ddt_id;
            $addNode($this->formatDdtNode($serial->salesDdt, 'downstream', $level + 1));
            $addEdge($serialNodeId, $ddtNodeId, 'outbound', [
                'label' => 'Shipped on DDT',
                'quantity' => '1',
                'document_number' => $serial->salesDdt->ddt_number,
                'occurred_at' => $serial->salesDdt->date->toDateString(),
            ]);
            $anchor = $ddtNodeId;
            $maxLevel = max($maxLevel, $level + 1);
        }

        if ($serial->invoice_id !== null && $serial->invoice !== null) {
            $invNodeId = 'invoice:'.$serial->invoice_id;
            $invLevel = $serial->sales_ddt_id !== null ? $level + 2 : $level + 1;
            $addNode([
                'id' => $invNodeId,
                'entity_id' => (string) $serial->invoice_id,
                'node_type' => 'invoice',
                'direction' => 'downstream',
                'level' => $invLevel,
                'label' => (string) ($serial->invoice->invoice_number ?? $serial->invoice->number ?? 'Invoice'),
                'sublabel' => 'Sales Invoice',
                'compliance_status' => 'released',
                'is_quarantined' => false,
                'date' => $serial->invoice->date->toDateString(),
                'document_number' => $serial->invoice->invoice_number ?? $serial->invoice->number ?? null,
            ]);
            $addEdge($anchor, $invNodeId, 'outbound', [
                'label' => 'Billed',
            ]);
            $anchor = $invNodeId;
            $maxLevel = max($maxLevel, $invLevel);
        }

        $customerId = $serial->customer_id ?? $serial->contact_id;
        if ($customerId !== null && $serial->customer !== null) {
            $custNodeId = 'customer:'.$customerId;
            $custLevel = $maxLevel + 1;
            $addNode([
                'id' => $custNodeId,
                'entity_id' => (string) $customerId,
                'node_type' => 'customer',
                'direction' => 'downstream',
                'level' => $custLevel,
                'label' => (string) ($serial->customer->getAttribute('business_name') ?? $serial->customer->getAttribute('company_name') ?? $serial->customer->getAttribute('name') ?? 'Customer'),
                'sublabel' => $serial->warranty_end_date ? 'Warranty until '.$serial->warranty_end_date->toDateString() : null,
                'compliance_status' => 'released',
                'is_quarantined' => false,
            ]);
            $addEdge($anchor, $custNodeId, 'outbound', [
                'label' => 'Delivered',
                'quantity' => '1',
            ]);
            $maxLevel = max($maxLevel, $custLevel);
        }

        return $maxLevel;
    }

    /**
     * @return array<string, mixed>
     */
    private function formatLotNode(StockLot $lot, string $direction, int $level): array
    {
        $nodeType = match ($lot->lot_level) {
            'finished_good', 'finished' => 'finished_lot',
            'semi_finished', 'sub_assembly', 'intermediate' => 'intermediate_lot',
            default => 'raw_lot',
        };

        return [
            'id' => 'lot:'.$lot->id,
            'entity_id' => (string) $lot->id,
            'node_type' => $nodeType,
            'direction' => $direction,
            'level' => $level,
            'label' => $lot->lot_number,
            'sublabel' => $lot->item?->name,
            'sku' => $lot->item?->sku,
            'item_name' => $lot->item?->name,
            'lot_number' => $lot->lot_number,
            'serial_number' => null,
            'compliance_status' => $lot->effectiveComplianceStatus(),
            'is_quarantined' => (bool) $lot->is_quarantined,
            'block_reason' => $lot->block_reason,
            'quantity' => null,
            'uom' => $lot->item !== null ? (string) ($lot->item->uom ?? 'PCE') : 'PCE',
            'date' => ($lot->production_date ?? $lot->manufacturing_date ?? $lot->received_at)?->toDateString(),
            'expiration_date' => $lot->expiration_date?->toDateString(),
            'coa_reference' => $lot->coa_reference,
            'has_coa' => $lot->coa_document_path !== null,
            'document_number' => $lot->lot_number,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function formatSerialNode(StockSerialNumber $serial, string $direction, int $level): array
    {
        return [
            'id' => 'serial:'.$serial->id,
            'entity_id' => (string) $serial->id,
            'node_type' => 'serial',
            'direction' => $direction,
            'level' => $level,
            'label' => $serial->serial_number,
            'sublabel' => $serial->item?->name,
            'sku' => $serial->item?->sku,
            'item_name' => $serial->item?->name,
            'lot_number' => $serial->lot?->lot_number,
            'serial_number' => $serial->serial_number,
            'compliance_status' => $serial->compliance_status ?: 'released',
            'is_quarantined' => $serial->isRestricted(),
            'block_reason' => $serial->block_reason,
            'quantity' => '1',
            'uom' => $serial->item !== null ? (string) ($serial->item->uom ?? 'PCE') : 'PCE',
            'date' => $serial->warranty_start_date?->toDateString(),
            'expiration_date' => $serial->warranty_end_date?->toDateString(),
            'lifecycle_status' => $serial->status,
            'document_number' => $serial->serial_number,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function formatDdtNode(DeliveryNote $note, string $direction, int $level): array
    {
        return [
            'id' => 'ddt:'.$note->id,
            'entity_id' => (string) $note->id,
            'node_type' => 'delivery_note',
            'direction' => $direction,
            'level' => $level,
            'label' => (string) $note->ddt_number,
            'sublabel' => $note->contact !== null ? (string) ($note->contact->getAttribute('business_name') ?? $note->contact->getAttribute('company_name') ?? $note->contact->getAttribute('name') ?? 'Sales DDT') : 'Sales DDT',
            'compliance_status' => 'released',
            'is_quarantined' => false,
            'date' => $note->date->toDateString(),
            'document_number' => (string) $note->ddt_number,
        ];
    }

    /**
     * @param  array<string, bool>  $path  the lots above this node, so a damaged chain cannot loop
     * @return array<string, mixed>
     */
    private function node(StockLot $lot, ?StockLotLink $via, string $direction, array $path, int $depth): array
    {
        $lot->loadMissing(['item', 'supplier', 'serialNumbers']);

        $links = $depth >= self::MAX_DEPTH ? collect() : StockLotLink::query()
            ->where($direction === 'component' ? 'lot_id' : 'component_lot_id', $lot->id)
            ->with($direction === 'component' ? 'componentLot.item' : 'lot.item')
            ->orderBy('id')
            ->get();

        $children = [];
        foreach ($links as $link) {
            $next = $direction === 'component' ? $link->componentLot : $link->lot;

            if ($next === null || isset($path[(string) $next->id])) {
                continue;
            }

            $children[] = $this->node($next, $link, $direction, $path + [(string) $next->id => true], $depth + 1);
        }

        return [
            'lot_id' => (string) $lot->id,
            'lot_number' => $lot->lot_number,
            'lot_level' => $lot->lot_level,
            'stock_item_id' => (string) $lot->stock_item_id,
            'sku' => $lot->item?->sku,
            'item_name' => $lot->item?->name,
            'supplier_id' => $lot->supplier_id,
            'supplier_name' => $lot->supplier !== null ? ($lot->supplier->getAttribute('business_name') ?? $lot->supplier->getAttribute('company_name') ?? $lot->supplier->getAttribute('name')) : null,
            'supplier_lot_number' => $lot->supplier_lot_number,
            'manufacturing_date' => $lot->manufacturing_date?->toDateString(),
            'production_date' => ($lot->production_date ?? $lot->manufacturing_date)?->toDateString(),
            'expiration_date' => $lot->expiration_date?->toDateString(),
            'received_at' => $lot->received_at?->toDateString(),
            'is_quarantined' => (bool) $lot->is_quarantined,
            'compliance_status' => $lot->effectiveComplianceStatus(),
            'block_reason' => $lot->block_reason,
            'coa_reference' => $lot->coa_reference,
            'has_coa' => $lot->coa_document_path !== null,
            'quantity_consumed' => $via?->quantity_consumed,
            'production_order_id' => $via?->production_order_id,
            'serials' => $lot->serialNumbers->map(static fn (StockSerialNumber $s): array => [
                'serial_id' => (string) $s->id,
                'serial_number' => $s->serial_number,
                'status' => $s->status,
                'compliance_status' => $s->compliance_status ?: 'released',
            ])->values()->all(),
            'deliveries' => $direction === 'derived' ? $this->deliveriesOf($lot) : [],
            'lots' => $children,
        ];
    }

    /**
     * @return list<array{delivery_note_id: string, ddt_number: string, contact_id: string, date: string, quantity: string}>
     */
    private function deliveriesOf(StockLot $lot): array
    {
        $productId = $lot->item?->product_id;

        if ($productId === null) {
            return [];
        }

        return DB::table('delivery_note_items as i')
            ->join('delivery_notes as n', 'n.id', '=', 'i.delivery_note_id')
            ->where('n.tenant_id', $lot->tenant_id)
            ->where('i.product_id', $productId)
            ->where('i.batch_number', $lot->lot_number)
            ->whereNull('n.deleted_at')
            ->orderBy('n.date')
            ->get(['n.id', 'n.ddt_number', 'n.contact_id', 'n.date', 'i.quantity'])
            ->map(static fn (object $row): array => [
                'delivery_note_id' => (string) $row->id,
                'ddt_number' => (string) $row->ddt_number,
                'contact_id' => (string) $row->contact_id,
                'date' => (string) $row->date,
                'quantity' => (string) $row->quantity,
            ])
            ->all();
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function deliveriesWithInvoices(StockLot $lot): array
    {
        $productId = $lot->item?->product_id;
        if ($productId === null) {
            return [];
        }

        $rows = DB::table('delivery_note_items as i')
            ->join('delivery_notes as n', 'n.id', '=', 'i.delivery_note_id')
            ->leftJoin('contacts as c', 'c.id', '=', 'n.contact_id')
            ->where('n.tenant_id', $lot->tenant_id)
            ->where('i.product_id', $productId)
            ->where('i.batch_number', $lot->lot_number)
            ->whereNull('n.deleted_at')
            ->orderBy('n.date')
            ->get([
                'n.id as delivery_note_id',
                'n.ddt_number',
                'n.contact_id',
                'n.date',
                'i.quantity',
                'c.company_name',
                'c.first_name',
                'c.last_name',
                'c.vat_number',
            ]);

        // The invoice of a delivery note is the one that points at it (`invoices.delivery_note_id`).
        $invoices = $rows->isNotEmpty() && Schema::hasTable('invoices')
            ? DB::table('invoices')
                ->where('tenant_id', $lot->tenant_id)
                ->whereIn('delivery_note_id', $rows->pluck('delivery_note_id')->unique()->values()->all())
                ->whereNull('deleted_at')
                ->orderBy('date')
                ->get(['id', 'invoice_number', 'date', 'delivery_note_id'])
                ->unique('delivery_note_id')
                ->keyBy('delivery_note_id')
            : collect();

        return $rows->map(static function (object $row) use ($invoices): array {
            $inv = $invoices->get($row->delivery_note_id);
            $personName = trim(((string) $row->first_name).' '.((string) $row->last_name));

            return [
                'delivery_note_id' => (string) $row->delivery_note_id,
                'ddt_number' => (string) $row->ddt_number,
                'contact_id' => (string) $row->contact_id,
                'customer_name' => $row->company_name ?: ($personName !== '' ? $personName : 'Customer'),
                'customer_vat' => $row->vat_number,
                'date' => substr((string) $row->date, 0, 10),
                'quantity' => Quantity::of((string) $row->quantity),
                'invoice_id' => $inv !== null ? (string) $inv->id : null,
                'invoice_number' => $inv->invoice_number ?? null,
                'invoice_date' => isset($inv->date) ? substr((string) $inv->date, 0, 10) : null,
            ];
        })->all();
    }

    private function reaches(StockLot $from, string $targetLotId): bool
    {
        $frontier = [(string) $from->id];
        $seen = [];

        for ($depth = 0; $frontier !== [] && $depth < self::MAX_DEPTH; $depth++) {
            $next = StockLotLink::query()
                ->whereIn('lot_id', $frontier)
                ->pluck('component_lot_id')
                ->map(static fn ($id): string => (string) $id)
                ->all();

            if (Schema::hasTable('stock_traceability_links')) {
                $edgeNext = StockTraceabilityLink::query()
                    ->whereIn('child_lot_id', $frontier)
                    ->whereNotNull('parent_lot_id')
                    ->pluck('parent_lot_id')
                    ->map(static fn ($id): string => (string) $id)
                    ->all();
                $next = array_merge($next, $edgeNext);
            }

            if (in_array($targetLotId, $next, true)) {
                return true;
            }

            $seen += array_flip($frontier);
            $frontier = array_values(array_filter(array_unique($next), static fn (string $id): bool => ! isset($seen[$id])));
        }

        return false;
    }

    private function serialReaches(string $fromSerialId, string $targetSerialId): bool
    {
        if (! Schema::hasTable('stock_traceability_links')) {
            return false;
        }

        $frontier = [$fromSerialId];
        $seen = [];

        for ($depth = 0; $frontier !== [] && $depth < self::MAX_DEPTH; $depth++) {
            $next = StockTraceabilityLink::query()
                ->whereIn('child_serial_id', $frontier)
                ->whereNotNull('parent_serial_id')
                ->pluck('parent_serial_id')
                ->map(static fn ($id): string => (string) $id)
                ->all();

            if (in_array($targetSerialId, $next, true)) {
                return true;
            }

            $seen += array_flip($frontier);
            $frontier = array_values(array_filter(array_unique($next), static fn (string $id): bool => ! isset($seen[$id])));
        }

        return false;
    }
}
