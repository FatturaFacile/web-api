<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Enterprise;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\WmsPalletBuild;
use Modules\Wms\Models\WmsPalletBuildParcel;

/**
 * A pallet built from the parcels of several orders, with the load unit it is and the parcels by layer.
 *
 * @mixin WmsPalletBuild
 */
final class PalletBuildResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'load_unit_id' => $this->load_unit_id,
            'lpn' => $this->whenLoaded('loadUnit', fn (): ?string => $this->loadUnit?->lpn),
            'sscc' => $this->whenLoaded('loadUnit', fn (): ?string => $this->loadUnit?->sscc),
            'container_type' => $this->whenLoaded('loadUnit', fn (): ?string => $this->loadUnit?->container_type),
            'unit_status' => $this->whenLoaded('loadUnit', fn (): ?string => $this->loadUnit?->status),
            'destination_key' => $this->destination_key,
            'destination_country' => $this->destination_country,
            'destination_postal_code' => $this->destination_postal_code,
            'carrier' => $this->carrier,
            'parcels_count' => $this->parcels_count,
            'orders_count' => $this->orders_count,
            'parcels_weight_kg' => $this->parcels_weight_kg,
            'gross_weight_kg' => $this->gross_weight_kg,
            'volume_m3' => $this->volume_m3,
            'stack_height_cm' => $this->stack_height_cm,
            'status' => $this->status,
            'parcels' => $this->whenLoaded('parcels', fn (): array => $this->parcels->map(static fn (WmsPalletBuildParcel $row): array => [
                'id' => $row->id,
                'shipment_parcel_id' => $row->shipment_parcel_id,
                'parcel_number' => $row->parcel?->parcel_number,
                'sscc_code' => $row->parcel?->sscc_code,
                'sales_order_id' => $row->sales_order_id,
                'order_number' => $row->salesOrder?->order_number,
                'layer_number' => $row->layer_number,
                'position' => $row->position,
                'weight_kg' => $row->weight_kg,
                'volume_m3' => $row->volume_m3,
                'is_stackable' => $row->is_stackable,
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
