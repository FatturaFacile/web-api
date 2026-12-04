<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use App\Enums\PurchaseOrderStatus;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GoodsReceiving\Enums\QualityStatus;
use Modules\GoodsReceiving\Enums\ReceiptStatus;
use Modules\GoodsReceiving\Exceptions\GoodsReceivingException;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Models\GoodsReceiptLine;
use Modules\GoodsReceiving\Models\GoodsReceiptTracking;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockLot;
use Modules\Procurement\Contracts\ProcurementServiceInterface;
use Modules\Procurement\DTOs\ProcessGoodsReceiptDTO;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Support\Decimal;

/**
 * Posts a goods receipt. The tolerances are checked again on the live order balance: a delivery held for a buyer stays unposted
 * (`pending_tolerance_approval`). Otherwise the goods enter the stock ledger through the procurement receipt (GR/IR accrual, order status, events):
 * one receipt for the free stock and one for the goods that go to quarantine until the incoming inspection, one procurement line per lot / location group
 * or serial group. Lot dates are written on the stock lots and the internal goods receipt voucher is stamped.
 */
final readonly class GoodsReceiptPostingService
{
    public function __construct(
        private ProcurementServiceInterface $procurement,
        private OrderLineItemIndex $items,
        private ToleranceResolver $tolerances,
        private QualityGate $quality,
        private TrackingValidator $tracking,
        private GoodsReceiptService $receipts,
        private InspectionLinker $inspections,
        private TenantContext $tenant,
    ) {}

    /**
     * @throws GoodsReceivingException
     */
    public function post(string $id, string $userId): GoodsReceipt
    {
        $tenantId = (string) $this->tenant->getTenantId();

        return DB::transaction(function () use ($id, $userId, $tenantId): GoodsReceipt {
            $receipt = GoodsReceipt::query()->whereKey($id)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);

            if ($receipt->status !== ReceiptStatus::Draft) {
                throw GoodsReceivingException::because('receipt_not_draft', ['status' => $receipt->status->value], 409);
            }

            /** @var Collection<int, GoodsReceiptLine> $lines */
            $lines = GoodsReceiptLine::query()->with('tracking')->where('goods_receipt_id', $receipt->id)->orderBy('line_number')->orderBy('id')->get();

            if ($lines->isEmpty()) {
                throw GoodsReceivingException::because('receipt_has_no_lines');
            }

            $order = PurchaseOrder::query()->whereKey($receipt->purchase_order_id)->lockForUpdate()->firstOrFail();

            if (! in_array((string) $order->status, PurchaseOrderStatus::receivableValues(), true)) {
                throw GoodsReceivingException::because('po_not_receivable', ['status' => (string) $order->status], 409);
            }

            $orderLines = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->lockForUpdate()->get()->keyBy('id');
            $itemByLine = $this->items->forLines($orderLines->values(), $tenantId);

            if ($this->evaluate($receipt, $order, $lines, $orderLines, $itemByLine, $tenantId)) {
                return $this->receipts->find($id);
            }

            $free = [];
            $quarantine = [];

            foreach ($lines as $line) {
                $item = $itemByLine[(string) $line->purchase_order_line_id] ?? null;
                $net = Decimal::sub((string) $line->received_quantity, (string) $line->rejected_quantity, 4);
                $entries = $line->tracking->map(static fn (GoodsReceiptTracking $row): array => $row->only(['lot_number', 'serial_number', 'expiration_date', 'quantity']))->all();
                $this->tracking->validate($item, $entries, $net, (int) $line->line_number);

                foreach ($this->procurementLines($line) as $procurementLine) {
                    if ($line->requires_quality_control) {
                        $quarantine[] = $procurementLine;
                    } else {
                        $free[] = $procurementLine;
                    }
                }
            }

            $receiptIds = [];

            foreach ([[$free, false], [$quarantine, true]] as [$procurementLines, $inspection]) {
                if ($procurementLines === []) {
                    continue;
                }

                $purchaseReceipt = $this->procurement->processGoodsReceipt(new ProcessGoodsReceiptDTO(
                    purchaseOrderId: (string) $order->id,
                    supplierDeliveryNoteRef: $receipt->supplier_ddt_number,
                    receivedDate: $receipt->physical_arrival_date->toDateString(),
                    receivedByUserId: $userId,
                    lines: $procurementLines,
                    warehouseId: $receipt->warehouse_id,
                    notes: $receipt->receipt_number.($receipt->notes !== null ? ' — '.$receipt->notes : ''),
                    tenantId: $tenantId,
                    inspectionRequired: $inspection,
                    // The tolerance was decided above (and by the buyer when it blocked): the procurement check must not refuse it again.
                    overToleranceApproved: true,
                ));

                $receiptIds[] = (string) $purchaseReceipt->id;
                $this->bookResult($lines, $purchaseReceipt, $inspection);
            }

            $pending = $lines->contains(static fn (GoodsReceiptLine $line): bool => $line->requires_quality_control);

            $receipt->forceFill([
                'status' => $pending ? ReceiptStatus::InQualityInspection : ReceiptStatus::Posted,
                'posted_at' => now(),
                'posted_by' => $userId,
                'purchase_receipt_ids' => $receiptIds,
                'internal_voucher_generated_at' => now(),
            ])->save();

            foreach ($lines->fresh() ?? [] as $line) {
                $this->inspections->link($line);
            }

            return $this->receipts->find($id);
        });
    }

    /**
     * Re-evaluates the tolerance of every line on the live order balance. Returns true (and holds the receipt) when a line is blocked without
     * the authorisation of a buyer.
     *
     * @param  Collection<int, GoodsReceiptLine>  $lines
     * @param  \Illuminate\Support\Collection<string, PurchaseOrderLine>  $orderLines
     * @param  array<string, StockItem|null>  $itemByLine
     */
    private function evaluate(GoodsReceipt $receipt, PurchaseOrder $order, Collection $lines, \Illuminate\Support\Collection $orderLines, array $itemByLine, string $tenantId): bool
    {
        $authorised = $receipt->tolerance_decision === 'approved';
        $warnings = [];
        $held = false;

        foreach ($lines as $line) {
            $orderLine = $orderLines->get((string) $line->purchase_order_line_id) ?? throw GoodsReceivingException::because('line_not_in_order', ['line' => $line->line_number]);
            $item = $itemByLine[(string) $orderLine->id] ?? null;
            $ordered = Decimal::sub((string) $orderLine->quantity_ordered, (string) $orderLine->quantity_cancelled, 4);
            $previously = Decimal::of($orderLine->quantity_received, 4);
            $tolerance = $this->tolerances->resolve($tenantId, (string) $orderLine->id, $item?->id !== null ? (string) $item->id : null, (string) $order->supplier_id);
            $evaluation = ToleranceEvaluator::evaluate($ordered, $previously, (string) $line->received_quantity, (string) $line->rejected_quantity, $tolerance['over'], $tolerance['under'], $tolerance['mode'], $line->is_final_delivery, $authorised);
            $quality = $this->quality->requiresInspection($item, (string) $order->supplier_id);
            $net = Decimal::sub((string) $line->received_quantity, (string) $line->rejected_quantity, 4);

            $line->forceFill([
                'ordered_quantity' => $ordered,
                'previously_received_quantity' => $previously,
                'tolerance_status' => $evaluation['status'],
                'variance_pct' => $evaluation['variance_pct'],
                'over_delivery_pct_applied' => $tolerance['over'],
                'under_delivery_pct_applied' => $tolerance['under'],
                'enforcement_mode' => $tolerance['mode'],
                'requires_quality_control' => $quality,
                'accepted_quantity' => $quality ? '0.0000' : $net,
                'quarantined_quantity' => $quality ? $net : '0.0000',
                'quality_status' => $quality ? QualityStatus::PendingInspection : QualityStatus::NotRequired,
            ])->save();

            if ($evaluation['status']->isBlocked()) {
                $held = true;
            }

            if ($evaluation['status']->isBlocked() || $evaluation['status']->isWarning()) {
                $warnings[] = $this->receipts->warning($line);
            }
        }

        $receipt->forceFill([
            'tolerance_warnings' => $warnings === [] ? null : $warnings,
            'status' => $held ? ReceiptStatus::PendingToleranceApproval : $receipt->status,
        ])->save();

        return $held;
    }

    /**
     * The procurement lines of a goods line: one per lot and location (or serial group), the rejected quantity on the first, the order line closed by the
     * last one of a final delivery.
     *
     * @return list<array<string, mixed>>
     */
    private function procurementLines(GoodsReceiptLine $line): array
    {
        $rejected = (string) $line->rejected_quantity;
        $groups = [];

        foreach ($line->tracking as $entry) {
            $location = $entry->storage_location_id ?? $line->destination_location_id;
            $key = ($entry->lot_number ?? '').'|'.($location ?? '');
            $groups[$key] ??= ['lot' => $entry->lot_number, 'bin' => $location, 'quantity' => '0', 'serials' => []];
            $groups[$key]['quantity'] = Decimal::add($groups[$key]['quantity'], (string) $entry->quantity, 4);

            if ($entry->serial_number !== null) {
                $groups[$key]['serials'][] = $entry->serial_number;
            }
        }

        if ($groups === []) {
            $groups[] = ['lot' => null, 'bin' => $line->destination_location_id, 'quantity' => Decimal::sub((string) $line->received_quantity, $rejected, 4), 'serials' => []];
        }

        $result = [];
        $last = count($groups) - 1;

        foreach (array_values($groups) as $index => $group) {
            $result[] = [
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'quantity_received' => $index === 0 ? Decimal::add($group['quantity'], $rejected, 4) : $group['quantity'],
                'quantity_accepted' => $group['quantity'],
                'quantity_rejected' => $index === 0 ? $rejected : '0',
                'lot_number' => $group['lot'],
                'serial_numbers' => $group['serials'],
                'warehouse_bin_id' => $group['bin'],
                'rejection_reason' => $index === 0 && Decimal::isPositive($rejected) ? 'goods_receiving_rejected_at_dock' : null,
                'close_line' => $line->is_final_delivery && $index === $last,
            ];
        }

        return $result;
    }

    /**
     * Writes back what the stock ledger did: the procurement lines and bins of every goods line, the lot dates and the forced quarantine location.
     *
     * @param  Collection<int, GoodsReceiptLine>  $lines
     */
    private function bookResult(Collection $lines, PurchaseReceipt $purchaseReceipt, bool $quarantine): void
    {
        $purchaseLines = $purchaseReceipt->lines->groupBy('purchase_order_line_id');

        foreach ($lines as $line) {
            if ($line->requires_quality_control !== $quarantine) {
                continue;
            }

            $booked = $purchaseLines->get((string) $line->purchase_order_line_id) ?? collect();
            $bin = $booked->pluck('warehouse_bin_id')->filter()->first();

            $line->forceFill([
                'purchase_receipt_line_ids' => $booked->pluck('id')->map(static fn (mixed $value): string => (string) $value)->values()->all(),
                'destination_location_id' => $quarantine ? ($bin !== null ? (string) $bin : $line->destination_location_id) : ($line->destination_location_id ?? ($bin !== null ? (string) $bin : null)),
            ])->save();

            foreach ($line->tracking as $entry) {
                $match = $booked->first(static fn ($purchaseLine): bool => ($purchaseLine->lot_number ?? null) === ($entry->lot_number ?? null));
                $location = $match?->warehouse_bin_id;

                if ($quarantine && $location !== null) {
                    $entry->forceFill(['storage_location_id' => (string) $location])->save();
                } elseif ($entry->storage_location_id === null && $location !== null) {
                    $entry->forceFill(['storage_location_id' => (string) $location])->save();
                }

                $this->stampLot($line, $entry);
            }
        }
    }

    private function stampLot(GoodsReceiptLine $line, GoodsReceiptTracking $entry): void
    {
        if ($line->item_id === null || $entry->lot_number === null || ($entry->expiration_date === null && $entry->manufacturing_date === null)) {
            return;
        }

        $lot = StockLot::query()->where('stock_item_id', $line->item_id)->where('lot_number', $entry->lot_number)->first();

        if ($lot === null) {
            return;
        }

        $dates = [];

        if ($entry->expiration_date !== null && $lot->expiration_date === null) {
            $dates['expiration_date'] = $entry->expiration_date->toDateString();
        }

        if ($entry->manufacturing_date !== null && $lot->manufacturing_date === null) {
            $dates['manufacturing_date'] = $entry->manufacturing_date->toDateString();
        }

        if ($dates !== []) {
            $lot->update($dates);
        }
    }
}
