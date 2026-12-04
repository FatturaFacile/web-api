<?php

declare(strict_types=1);

namespace Modules\Transportation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * A rating zone of a country. Its postcode prefixes decide which addresses belong to it; the code is what the tariff bands name as origin or destination zone.
 * Rows without tenant are the global reference zones; a company can add its own.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $country
 * @property string $code
 * @property string $name
 * @property bool $is_active
 */
final class TmsZone extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tms_zones';

    protected function casts(): array
    {
        return [
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<TmsZonePrefix, $this>
     */
    public function prefixes(): HasMany
    {
        return $this->hasMany(TmsZonePrefix::class, 'zone_id');
    }
}
