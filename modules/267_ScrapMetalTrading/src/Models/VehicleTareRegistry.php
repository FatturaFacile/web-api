<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

class VehicleTareRegistry extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'vehicle_tare_registries';

    protected $fillable = [
        'tenant_id',
        'license_plate',
        'country_code',
        'vehicle_description',
        'tare_kg',
        'last_verified_at',
    ];

    protected $casts = [
        'tare_kg' => 'float',
        'last_verified_at' => 'datetime',
    ];
}
