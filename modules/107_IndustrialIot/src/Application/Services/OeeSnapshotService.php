<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Services;

use Carbon\CarbonInterface;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Services\OeeCalculator;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineStopEvent;
use Modules\IndustrialIot\Models\MachineTelemetrySample;
use Modules\IndustrialIot\Models\RealtimeOeeSnapshot;

/**
 * Recalculates the OEE snapshot of a machine for the day of the latest sample. Time is integrated from the sample sequence: the interval between two
 * consecutive samples belongs to the state of the first one; gaps longer than the cap (the machine or the collector was offline) count nowhere.
 * Planned production time = run + unplanned downtime (planned maintenance is excluded from the planned time).
 */
final class OeeSnapshotService
{
    /** Longest interval between two samples still attributed to a state. */
    public const int MAX_GAP_SECONDS = 900;

    public function refresh(IoTGateway $gateway, CarbonInterface $at): ?RealtimeOeeSnapshot
    {
        $dayStart = $at->copy()->startOfDay();

        $samples = MachineTelemetrySample::query()
            ->where('gateway_id', $gateway->id)
            ->where('recorded_at', '>=', $dayStart)
            ->where('recorded_at', '<=', $at)
            ->orderBy('recorded_at')
            ->get(['recorded_at', 'machine_status', 'good_parts_delta', 'scrap_parts_delta', 'energy_delta_kwh', 'work_order_id', 'shift_id']);

        if ($samples->isEmpty()) {
            return null;
        }

        $run = 0;
        $downtime = 0;
        $good = 0.0;
        $scrap = 0.0;
        $energy = 0.0;
        $previous = null;

        foreach ($samples as $sample) {
            $good += (float) $sample->good_parts_delta;
            $scrap += (float) $sample->scrap_parts_delta;
            $energy += (float) $sample->energy_delta_kwh;

            if ($previous !== null) {
                $gap = (int) $previous->recorded_at->diffInSeconds($sample->recorded_at, true);

                if ($gap <= self::MAX_GAP_SECONDS) {
                    if ($previous->machine_status === MachineStatus::RUNNING_PRODUCTION) {
                        $run += $gap;
                    } elseif ($previous->machine_status !== MachineStatus::PLANNED_MAINTENANCE) {
                        $downtime += $gap;
                    }
                }
            }

            $previous = $sample;
        }

        $planned = $run + $downtime;
        $goodParts = (int) round($good);
        $scrapParts = (int) round($scrap);
        $oee = OeeCalculator::compute($planned, $run, $goodParts, $scrapParts, (float) $gateway->nominal_cycle_time_seconds);

        $microSeconds = (int) MachineStopEvent::query()
            ->where('gateway_id', $gateway->id)
            ->where('is_micro_stop', true)
            ->where('started_at', '>=', $dayStart)
            ->sum('duration_seconds');

        $last = $samples->last();

        return RealtimeOeeSnapshot::query()->updateOrCreate(
            ['gateway_id' => $gateway->id, 'period_start' => $samples->first()->recorded_at->copy()->startOfDay()],
            [
                'tenant_id' => $gateway->tenant_id,
                'work_center_id' => $gateway->work_center_id,
                'work_order_id' => $last->work_order_id,
                'shift_id' => $last->shift_id,
                'period_end' => $last->recorded_at,
                'planned_production_seconds' => $planned,
                'actual_run_seconds' => $run,
                'downtime_seconds' => $downtime,
                'micro_stop_seconds' => $microSeconds,
                'good_parts_count' => $goodParts,
                'scrap_parts_count' => $scrapParts,
                'availability_pct' => $oee['availability_pct'],
                'performance_pct' => $oee['performance_pct'],
                'quality_pct' => $oee['quality_pct'],
                'total_oee_pct' => $oee['total_oee_pct'],
                'total_energy_kwh' => round($energy, 4),
                'energy_kwh_per_produced_unit' => OeeCalculator::kwhPerUnit($energy, $goodParts),
                'allocated_energy_cost' => OeeCalculator::energyCost($energy, (float) $gateway->kwh_unit_cost_rate),
            ],
        );
    }
}
