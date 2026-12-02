<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Contracts;

use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ItemRef;

/**
 * Sales quotas of the CRM (Mod 035), converted into units of one item.
 */
interface SalesQuotaPort
{
    /**
     * Quota demand in units per bucket index: the quota value of the period (spread by calendar days) times the item's share,
     * divided by its unit value. A bucket without a quota is absent from the result.
     *
     * @param  list<BucketPeriod>  $periods
     * @return array<int, float>
     */
    public function demandByBucket(string $tenantId, ItemRef $item, float $sharePct, array $periods): array;
}
