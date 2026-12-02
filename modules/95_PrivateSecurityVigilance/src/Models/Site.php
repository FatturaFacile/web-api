<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Protected client site (objective) of a vigilance service.
 *
 * @property string|null $customer_id
 * @property string $site_code
 * @property string $name
 * @property string|null $address
 * @property string|null $city
 * @property string|null $postal_code
 * @property string $country
 * @property float|null $latitude
 * @property float|null $longitude
 * @property string|null $access_instructions
 * @property bool $is_active
 */
final class Site extends BaseEnterpriseModel
{
    protected $table = 'psv_sites';

    protected function casts(): array
    {
        return [
            'latitude' => 'float',
            'longitude' => 'float',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<GuardShiftSchedule, $this>
     */
    public function shifts(): HasMany
    {
        return $this->hasMany(GuardShiftSchedule::class, 'site_id');
    }

    /**
     * @return HasMany<PatrolTour, $this>
     */
    public function tours(): HasMany
    {
        return $this->hasMany(PatrolTour::class, 'site_id');
    }
}
