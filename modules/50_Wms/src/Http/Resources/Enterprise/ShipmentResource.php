<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Enterprise;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Enterprise\Models\WmsShipmentLoadUnit;

/**
 * An outbound shipment with its weights, price, tracking and the load units it carries.
 *
 * @mixin WmsShipment
 */
final class ShipmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $template = $this->relationLoaded('service') ? ($this->service->tracking_url_template ?? ($this->service->relationLoaded('carrier') ? $this->service->carrier?->tracking_url_template : null)) : null;

        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'carrier_service_id' => $this->carrier_service_id,
            'dock_door_id' => $this->dock_door_id,
            'manifest_id' => $this->manifest_id,
            'shipment_number' => $this->shipment_number,
            'status' => $this->status,
            'recipient' => $this->recipient,
            'destination_country' => $this->destination_country,
            'rate_zone' => $this->rate_zone,
            'tracking_number' => $this->tracking_number,
            'tracking_url' => $template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null,
            'parcels_count' => $this->parcels_count,
            'pallets_count' => $this->pallets_count,
            'gross_weight_kg' => $this->gross_weight_kg,
            'volumetric_weight_kg' => $this->volumetric_weight_kg,
            'chargeable_weight_kg' => $this->chargeable_weight_kg,
            'estimated_cost' => $this->estimated_cost,
            'waybill_data' => $this->waybill_data,
            'planned_at' => $this->planned_at?->toIso8601String(),
            'dispatched_at' => $this->dispatched_at?->toIso8601String(),
            'service' => $this->whenLoaded('service', fn (): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null),
            'dock_door' => $this->whenLoaded('dockDoor', fn (): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null),
            'packages' => $this->whenLoaded('packages', fn (): array => $this->packages->map(static fn (WmsShipmentLoadUnit $package): array => [
                'load_unit_id' => $package->load_unit_id,
                'lpn' => $package->loadUnit?->lpn,
                'sscc' => $package->loadUnit?->sscc,
                'weight_kg' => $package->weight_kg,
                'volumetric_weight_kg' => $package->volumetric_weight_kg,
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
