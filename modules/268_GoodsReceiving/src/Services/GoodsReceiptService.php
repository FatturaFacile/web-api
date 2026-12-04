<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use App\Enums\PurchaseOrderStatus;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GoodsReceiving\Enums\PackageCondition;
use Modules\GoodsReceiving\Enums\QualityStatus;
use Modules\GoodsReceiving\Enums\ReceiptStatus;
use Modules\GoodsReceiving\Enums\ToleranceStatus;
use Modules\GoodsReceiving\Exceptions\GoodsReceivingException;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Models\GoodsReceiptLine;
use Modules\GoodsReceiving\Models\GoodsReceiptTracking;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Inventory\Services\SupplierReceiptStockService;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Services\ProcurementNumberingService;
use Modules\Procurement\Support\Decimal;

/**
 * The goods receipt draft: header, lines and technical characteristics, validated against the purchase order (open quantity, tolerance, lot / serial /
 * expiry rules, storage locations of the receiving warehouse) and the buyer authorisation of an out-of-tolerance delivery. Stock moves only when the
 * receipt is posted (GoodsReceiptPostingService).
 */
final readonly class GoodsReceiptService
{
    private const array SortableColumns = ['physical_arrival_date', 'receipt_number', 'supplier_ddt_number', 'status', 'created_at'];

    public function __construct(
        private ProcurementNumberingService $numbering,
        private SupplierReceiptStockService $stock,
        private OrderLineItemIndex $items,
        private ToleranceResolver $tolerances,
        private QualityGate $quality,
        private TrackingValidator $tracking,
        private TenantContext $tenant,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, GoodsReceipt>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $sort = (string) ($filters['sort'] ?? '-physical_arrival_date');
        $column = ltrim($sort, '-');
        $column = in_array($column, self::SortableColumns, true) ? $column : 'physical_arrival_date';

        $page = GoodsReceipt::query()
            ->with('purchaseOrder.supplier')
            ->withCount('lines')
            ->withExists(['lines as has_quality_control' => static fn (Builder $line) => $line->where('requires_quality_control', true)])
            ->when(! empty($filters['receipt_number']), static fn (Builder $query) => $query->whereRaw('LOWER(receipt_number) LIKE ?', ['%'.mb_strtolower((string) $filters['receipt_number']).'%']))
            ->when(! empty($filters['supplier_ddt_number']), static fn (Builder $query) => $query->whereRaw('LOWER(supplier_ddt_number) LIKE ?', ['%'.mb_strtolower((string) $filters['supplier_ddt_number']).'%']))
            ->when(! empty($filters['po_number']), static function (Builder $query) use ($filters): void {
                $like = '%'.mb_strtolower((string) $filters['po_number']).'%';
                $query->whereHas('purchaseOrder', static fn (Builder $order) => $order->whereRaw('LOWER(po_number) LIKE ?', [$like])->orWhereRaw('LOWER(order_number) LIKE ?', [$like]));
            })
            ->when(! empty($filters['supplier_id']), static fn (Builder $query) => $query->where('supplier_id', (string) $filters['supplier_id']))
            ->when(! empty($filters['warehouse_id']), static fn (Builder $query) => $query->where('warehouse_id', (string) $filters['warehouse_id']))
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('status', (string) $filters['status']))
            ->when(! empty($filters['package_condition']), static fn (Builder $query) => $query->where('package_condition', (string) $filters['package_condition']))
            ->when(! empty($filters['arrival_from']), static fn (Builder $query) => $query->whereDate('physical_arrival_date', '>=', (string) $filters['arrival_from']))
            ->when(! empty($filters['arrival_to']), static fn (Builder $query) => $query->whereDate('physical_arrival_date', '<=', (string) $filters['arrival_to']))
            ->orderBy($column, str_starts_with($sort, '-') ? 'desc' : 'asc')
            ->orderBy('id')
            ->paginate($perPage);

        $this->decorate($page->getCollection());

        return $page;
    }

    /**
     * @throws GoodsReceivingException
     */
    public function find(string $id): GoodsReceipt
    {
        $receipt = GoodsReceipt::query()->with(['lines.tracking'])->withCount('lines')->whereKey($id)->first();

        if ($receipt === null) {
            throw GoodsReceivingException::because('receipt_not_found', [], 404);
        }

        $this->decorate(new Collection([$receipt]));

        return $receipt;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): GoodsReceipt
    {
        $tenantId = (string) $this->tenant->getTenantId();

        return DB::transaction(function () use ($data, $userId, $tenantId): GoodsReceipt {
            $receipt = new GoodsReceipt([
                'tenant_id' => $tenantId,
                'receipt_number' => $this->numbering->next('goods_receiving', $tenantId, (string) $data['physical_arrival_date']),
                'status' => ReceiptStatus::Draft,
                'created_by' => $userId,
            ]);

            $this->fill($receipt, $data, $tenantId);

            return $this->find((string) $receipt->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws GoodsReceivingException when the receipt is no longer a draft
     */
    public function update(string $id, array $data): GoodsReceipt
    {
        $tenantId = (string) $this->tenant->getTenantId();

        return DB::transaction(function () use ($id, $data, $tenantId): GoodsReceipt {
            $receipt = $this->lockDraft($id);

            // The authorisation of a buyer covers the quantities he saw: any change starts the check again.
            $receipt->forceFill([
                'tolerance_decision' => null, 'tolerance_approved_by' => null, 'tolerance_approved_at' => null, 'tolerance_approval_notes' => null,
                'tolerance_rejected_by' => null, 'tolerance_rejected_at' => null, 'tolerance_rejection_notes' => null,
            ]);

            $this->purge($receipt);
            $this->fill($receipt, $data, $tenantId);

            return $this->find($id);
        });
    }

    /**
     * @throws GoodsReceivingException when the receipt is no longer a draft
     */
    public function destroy(string $id): void
    {
        DB::transaction(function () use ($id): void {
            $receipt = $this->lockDraft($id);
            $this->purge($receipt);
            $receipt->delete();
        });
    }

    /**
     * @throws GoodsReceivingException when the receipt is posted
     */
    public function cancel(string $id): GoodsReceipt
    {
        return DB::transaction(function () use ($id): GoodsReceipt {
            $receipt = GoodsReceipt::query()->whereKey($id)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);

            if (! in_array($receipt->status, [ReceiptStatus::Draft, ReceiptStatus::PendingToleranceApproval], true)) {
                throw GoodsReceivingException::because('receipt_not_draft', ['status' => $receipt->status->value], 409);
            }

            $receipt->update(['status' => ReceiptStatus::Cancelled]);

            return $this->find($id);
        });
    }

    /**
     * A buyer authorises the out-of-tolerance delivery: the blocked lines read `approved_override` and the receiver can post.
     *
     * @throws GoodsReceivingException
     */
    public function approveTolerance(string $id, string $approverId, string $notes): GoodsReceipt
    {
        return DB::transaction(function () use ($id, $approverId, $notes): GoodsReceipt {
            $receipt = $this->lockPendingTolerance($id);

            if ((string) $receipt->created_by === $approverId) {
                throw GoodsReceivingException::because('tolerance_self_approval', [], 403);
            }

            GoodsReceiptLine::query()->where('goods_receipt_id', $receipt->id)
                ->whereIn('tolerance_status', [ToleranceStatus::OverToleranceBlocked->value, ToleranceStatus::UnderToleranceBlocked->value])
                ->update(['tolerance_status' => ToleranceStatus::ApprovedOverride->value]);

            $receipt->update([
                'status' => ReceiptStatus::Draft,
                'tolerance_decision' => 'approved',
                'tolerance_approved_by' => $approverId,
                'tolerance_approved_at' => now(),
                'tolerance_approval_notes' => $notes,
                'tolerance_rejected_by' => null, 'tolerance_rejected_at' => null, 'tolerance_rejection_notes' => null,
            ]);

            return $this->find($id);
        });
    }

    /**
     * The buyer refuses the surplus or shortfall: the receipt goes back to the receiver, who corrects the quantities.
     *
     * @throws GoodsReceivingException
     */
    public function rejectTolerance(string $id, string $approverId, string $notes): GoodsReceipt
    {
        return DB::transaction(function () use ($id, $approverId, $notes): GoodsReceipt {
            $receipt = $this->lockPendingTolerance($id);

            $receipt->update([
                'status' => ReceiptStatus::Draft,
                'tolerance_decision' => 'rejected',
                'tolerance_rejected_by' => $approverId,
                'tolerance_rejected_at' => now(),
                'tolerance_rejection_notes' => $notes,
                'tolerance_approved_by' => null, 'tolerance_approved_at' => null, 'tolerance_approval_notes' => null,
            ]);

            return $this->find($id);
        });
    }

    /**
     * Adds the display names the resources need (supplier, warehouse, order number, approver) without a query per row.
     *
     * @param  Collection<int, GoodsReceipt>  $receipts
     */
    public function decorate(Collection $receipts): void
    {
        if ($receipts->isEmpty()) {
            return;
        }

        $receipts->loadMissing('purchaseOrder.supplier');

        $warehouses = Warehouse::query()->whereIn('id', $receipts->pluck('warehouse_id')->filter()->unique()->all())->pluck('name', 'id');
        $users = User::query()->whereIn('id', $receipts->pluck('tolerance_approved_by')->filter()->unique()->all())->pluck('name', 'id');

        foreach ($receipts as $receipt) {
            $order = $receipt->purchaseOrder;
            $receipt->setAttribute('purchase_order_number', $order !== null ? (string) ($order->po_number ?? $order->order_number) : null);
            $receipt->setAttribute('supplier_name', $order?->supplier?->company_name);
            $receipt->setAttribute('warehouse_name', $receipt->warehouse_id !== null ? $warehouses->get($receipt->warehouse_id) : null);
            $receipt->setAttribute('approver_name', $receipt->tolerance_approved_by !== null ? $users->get($receipt->tolerance_approved_by) : null);
        }

        $this->decorateLines($receipts);
    }

    /**
     * Item, description, location codes and tracking requirements of the loaded lines, in a handful of queries.
     *
     * @param  Collection<int, GoodsReceipt>  $receipts
     */
    private function decorateLines(Collection $receipts): void
    {
        $lines = $receipts->flatMap(static fn (GoodsReceipt $receipt) => $receipt->relationLoaded('lines') ? $receipt->lines : []);

        if ($lines->isEmpty()) {
            return;
        }

        $locationIds = $lines->flatMap(static fn (GoodsReceiptLine $line) => [$line->destination_location_id, ...$line->tracking->pluck('storage_location_id')->all()])->filter()->unique()->all();
        $codes = $locationIds === [] ? [] : DB::table('warehouse_bins')->whereIn('id', $locationIds)->pluck('code', 'id')->all();
        $items = StockItem::query()->whereIn('id', $lines->pluck('item_id')->filter()->unique()->all())->get()->keyBy('id');
        $descriptions = DB::table('purchase_order_lines')->whereIn('id', $lines->pluck('purchase_order_line_id')->unique()->all())->pluck('description', 'id')->all();

        foreach ($lines as $line) {
            $item = $line->item_id !== null ? $items->get($line->item_id) : null;
            $line->setAttribute('item_sku', $item?->sku);
            $line->setAttribute('description', $descriptions[$line->purchase_order_line_id] ?? $item?->name);
            $line->setAttribute('destination_location_code', $line->destination_location_id !== null ? ($codes[$line->destination_location_id] ?? null) : null);
            $line->setAttribute('tracking_requirements', TrackingValidator::requirements($item));

            foreach ($line->tracking as $entry) {
                $entry->setAttribute('storage_location_code', $entry->storage_location_id !== null ? ($codes[$entry->storage_location_id] ?? null) : null);
            }
        }
    }

    /**
     * @throws GoodsReceivingException
     */
    private function lockDraft(string $id): GoodsReceipt
    {
        $receipt = GoodsReceipt::query()->whereKey($id)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);

        if ($receipt->status !== ReceiptStatus::Draft) {
            throw GoodsReceivingException::because('receipt_not_draft', ['status' => $receipt->status->value], 409);
        }

        return $receipt;
    }

    /**
     * @throws GoodsReceivingException
     */
    private function lockPendingTolerance(string $id): GoodsReceipt
    {
        $receipt = GoodsReceipt::query()->whereKey($id)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);

        if ($receipt->status !== ReceiptStatus::PendingToleranceApproval) {
            throw GoodsReceivingException::because('receipt_not_pending_tolerance', ['status' => $receipt->status->value], 409);
        }

        return $receipt;
    }

    private function purge(GoodsReceipt $receipt): void
    {
        $lineIds = GoodsReceiptLine::query()->where('goods_receipt_id', $receipt->id)->pluck('id')->all();

        if ($lineIds !== []) {
            GoodsReceiptTracking::query()->whereIn('goods_receipt_line_id', $lineIds)->forceDelete();
            GoodsReceiptLine::query()->whereIn('id', $lineIds)->forceDelete();
        }
    }

    /**
     * Validates the payload against the order and writes header, lines and tracking of the draft.
     *
     * @param  array<string, mixed>  $data
     */
    private function fill(GoodsReceipt $receipt, array $data, string $tenantId): void
    {
        $order = PurchaseOrder::query()->whereKey((string) $data['purchase_order_id'])->first();

        if ($order === null || ! in_array((string) $order->status, PurchaseOrderStatus::receivableValues(), true)) {
            throw GoodsReceivingException::because('po_not_receivable', ['status' => (string) ($order->status ?? 'missing')], 409);
        }

        $warehouse = $this->stock->warehouseFor($tenantId, isset($data['warehouse_id']) ? (string) $data['warehouse_id'] : null);

        if ($warehouse === null) {
            throw GoodsReceivingException::because('warehouse_required');
        }

        $condition = PackageCondition::from((string) ($data['package_condition'] ?? PackageCondition::Intact->value));

        if ($condition !== PackageCondition::Intact && trim((string) ($data['package_condition_notes'] ?? '')) === '') {
            throw GoodsReceivingException::because('package_notes_required');
        }

        $lines = array_values((array) ($data['lines'] ?? []));

        if ($lines === []) {
            throw GoodsReceivingException::because('receipt_has_no_lines');
        }

        $orderLines = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->get()->keyBy('id');
        $itemByLine = $this->items->forLines($orderLines->values(), $tenantId);
        $this->assertLocations($lines, $warehouse);

        $receipt->forceFill([
            'tenant_id' => $tenantId,
            'purchase_order_id' => $order->id,
            'supplier_id' => $order->supplier_id,
            'warehouse_id' => $warehouse->id,
            'supplier_ddt_number' => (string) $data['supplier_ddt_number'],
            'supplier_ddt_date' => $data['supplier_ddt_date'] ?? null,
            'physical_arrival_date' => $data['physical_arrival_date'],
            'carrier_name' => $data['carrier_name'] ?? null,
            'tracking_number' => $data['tracking_number'] ?? null,
            'package_count' => (int) ($data['package_count'] ?? 1),
            'package_condition' => $condition,
            'package_condition_notes' => $data['package_condition_notes'] ?? null,
            'notes' => $data['notes'] ?? null,
        ])->save();

        $warnings = [];
        $seen = [];

        foreach ($lines as $index => $payload) {
            $orderLine = $orderLines->get((string) $payload['purchase_order_line_id']);

            if ($orderLine === null) {
                throw GoodsReceivingException::because('line_not_in_order', ['line' => $index + 1]);
            }

            if (isset($seen[(string) $orderLine->id])) {
                throw GoodsReceivingException::because('line_duplicate', ['line' => $index + 1]);
            }

            $seen[(string) $orderLine->id] = true;
            $line = $this->writeLine($receipt, $order, $orderLine, $itemByLine[(string) $orderLine->id] ?? null, $payload, $index + 1, $tenantId);

            if ($line->tolerance_status->isBlocked() || $line->tolerance_status->isWarning()) {
                $warnings[] = $this->warning($line);
            }
        }

        $receipt->forceFill(['tolerance_warnings' => $warnings === [] ? null : $warnings])->save();
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function writeLine(GoodsReceipt $receipt, PurchaseOrder $order, PurchaseOrderLine $orderLine, ?StockItem $item, array $payload, int $number, string $tenantId): GoodsReceiptLine
    {
        $received = Decimal::of($payload['received_quantity'] ?? '0', 4);
        $rejected = Decimal::of($payload['rejected_quantity'] ?? '0', 4);

        if (! Decimal::isPositive($received) || Decimal::cmp($rejected, '0', 4) < 0 || Decimal::cmp($rejected, $received, 4) > 0) {
            throw GoodsReceivingException::because('quantity_invalid', ['line' => $number]);
        }

        $net = Decimal::sub($received, $rejected, 4);
        $entries = array_values((array) ($payload['tracking'] ?? []));
        $this->tracking->validate($item, $entries, $net, $number);

        $ordered = Decimal::sub((string) $orderLine->quantity_ordered, (string) $orderLine->quantity_cancelled, 4);
        $previously = Decimal::of($orderLine->quantity_received, 4);
        $final = (bool) ($payload['is_final_delivery'] ?? false);
        $tolerance = $this->tolerances->resolve($tenantId, (string) $orderLine->id, $item?->id !== null ? (string) $item->id : null, (string) $order->supplier_id);
        $evaluation = ToleranceEvaluator::evaluate($ordered, $previously, $received, $rejected, $tolerance['over'], $tolerance['under'], $tolerance['mode'], $final);
        $quality = $this->quality->requiresInspection($item, (string) $order->supplier_id);

        $line = GoodsReceiptLine::query()->create([
            'tenant_id' => $tenantId,
            'goods_receipt_id' => $receipt->id,
            'purchase_order_line_id' => $orderLine->id,
            'line_number' => (int) $orderLine->line_number,
            'item_id' => $item?->id,
            'ordered_quantity' => $ordered,
            'previously_received_quantity' => $previously,
            'received_quantity' => $received,
            'accepted_quantity' => $quality ? '0.0000' : $net,
            'quarantined_quantity' => $quality ? $net : '0.0000',
            'rejected_quantity' => $rejected,
            'unit_of_measure' => (string) $orderLine->uom,
            'tolerance_status' => $evaluation['status'],
            'variance_pct' => $evaluation['variance_pct'],
            'over_delivery_pct_applied' => $tolerance['over'],
            'under_delivery_pct_applied' => $tolerance['under'],
            'enforcement_mode' => $tolerance['mode'],
            'is_final_delivery' => $final,
            'requires_quality_control' => $quality,
            'quality_status' => $quality ? QualityStatus::PendingInspection : QualityStatus::NotRequired,
            'destination_location_id' => $payload['destination_location_id'] ?? null,
            'notes' => $payload['notes'] ?? null,
        ]);

        foreach ($entries as $entry) {
            GoodsReceiptTracking::query()->create([
                'tenant_id' => $tenantId,
                'goods_receipt_line_id' => $line->id,
                'lot_number' => ($entry['lot_number'] ?? '') !== '' ? trim((string) $entry['lot_number']) : null,
                'serial_number' => ($entry['serial_number'] ?? '') !== '' ? trim((string) $entry['serial_number']) : null,
                'expiration_date' => ($entry['expiration_date'] ?? '') !== '' ? $entry['expiration_date'] : null,
                'manufacturing_date' => ($entry['manufacturing_date'] ?? '') !== '' ? $entry['manufacturing_date'] : null,
                'quantity' => Decimal::of($entry['quantity'] ?? '1', 4),
                'storage_location_id' => $entry['storage_location_id'] ?? null,
            ]);
        }

        return $line;
    }

    /**
     * @return array<string, mixed>
     */
    public function warning(GoodsReceiptLine $line): array
    {
        $over = str_starts_with($line->tolerance_status->value, 'over');

        return [
            'purchase_order_line_id' => (string) $line->purchase_order_line_id,
            'line_number' => (int) $line->line_number,
            'status' => $line->tolerance_status->value,
            'variance_pct' => Decimal::of($line->variance_pct, 2),
            'allowed_pct' => Decimal::of($over ? $line->over_delivery_pct_applied : $line->under_delivery_pct_applied, 2),
        ];
    }

    /**
     * Every location named by the lines must be a bin of the receiving warehouse.
     *
     * @param  list<array<string, mixed>>  $lines
     */
    private function assertLocations(array $lines, Warehouse $warehouse): void
    {
        $ids = [];

        foreach ($lines as $line) {
            $ids[] = $line['destination_location_id'] ?? null;

            foreach ((array) ($line['tracking'] ?? []) as $entry) {
                $ids[] = $entry['storage_location_id'] ?? null;
            }
        }

        $ids = array_values(array_unique(array_filter($ids, static fn (mixed $id): bool => is_string($id) && $id !== '')));

        if ($ids === []) {
            return;
        }

        $valid = WarehouseBin::query()
            ->whereIn('id', $ids)
            ->whereHas('rack.aisle.zone', static fn (Builder $zone) => $zone->where('warehouse_id', $warehouse->id))
            ->pluck('id')
            ->map(static fn (mixed $id): string => (string) $id)
            ->all();

        $invalid = array_values(array_diff($ids, $valid));

        if ($invalid !== []) {
            throw GoodsReceivingException::because('location_wrong_warehouse', ['location' => $invalid[0]]);
        }
    }
}
