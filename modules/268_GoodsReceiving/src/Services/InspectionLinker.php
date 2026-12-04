<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\GoodsReceiving\Enums\QualityStatus;
use Modules\GoodsReceiving\Models\GoodsReceiptLine;
use Modules\Inventory\Models\StockItem;

/**
 * Links a quarantined line to the incoming inspection the quality module (Mod 066) opened for it: posting the procurement receipt raises the
 * goods-received event, whose listener opens one inspection per mandatory control plan with the procurement receipt as source document.
 */
final class InspectionLinker
{
    public function link(GoodsReceiptLine $line): void
    {
        if ($line->quality_inspection_id !== null || $line->quality_status !== QualityStatus::PendingInspection || ! Schema::hasTable('qi_inspections')) {
            return;
        }

        $receiptIds = DB::table('purchase_receipt_lines')->whereIn('id', (array) $line->purchase_receipt_line_ids)->pluck('purchase_receipt_id')->unique()->all();

        if ($receiptIds === []) {
            return;
        }

        $productId = $line->item_id !== null ? StockItem::withoutGlobalScopes()->whereKey($line->item_id)->value('product_id') : null;

        $inspectionId = DB::table('qi_inspections')
            ->where('tenant_id', $line->tenant_id)
            ->where('source_type', 'purchase_receipt')
            ->whereIn('source_id', $receiptIds)
            ->where('status', '!=', 'cancelled')
            ->when($productId !== null, static fn ($query) => $query->where('product_id', $productId))
            ->orderBy('created_at')
            ->orderBy('id')
            ->value('id');

        if ($inspectionId !== null) {
            $line->forceFill(['quality_inspection_id' => (string) $inspectionId])->save();
        }
    }

    /**
     * The inspection of the line still blocks its release (pending, in progress, or failed without a concession).
     */
    public function isBlocking(GoodsReceiptLine $line): bool
    {
        if ($line->quality_inspection_id === null || ! Schema::hasTable('qi_inspections')) {
            return false;
        }

        return DB::table('qi_inspections')
            ->where('id', $line->quality_inspection_id)
            ->where('blocks_release', true)
            ->where('status', '!=', 'cancelled')
            ->exists();
    }

    /**
     * @return array{number: string, status: string, result: string}|null
     */
    public function summary(GoodsReceiptLine $line): ?array
    {
        if ($line->quality_inspection_id === null || ! Schema::hasTable('qi_inspections')) {
            return null;
        }

        $row = DB::table('qi_inspections')->where('id', $line->quality_inspection_id)->first(['number', 'status', 'result']);

        return $row === null ? null : ['number' => (string) $row->number, 'status' => (string) $row->status, 'result' => (string) $row->result];
    }
}
