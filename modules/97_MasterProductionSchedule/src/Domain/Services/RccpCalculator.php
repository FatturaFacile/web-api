<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Services;

use Modules\MasterProductionSchedule\Domain\ValueObjects\RoutingLoad;
use Modules\MasterProductionSchedule\Domain\ValueObjects\WorkCenterLoad;

/**
 * Rough-cut capacity planning: the hours the receipts of the plan need at each critical work centre in each bucket, set
 * against the hours the centre offers (shift capacity of the working days of the bucket). A bucket above 100 % is overloaded;
 * a centre with no hours but with a load reports the capped maximum.
 */
final class RccpCalculator
{
    public const float MaxLoadPct = 9999.99;

    /**
     * @param  list<array{bucket: int, item: string, quantity: float}>  $receipts  the planned receipts per bucket index and item
     * @param  array<string, list<RoutingLoad>>  $routings  time per unit and lot at each work centre, by item
     * @param  array<string, array<int, float>>  $availableHours  hours offered per work centre and bucket index
     * @return list<WorkCenterLoad> one row per work centre and bucket, ordered by work centre and bucket
     */
    public function calculate(array $receipts, array $routings, array $availableHours): array
    {
        $required = [];
        foreach ($receipts as $receipt) {
            if ($receipt['quantity'] <= 0.0) {
                continue;
            }
            foreach ($routings[$receipt['item']] ?? [] as $load) {
                $required[$load->workCenterId][$receipt['bucket']] = ($required[$load->workCenterId][$receipt['bucket']] ?? 0.0)
                    + $receipt['quantity'] * $load->runHoursPerUnit + $load->setupHoursPerLot;
            }
        }

        $rows = [];
        $workCenters = array_unique([...array_keys($availableHours), ...array_keys($required)]);
        sort($workCenters);
        foreach ($workCenters as $workCenterId) {
            $buckets = array_unique([...array_keys($availableHours[$workCenterId] ?? []), ...array_keys($required[$workCenterId] ?? [])]);
            sort($buckets);
            foreach ($buckets as $bucket) {
                $available = $availableHours[$workCenterId][$bucket] ?? 0.0;
                $need = $required[$workCenterId][$bucket] ?? 0.0;
                $pct = $available > 0.0 ? min(self::MaxLoadPct, round($need / $available * 100, 2)) : ($need > 0.0 ? self::MaxLoadPct : 0.0);
                $rows[] = new WorkCenterLoad((string) $workCenterId, (int) $bucket, round($available, 4), round($need, 4), $pct, $pct > 100.0);
            }
        }

        return $rows;
    }
}
