<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Services;

use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsLine;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * Writes the released receipts of a bucket into `mps_lines`, the table MRP I and II (Mod 063) reads as independent demand. One
 * line per bucket, due on the first day of the bucket; a bucket without a positive confirmed receipt has no line.
 */
final class MpsLineWriter
{
    public function upsert(MpsItemSchedule $schedule, MpsTimeBucket $bucket, ?string $userId): void
    {
        $quantity = (float) $bucket->confirmed_mps_receipt_qty;
        $this->remove($bucket);
        if ($quantity <= 0.0) {
            return;
        }

        MpsLine::query()->create([
            'tenant_id' => $bucket->tenant_id,
            'mfg_item_id' => $schedule->mfg_item_id,
            'due_date' => $bucket->period_start->toDateString(),
            'quantity' => $quantity,
            'mps_planning_horizon_id' => $bucket->mps_planning_horizon_id,
            'mps_item_schedule_id' => $schedule->id,
            'mps_time_bucket_id' => $bucket->id,
            'released_at' => $bucket->released_at ?? now(),
            'released_by' => $userId,
        ]);
    }

    public function remove(MpsTimeBucket $bucket): void
    {
        // Hard delete: the line of a bucket is unique, also against soft-deleted rows.
        MpsLine::withTrashed()->where('mps_time_bucket_id', $bucket->id)->forceDelete();
    }
}
