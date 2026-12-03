<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\SupplierAsn;
use Modules\SupplierPortal\Models\SupplierAsnLine;
use Modules\SupplierPortal\Models\SupplierAsnOrder;

/**
 * @mixin SupplierAsn
 */
final class AsnResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'asn_number' => (string) $this->asn_number,
            'supplier_id' => (string) $this->supplier_id,
            'status' => (string) $this->status,
            'carrier_name' => $this->carrier_name,
            'tracking_number' => $this->tracking_number,
            'waybill_number' => $this->waybill_number,
            'shipped_at' => $this->shipped_at?->toDateString(),
            'estimated_arrival_date' => $this->estimated_arrival_date?->toDateString(),
            'package_count' => $this->package_count,
            'gross_weight_kg' => $this->gross_weight_kg === null ? null : (string) $this->gross_weight_kg,
            'net_weight_kg' => $this->net_weight_kg === null ? null : (string) $this->net_weight_kg,
            'volume_m3' => $this->volume_m3 === null ? null : (string) $this->volume_m3,
            'length_cm' => $this->length_cm === null ? null : (string) $this->length_cm,
            'width_cm' => $this->width_cm === null ? null : (string) $this->width_cm,
            'height_cm' => $this->height_cm === null ? null : (string) $this->height_cm,
            'notes' => $this->notes,
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'received_at' => $this->received_at?->toIso8601String(),
            'orders' => $this->whenLoaded('orders', fn (): array => $this->orders->map(static fn (SupplierAsnOrder $order): array => [
                'purchase_order_id' => (string) $order->purchase_order_id,
                'purchase_receipt_id' => $order->purchase_receipt_id,
            ])->values()->all()),
            'lines' => $this->whenLoaded('lines', fn (): array => $this->lines->map(static fn (SupplierAsnLine $line): array => [
                'purchase_order_id' => (string) $line->purchase_order_id,
                'purchase_order_line_id' => (string) $line->purchase_order_line_id,
                'quantity_shipped' => (string) $line->quantity_shipped,
                'batch_number' => $line->batch_number,
                'expiry_date' => $line->expiry_date?->toDateString(),
                'package_reference' => $line->package_reference,
            ])->values()->all()),
        ];
    }
}
