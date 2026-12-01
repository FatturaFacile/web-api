<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * ADR equipment of a vehicle: orange plates, equipment kit, vehicle certificate and the tunnel category it is permitted to travel.
 *
 * @property string|null $fleet_vehicle_id
 * @property string $license_plate
 * @property bool $has_orange_plates
 * @property bool $has_adr_equipment_kit
 * @property CarbonInterface|null $adr_vehicle_certificate_expiry
 * @property string|null $tunnel_permit_category
 */
final class AdrVehicleProfile extends BaseEnterpriseModel
{
    protected $table = 'adr_vehicle_profiles';

    protected function casts(): array
    {
        return [
            'has_orange_plates' => 'boolean',
            'has_adr_equipment_kit' => 'boolean',
            'adr_vehicle_certificate_expiry' => 'date',
        ];
    }
}
