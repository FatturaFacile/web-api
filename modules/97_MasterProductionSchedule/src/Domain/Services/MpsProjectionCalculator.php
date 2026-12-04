<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Services;

use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketInput;
use Modules\MasterProductionSchedule\Domain\ValueObjects\BucketProjection;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ScheduleParameters;

/**
 * Rolls the master schedule forward, bucket by bucket.
 *
 * - Suggested receipt: when the balance after the bucket's demand would fall below the safety stock, the shortfall (widened
 *   to the next N-1 buckets of demand under PeriodOrderQty) is sized by the lot sizing policy.
 * - Receipt that counts: a frozen bucket keeps the confirmed quantity (none = 0, the planner has committed nothing yet); any
 *   other bucket keeps a quantity the planner edited and otherwise takes the suggestion.
 * - PAB(t) = PAB(t-1) + receipt(t) - net demand(t), starting from the initial on-hand stock.
 * - Discrete ATP: a bucket carrying a receipt (and the first bucket, which also owns the on-hand stock) can promise its receipt
 *   minus the firm orders of the buckets up to the next receipt; buckets without a receipt show no ATP.
 */
final class MpsProjectionCalculator
{
    public function __construct(private readonly LotSizingEngine $lots = new LotSizingEngine) {}

    /**
     * @param  list<BucketInput>  $buckets
     * @return list<BucketProjection>
     */
    public function project(array $buckets, ScheduleParameters $parameters): array
    {
        $projections = [];
        $pab = $parameters->initialOnHand;
        $cover = $this->lots->coverBuckets($parameters);

        foreach ($buckets as $index => $bucket) {
            $balanceBefore = $pab - $bucket->netDemand;
            $shortfall = $parameters->safetyStock - $balanceBefore;
            $suggested = 0.0;
            if ($shortfall > 0.00005) {
                $requirement = $shortfall;
                for ($ahead = 1; $ahead < $cover && isset($buckets[$index + $ahead]); $ahead++) {
                    $requirement += $buckets[$index + $ahead]->netDemand;
                }
                $suggested = $this->lots->size($requirement, $parameters);
            }

            $receipt = match (true) {
                $bucket->frozen => $bucket->confirmedReceipt ?? 0.0,
                $bucket->confirmedIsManual && $bucket->confirmedReceipt !== null => $bucket->confirmedReceipt,
                default => $suggested,
            };
            $confirmed = $bucket->frozen ? $bucket->confirmedReceipt : ($bucket->confirmedIsManual && $bucket->confirmedReceipt !== null ? $bucket->confirmedReceipt : $suggested);

            $pab = round($pab + $receipt - $bucket->netDemand, 4);
            $projections[] = new BucketProjection(round($suggested, 4), round($receipt, 4), $confirmed === null ? null : round($confirmed, 4), $pab, null);
        }

        return $this->withAtp($buckets, $projections, $parameters);
    }

    /**
     * @param  list<BucketInput>  $buckets
     * @param  list<BucketProjection>  $projections
     * @return list<BucketProjection>
     */
    private function withAtp(array $buckets, array $projections, ScheduleParameters $parameters): array
    {
        $count = count($projections);
        $result = $projections;

        for ($index = 0; $index < $count; $index++) {
            $owner = $index === 0 || $projections[$index]->receipt > 0.0;
            if (! $owner) {
                continue;
            }

            $committed = 0.0;
            for ($next = $index; $next < $count; $next++) {
                if ($next > $index && $projections[$next]->receipt > 0.0) {
                    break;
                }
                $committed += $buckets[$next]->firmOrders;
            }

            $supply = $projections[$index]->receipt + ($index === 0 ? $parameters->initialOnHand : 0.0);
            $projection = $projections[$index];
            $result[$index] = new BucketProjection($projection->suggested, $projection->receipt, $projection->confirmed, $projection->pab, round(max(0.0, $supply - $committed), 4));
        }

        return $result;
    }
}
