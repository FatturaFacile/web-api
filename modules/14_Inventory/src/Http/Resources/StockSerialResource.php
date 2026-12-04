<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Inventory\Models\StockSerialNumber;

/**
 * @mixin StockSerialNumber
 */
final class StockSerialResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $warrantyEnd = $this->warranty_end_date;
        $warrantyActive = $warrantyEnd !== null && ! $warrantyEnd->lt(today());
        $daysRemaining = $warrantyEnd !== null
            ? (int) today()->diffInDays($warrantyEnd, false)
            : null;

        return [
            'id' => $this->id,
            'stock_item_id' => $this->stock_item_id,
            'product_id' => $this->product_id,
            'lot_id' => $this->lot_id,
            'stock_lot_id' => $this->stock_lot_id ?? $this->lot_id,
            'serial_number' => $this->serial_number,
            'status' => $this->status,
            'compliance_status' => $this->compliance_status ?: 'released',
            'is_restricted' => $this->isRestricted(),
            'block_reason' => $this->block_reason,
            'blocked_at' => $this->blocked_at?->toIso8601String(),
            'blocked_by' => $this->blocked_by,
            'current_warehouse_id' => $this->current_warehouse_id,
            'current_warehouse_bin_id' => $this->current_warehouse_bin_id,
            'current_location_id' => $this->current_location_id ?? $this->current_warehouse_bin_id,
            'warranty_months' => $this->warranty_months ?? 24,
            'warranty_start_date' => $this->warranty_start_date?->toDateString(),
            'warranty_end_date' => $this->warranty_end_date?->toDateString(),
            'warranty_active' => $warrantyActive,
            'warranty_days_remaining' => $daysRemaining,
            'warranty_terms' => $this->warranty_terms,
            'customer_id' => $this->customer_id ?? $this->contact_id,
            'sales_ddt_id' => $this->sales_ddt_id,
            'invoice_id' => $this->invoice_id,
            'purchase_date' => $this->purchase_date?->toDateString(),
            'purchase_value' => $this->purchase_value,
            'purchase_currency' => $this->purchase_currency,
            'notes' => $this->notes,
            'sku' => $this->whenLoaded('item', fn (): ?string => $this->item?->sku),
            'item_name' => $this->whenLoaded('item', fn (): ?string => $this->item?->name),
            'lot_number' => $this->whenLoaded('lot', fn (): ?string => $this->lot?->lot_number),
            'warehouse_name' => $this->whenLoaded('warehouse', fn (): ?string => $this->warehouse?->name),
            'bin_code' => $this->whenLoaded('bin', fn (): ?string => $this->bin->code ?? $this->bin?->barcode),
            'customer_name' => $this->whenLoaded('customer', fn (): ?string => $this->customer->company_name ?: (trim($this->customer->first_name.' '.$this->customer->last_name) ?: null)),
            'ddt_number' => $this->whenLoaded('salesDdt', fn (): ?string => $this->salesDdt?->ddt_number),
            'invoice_number' => $this->whenLoaded('invoice', fn (): ?string => $this->invoice->invoice_number ?? null),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
