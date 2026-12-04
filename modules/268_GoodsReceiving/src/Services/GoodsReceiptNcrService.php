<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Illuminate\Support\Facades\DB;
use Modules\GoodsReceiving\Contracts\NonConformanceRaiserInterface;
use Modules\GoodsReceiving\Enums\ReceiptStatus;
use Modules\GoodsReceiving\Exceptions\GoodsReceivingException;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Models\GoodsReceiptLine;
use Modules\Procurement\Support\Decimal;

/**
 * Raises a Non-Conformity Report (supplier defect) from a goods receipt line and stores its id on the line, so the
 * receipt shows the NCR and the supplier rating counts it (weighted by severity). One NCR per line.
 */
final readonly class GoodsReceiptNcrService
{
    public function __construct(private NonConformanceRaiserInterface $raiser) {}

    /**
     * @param  'minor'|'major'|'critical'  $severity
     *
     * @throws GoodsReceivingException
     */
    public function raise(string $receiptId, string $lineId, string $severity, ?string $title, ?string $description, ?string $quantity, string $userId): GoodsReceipt
    {
        return DB::transaction(function () use ($receiptId, $lineId, $severity, $title, $description, $quantity, $userId): GoodsReceipt {
            $receipt = GoodsReceipt::query()->whereKey($receiptId)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);
            $line = GoodsReceiptLine::query()->whereKey($lineId)->where('goods_receipt_id', $receipt->id)->lockForUpdate()->first() ?? throw GoodsReceivingException::because('receipt_not_found', [], 404);

            if (! in_array($receipt->status, [ReceiptStatus::InQualityInspection, ReceiptStatus::Posted], true)) {
                throw GoodsReceivingException::because('ncr_receipt_status', ['status' => $receipt->status->value], 409);
            }

            if ($line->ncr_id !== null) {
                throw GoodsReceivingException::because('ncr_already_raised', ['number' => (string) $line->ncr_number], 409);
            }

            $received = Decimal::of($line->received_quantity, 4);
            $affected = $quantity !== null && $quantity !== '' ? Decimal::of($quantity, 4) : $received;

            if (! Decimal::isPositive($affected) || Decimal::cmp($affected, $received, 4) > 0) {
                throw GoodsReceivingException::because('ncr_quantity_invalid', ['max' => $received]);
            }

            $ncr = $this->raiser->raiseSupplierDefect(
                $title !== null && $title !== '' ? $title : $receipt->receipt_number.' / '.$line->line_number,
                $severity,
                $description,
                (string) $receipt->supplier_id,
                $line->item_id !== null ? (string) $line->item_id : null,
                $affected,
                $line->unit_of_measure,
                $line->destination_location_id !== null ? (string) $line->destination_location_id : null,
                $userId,
            );

            $line->forceFill([
                'ncr_id' => $ncr['id'],
                'ncr_number' => $ncr['number'],
                'ncr_severity' => $ncr['severity'],
                'ncr_raised_at' => now(),
                'ncr_raised_by' => $userId,
            ])->save();

            return $receipt->load('lines');
        });
    }
}
