<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DangerousGoods\Models\AdrVehicleProfile;

/**
 * @mixin AdrVehicleProfile
 */
final class VehicleProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'fleet_vehicle_id' => $this->fleet_vehicle_id,
            'license_plate' => $this->license_plate,
            'has_orange_plates' => $this->has_orange_plates,
            'has_adr_equipment_kit' => $this->has_adr_equipment_kit,
            'adr_vehicle_certificate_expiry' => $this->adr_vehicle_certificate_expiry?->toDateString(),
            'tunnel_permit_category' => $this->tunnel_permit_category,
        ];
    }
}
