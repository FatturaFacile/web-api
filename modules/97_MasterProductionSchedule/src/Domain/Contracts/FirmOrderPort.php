<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Contracts;

use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ItemRef;

/**
 * Confirmed customer sales orders (Mod 037).
 */
interface FirmOrderPort
{
    /**
     * Open quantity (ordered minus delivered) of confirmed orders per bucket index, by the delivery date of the order.
     * Orders due before the first bucket count in the first bucket (past due, still to ship).
     *
     * @param  list<BucketPeriod>  $periods
     * @return array<int, float>
     */
    public function firmOrdersByBucket(string $tenantId, ItemRef $item, array $periods): array;
}
