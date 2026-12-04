<?php

declare(strict_types=1);

namespace Modules\Transportation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A postcode prefix of a zone: every postcode of the country that starts with it belongs to the zone (the longest prefix wins).
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $zone_id
 * @property string $country
 * @property string $postcode_prefix
 */
final class TmsZonePrefix extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tms_zone_prefixes';

    /**
     * @return BelongsTo<TmsZone, $this>
     */
    public function zone(): BelongsTo
    {
        return $this->belongsTo(TmsZone::class, 'zone_id');
    }
}
