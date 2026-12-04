<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Cached answer of the vehicle registry connectors, by normalised plate, VIN or type approval code.
 *
 * @property string $lookup_key
 * @property string $key_type
 * @property array<string, mixed> $payload
 * @property string $source
 * @property CarbonInterface $expires_at
 */
final class VehicleLookupCache extends BaseEnterpriseModel
{
    protected $table = 'wts_vehicle_lookup_cache';

    protected function casts(): array
    {
        return [
            'payload' => 'array',
            'expires_at' => 'datetime',
        ];
    }
}
