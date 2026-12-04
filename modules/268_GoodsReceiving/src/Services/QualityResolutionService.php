<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\GoodsReceiving\Enums\QualityOutcome;
use Modules\GoodsReceiving\Enums\QualityStatus;
use Modules\GoodsReceiving\Enums\ReceiptStatus;
use Modules\GoodsReceiving\Exceptions\GoodsReceivingException;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Models\GoodsReceiptLine;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Services\QualityInspectionService;
use Modules\Procurement\Support\Decimal;

/**
 * Outcome of the incoming inspection of a quarantined line, once for the whole line:
 * - approve: the quantity moves from quarantine to the receiving (unrestricted) location;
 * - downgrade: the quantity moves to the secondary location chosen for downgraded goods;
 * - reject_return: the goods stay in quarantine, flagged for the supplier return / debit note.
 * A quantity below the quarantined one releases that part and flags the rest for return. The release goes through the procurement inspection service,
 * which moves the stock on the single ledger; a mandatory inspection of the quality module must be closed (passed or conceded) before goods are released.
 */
final readonly class QualityResolutionService
{
    public function __construct(
        private QualityInspectionService $inspection,
        private InspectionLinker $inspections,
        private GoodsReceiptService $receipts,
    ) {}

    /**
     * @throws GoodsReceivingException
     */
    public function resolve(string $receiptId, string $lineId, QualityOutcome $outcome, ?string $quantity, ?string $destinationLocationId, ?string $notes, string $userId): GoodsReceipt
    {
        return DB::transaction(function () use ($receiptId, $lineId, $outcome, $quantity, $destinationLocationId, $notes, $userId): GoodsReceipt {
            $receipt = GoodsReceipt::query()->whereKey($receiptId)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);
            $line = GoodsReceiptLine::query()->whereKey($lineId)->where('goods_receipt_id', $receipt->id)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);

            if ($line->quality_status !== QualityStatus::PendingInspection) {
                throw GoodsReceivingException::because('qc_not_pending', ['status' => $line->quality_status->value], 409);
            }

            $this->inspections->link($line);

            $quarantined = Decimal::of($line->quarantined_quantity, 4);
            $released = match ($outcome) {
                QualityOutcome::RejectReturn => '0.0000',
                default => $quantity !== null && $quantity !== '' ? Decimal::of($quantity, 4) : $quarantined,
            };

            if (Decimal::cmp($released, '0', 4) < 0 || Decimal::cmp($released, $quarantined, 4) > 0 || ($outcome !== QualityOutcome::RejectReturn && ! Decimal::isPositive($released))) {
                throw GoodsReceivingException::because('resolution_quantity_invalid', ['max' => $quarantined]);
            }

            if ($outcome !== QualityOutcome::RejectReturn && $this->inspections->isBlocking($line)) {
                throw GoodsReceivingException::because('qc_inspection_blocking', [], 409);
            }

            $targetBin = $outcome === QualityOutcome::Downgrade ? $this->downgradeBin($receipt, $destinationLocationId) : null;

            $this->release($line, $released, $targetBin, $notes, $userId);

            $remainder = Decimal::sub($quarantined, $released, 4);
            $status = match (true) {
                $outcome === QualityOutcome::RejectReturn || ! Decimal::isPositive($released) => QualityStatus::RejectedToReturn,
                $outcome === QualityOutcome::Downgrade => QualityStatus::Downgraded,
                default => QualityStatus::Passed,
            };

            $line->forceFill([
                'accepted_quantity' => Decimal::add((string) $line->accepted_quantity, $released, 4),
                'quarantined_quantity' => '0.0000',
                'rejected_quantity' => Decimal::add((string) $line->rejected_quantity, $remainder, 4),
                'quality_released_quantity' => $released,
                'quality_status' => $status,
                'quality_resolved_at' => now(),
                'quality_resolved_by' => $userId,
                'quality_resolution_notes' => $notes,
                'destination_location_id' => $targetBin?->id !== null ? (string) $targetBin->id : $line->destination_location_id,
            ])->save();

            $stillPending = GoodsReceiptLine::query()->where('goods_receipt_id', $receipt->id)->where('quality_status', QualityStatus::PendingInspection->value)->exists();

            if (! $stillPending && $receipt->status === ReceiptStatus::InQualityInspection) {
                $receipt->forceFill(['status' => ReceiptStatus::Posted])->save();
            }

            return $this->receipts->find($receiptId);
        });
    }

    /**
     * Moves the released quantity out of quarantine, line by line of the procurement receipts, in the order they were booked. A rejection moves nothing:
     * the goods wait in quarantine for the return to the supplier.
     */
    private function release(GoodsReceiptLine $line, string $released, ?WarehouseBin $targetBin, ?string $notes, string $userId): void
    {
        $remaining = $released;
        $ids = (array) $line->purchase_receipt_line_ids;
        $perReceipt = [];

        $purchaseLines = PurchaseReceiptLine::query()->whereIn('id', $ids)->orderBy('id')->get();

        foreach ($purchaseLines as $purchaseLine) {
            $inQuarantine = Decimal::sub((string) $purchaseLine->quantity_accepted, (string) $purchaseLine->quantity_returned, 4);
            $take = Decimal::min($remaining, $inQuarantine, 4);
            $remaining = Decimal::sub($remaining, $take, 4);

            $perReceipt[(string) $purchaseLine->purchase_receipt_id][] = [
                'purchase_receipt_line_id' => (string) $purchaseLine->id,
                'quantity_released' => $take,
                'notes' => $notes,
                'target_bin_id' => $targetBin?->id !== null ? (string) $targetBin->id : null,
            ];
        }

        foreach ($perReceipt as $purchaseReceiptId => $results) {
            $purchaseReceipt = PurchaseReceipt::query()->whereKey($purchaseReceiptId)->firstOrFail();
            $this->inspection->inspect($purchaseReceipt, $results, $userId);
        }
    }

    /**
     * @throws GoodsReceivingException
     */
    private function downgradeBin(GoodsReceipt $receipt, ?string $locationId): WarehouseBin
    {
        if ($locationId === null || $locationId === '') {
            throw GoodsReceivingException::because('destination_required_for_downgrade');
        }

        $bin = WarehouseBin::query()
            ->whereKey($locationId)
            ->whereHas('rack.aisle.zone', static fn (Builder $zone) => $zone->where('warehouse_id', $receipt->warehouse_id))
            ->first();

        return $bin ?? throw GoodsReceivingException::because('location_wrong_warehouse', ['location' => $locationId]);
    }
}
