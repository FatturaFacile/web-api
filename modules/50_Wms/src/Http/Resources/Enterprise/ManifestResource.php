<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Enterprise;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Enterprise\Models\WmsCarrierManifest;

/**
 * An end-of-day carrier manifest with its totals and shipments.
 *
 * @mixin WmsCarrierManifest
 */
final class ManifestResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'shipping_carrier_id' => $this->shipping_carrier_id,
            'manifest_number' => $this->manifest_number,
            'manifest_date' => $this->manifest_date->toDateString(),
            'status' => $this->status,
            'shipments_count' => $this->shipments_count,
            'parcels_count' => $this->parcels_count,
            'total_weight_kg' => $this->total_weight_kg,
            'closed_at' => $this->closed_at?->toIso8601String(),
            'carrier' => $this->whenLoaded('carrier', fn (): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null),
            'shipments' => ShipmentResource::collection($this->whenLoaded('shipments')),
        ];
    }
}
