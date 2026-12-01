<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\StockLot;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\StockSerialNumber;

/**
 * @mixin StockLot
 */
final class StockLotResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $onHand = null;
        $available = null;

        if ($this->relationLoaded('quants')) {
            $onHandSum = '0';
            $reservedSum = '0';
            foreach ($this->quants as $quant) {
                $onHandSum = bcadd($onHandSum, (string) $quant->quantity_on_hand, 4);
                $reservedSum = bcadd($reservedSum, (string) $quant->quantity_reserved, 4);
            }
            $onHand = $onHandSum;
            $available = bcsub($onHandSum, $reservedSum, 4);
        }

        return [
            'id' => $this->id,
            'stock_item_id' => $this->stock_item_id,
            'product_id' => $this->product_id,
            'lot_number' => $this->lot_number,
            'lot_level' => $this->lot_level,
            'supplier_lot_number' => $this->supplier_lot_number,
            'supplier_id' => $this->supplier_id,
            'manufacturing_date' => $this->manufacturing_date?->toDateString(),
            'production_date' => ($this->production_date ?? $this->manufacturing_date)?->toDateString(),
            'expiration_date' => $this->expiration_date?->toDateString(),
            'best_before_date' => $this->best_before_date?->toDateString(),
            'removal_alert_date' => $this->removal_alert_date?->toDateString(),
            'serial_or_sscc' => $this->serial_or_sscc,
            'quarantined_at' => $this->quarantined_at?->toIso8601String(),
            'quarantine_reason' => $this->quarantine_reason,
            'quarantine_location_id' => $this->quarantine_location_id,
            'received_at' => $this->received_at?->toDateString(),
            'is_quarantined' => (bool) $this->is_quarantined,
            'compliance_status' => $this->effectiveComplianceStatus(),
            'block_reason' => $this->block_reason,
            'blocked_at' => $this->blocked_at?->toIso8601String(),
            'blocked_by' => $this->blocked_by,
            'certification_scheme' => $this->certification_scheme,
            'certification_reference' => $this->certification_reference,
            'certification_date' => $this->certification_date?->toDateString(),
            'coa_reference' => $this->coa_reference,
            'coa_document_path' => $this->coa_document_path,
            'coa_original_name' => $this->coa_original_name,
            'coa_mime_type' => $this->coa_mime_type,
            'coa_size' => $this->coa_size,
            'has_coa' => $this->coa_document_path !== null && $this->coa_document_path !== '',
            'notes' => $this->notes,
            'sku' => $this->whenLoaded('item', fn (): ?string => $this->item?->sku),
            'item_name' => $this->whenLoaded('item', fn (): ?string => $this->item?->name),
            'supplier_name' => $this->whenLoaded('supplier', fn (): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name.' '.$this->supplier->last_name) ?: null)),
            'on_hand_quantity' => $onHand,
            'available_quantity' => $available,
            'quants' => $this->whenLoaded('quants', fn () => $this->quants->map(static fn (StockQuant $q): array => [
                'id' => $q->id,
                'warehouse_bin_id' => $q->warehouse_bin_id,
                'bin_barcode' => $q->bin?->barcode,
                'bin_code' => $q->bin->code ?? $q->bin?->barcode,
                'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id,
                'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name,
                'quantity_on_hand' => (string) $q->quantity_on_hand,
                'quantity_reserved' => (string) $q->quantity_reserved,
                'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4),
            ])->values()->all()),
            'serial_numbers' => $this->whenLoaded('serialNumbers', fn () => $this->serialNumbers->map(static fn (StockSerialNumber $s): array => [
                'id' => $s->id,
                'serial_number' => $s->serial_number,
                'status' => $s->status,
                'compliance_status' => $s->compliance_status ?: 'released',
                'warranty_start_date' => $s->warranty_start_date?->toDateString(),
                'warranty_end_date' => $s->warranty_end_date?->toDateString(),
            ])->values()->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
