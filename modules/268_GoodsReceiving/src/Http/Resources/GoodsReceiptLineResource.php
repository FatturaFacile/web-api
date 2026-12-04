<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GoodsReceiving\Models\GoodsReceiptLine;
use Modules\GoodsReceiving\Services\InspectionLinker;
use Modules\Procurement\Support\Decimal;

/**
 * @mixin GoodsReceiptLine
 */
final class GoodsReceiptLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $inspection = app(InspectionLinker::class)->summary($this->resource);
        $remaining = Decimal::max('0', Decimal::sub(Decimal::sub((string) $this->ordered_quantity, (string) $this->previously_received_quantity, 4), (string) $this->received_quantity, 4), 4);

        return [
            'id' => (string) $this->id,
            'purchase_order_line_id' => (string) $this->purchase_order_line_id,
            'line_number' => $this->line_number,
            'item_id' => $this->item_id !== null ? (string) $this->item_id : null,
            'item_sku' => $this->getAttribute('item_sku'),
            'description' => $this->getAttribute('description'),
            'ordered_quantity' => (string) $this->ordered_quantity,
            'previously_received_quantity' => (string) $this->previously_received_quantity,
            'received_quantity' => (string) $this->received_quantity,
            'accepted_quantity' => (string) $this->accepted_quantity,
            'quarantined_quantity' => (string) $this->quarantined_quantity,
            'rejected_quantity' => (string) $this->rejected_quantity,
            'unit_of_measure' => $this->unit_of_measure,
            'remaining_quantity' => $remaining,
            'tolerance_status' => $this->tolerance_status->value,
            'variance_pct' => (string) $this->variance_pct,
            'over_delivery_pct_applied' => (string) $this->over_delivery_pct_applied,
            'under_delivery_pct_applied' => (string) $this->under_delivery_pct_applied,
            'enforcement_mode' => $this->enforcement_mode->value,
            'is_final_delivery' => $this->is_final_delivery,
            'requires_quality_control' => $this->requires_quality_control,
            'quality_status' => $this->quality_status->value,
            'quality_inspection_id' => $this->quality_inspection_id !== null ? (string) $this->quality_inspection_id : null,
            'quality_inspection_number' => $inspection['number'] ?? null,
            'quality_inspection_status' => $inspection['status'] ?? null,
            'quality_resolved_at' => $this->quality_resolved_at?->toIso8601String(),
            'quality_resolution_notes' => $this->quality_resolution_notes,
            'ncr_id' => $this->ncr_id !== null ? (string) $this->ncr_id : null,
            'ncr_number' => $this->ncr_number,
            'ncr_severity' => $this->ncr_severity,
            'ncr_raised_at' => $this->ncr_raised_at?->toIso8601String(),
            'destination_location_id' => $this->destination_location_id !== null ? (string) $this->destination_location_id : null,
            'destination_location_code' => $this->getAttribute('destination_location_code'),
            'notes' => $this->notes,
            'tracking_requirements' => $this->getAttribute('tracking_requirements') ?? ['lot_required' => false, 'serial_required' => false, 'expiry_required' => false],
            'tracking' => $this->tracking->map(static fn ($entry): array => [
                'id' => (string) $entry->id,
                'lot_number' => $entry->lot_number,
                'serial_number' => $entry->serial_number,
                'expiration_date' => $entry->expiration_date?->toDateString(),
                'manufacturing_date' => $entry->manufacturing_date?->toDateString(),
                'quantity' => (string) $entry->quantity,
                'storage_location_id' => $entry->storage_location_id !== null ? (string) $entry->storage_location_id : null,
                'storage_location_code' => $entry->getAttribute('storage_location_code'),
            ])->values()->all(),
        ];
    }
}
