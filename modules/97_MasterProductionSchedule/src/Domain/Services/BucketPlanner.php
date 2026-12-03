<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\MasterProductionSchedule\Domain\Enums\BucketGranularity;
use Modules\MasterProductionSchedule\Domain\Exceptions\MpsException;
use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketPeriod;

/**
 * Cuts a horizon into daily, weekly (ISO weeks starting on Monday) or monthly (calendar months) buckets. The first and the
 * last bucket are clipped to the horizon so that the buckets partition it exactly.
 */
final class BucketPlanner
{
    public const int MaxBuckets = 400;

    /**
     * @return list<BucketPeriod>
     */
    public function plan(CarbonImmutable $start, CarbonImmutable $end, BucketGranularity $granularity): array
    {
        $start = $start->startOfDay();
        $end = $end->startOfDay();
        if ($end < $start) {
            throw new MpsException('The horizon must end on or after its start.');
        }

        $periods = [];
        $cursor = $start;
        while ($cursor <= $end) {
            if (count($periods) >= self::MaxBuckets) {
                throw new MpsException(sprintf('The horizon needs more than %d buckets; use a coarser granularity or a shorter horizon.', self::MaxBuckets));
            }
            $natural = match ($granularity) {
                BucketGranularity::Daily => $cursor,
                BucketGranularity::Weekly => $cursor->endOfWeek()->startOfDay(),
                BucketGranularity::Monthly => $cursor->endOfMonth()->startOfDay(),
            };
            $periodEnd = $natural->min($end);
            $periods[] = new BucketPeriod(count($periods), $cursor, $periodEnd);
            $cursor = $periodEnd->addDay();
        }

        return $periods;
    }
}
