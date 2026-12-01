<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Contracts;

use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ItemRef;

/**
 * Statistical demand forecast of the AI forecasting module (Mod 094).
 */
interface ForecastPort
{
    /**
     * Forecast quantity per bucket index. A forecast period that straddles buckets is spread by calendar days; a bucket the
     * forecast does not cover is absent from the result.
     *
     * @param  list<BucketPeriod>  $periods
     * @return array<int, float>
     */
    public function forecastByBucket(string $tenantId, ItemRef $item, array $periods): array;
}
