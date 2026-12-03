<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Queries;

use Carbon\CarbonInterface;
use Modules\IndustrialIot\Domain\Enums\StopCategory;
use Modules\IndustrialIot\Domain\Services\ParetoBuilder;
use Modules\IndustrialIot\Models\MachineStopEvent;

/**
 * Downtime Pareto: closed stops ranked by category, split into micro-stops and prolonged stops.
 */
final class DowntimeQueries
{
    /**
     * @return array{total_seconds: int, items: list<array{category: string, seconds: int, count: int, pct: float, cumulative_pct: float}>, micro_stop: array{count: int, seconds: int}, prolonged: array{count: int, seconds: int}}
     */
    public function pareto(CarbonInterface $from, CarbonInterface $to, ?string $workCenterId = null, ?string $shiftId = null): array
    {
        $causes = [];
        $micro = ['count' => 0, 'seconds' => 0];
        $prolonged = ['count' => 0, 'seconds' => 0];

        MachineStopEvent::query()
            ->whereNotNull('ended_at')
            ->where('stop_category', '!=', StopCategory::PLANNED_MAINTENANCE->value)
            ->whereBetween('started_at', [$from, $to])
            ->when($workCenterId !== null, static fn ($q) => $q->where('work_center_id', $workCenterId))
            ->when($shiftId !== null, static fn ($q) => $q->where('shift_id', $shiftId))
            ->select(['stop_category', 'duration_seconds', 'is_micro_stop'])
            ->chunk(2000, function ($chunk) use (&$causes, &$micro, &$prolonged): void {
                foreach ($chunk as $stop) {
                    $category = $stop->stop_category->value;
                    $causes[$category] ??= ['seconds' => 0, 'count' => 0];
                    $causes[$category]['seconds'] += $stop->duration_seconds;
                    $causes[$category]['count']++;

                    if ($stop->is_micro_stop) {
                        $micro['count']++;
                        $micro['seconds'] += $stop->duration_seconds;
                    } else {
                        $prolonged['count']++;
                        $prolonged['seconds'] += $stop->duration_seconds;
                    }
                }
            });

        return ParetoBuilder::build($causes) + ['micro_stop' => $micro, 'prolonged' => $prolonged];
    }
}
