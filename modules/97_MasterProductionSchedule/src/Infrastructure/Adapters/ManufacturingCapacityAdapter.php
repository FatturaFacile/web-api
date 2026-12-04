<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Adapters;

use Carbon\CarbonImmutable;
use Modules\Manufacturing\Models\MfgOperation;
use Modules\Manufacturing\Models\MfgRouting;
use Modules\Manufacturing\Models\MfgWorkCenter;
use Modules\Manufacturing\Models\MfgWorkCenterCapacity;
use Modules\Manufacturing\Models\MfgWorkCenterShift;
use Modules\MasterProductionSchedule\Domain\Contracts\CapacityPort;
use Modules\MasterProductionSchedule\Domain\ValueObjects\RoutingLoad;

/**
 * Rough-cut capacity from the routings and work centres of the manufacturing module. The load per unit is the run time of
 * every in-house operation of the default active routing plus the setup time per lot. The offer of a work centre is its weekly
 * shift hours (or the daily capacity on weekdays when no shifts are set) times efficiency, availability and parallel units,
 * on the working days of its own calendar (the horizon calendar when it has none); a dated capacity exception replaces the
 * weekly hours of that day.
 */
final class ManufacturingCapacityAdapter implements CapacityPort
{
    public function __construct(private readonly ManufacturingCalendarAdapter $calendars) {}

    public function routingLoads(string $tenantId, array $mfgItemIds): array
    {
        if ($mfgItemIds === []) {
            return [];
        }

        $result = [];
        $routings = MfgRouting::query()->where('tenant_id', $tenantId)->whereIn('mfg_item_id', $mfgItemIds)->where('status', 'active')
            ->orderByDesc('is_default')->orderByDesc('created_at')->get();
        foreach ($routings->groupBy('mfg_item_id') as $itemId => $candidates) {
            /** @var MfgRouting $routing */
            $routing = $candidates->first();
            $perCenter = [];
            foreach (MfgOperation::query()->where('tenant_id', $tenantId)->where('routing_id', $routing->id)->where('is_subcontracted', false)->get() as $operation) {
                $current = $perCenter[$operation->work_center_id] ?? [0.0, 0.0];
                $perCenter[$operation->work_center_id] = [$current[0] + (float) $operation->setup_time_minutes / 60, $current[1] + (float) $operation->run_time_minutes_per_unit / 60];
            }
            foreach ($perCenter as $workCenterId => [$setup, $run]) {
                $result[(string) $itemId][] = new RoutingLoad((string) $workCenterId, round($setup, 6), round($run, 6));
            }
        }

        return $result;
    }

    public function availableHours(string $tenantId, array $workCenterIds, array $periods, ?string $fallbackCalendarId): array
    {
        if ($workCenterIds === [] || $periods === []) {
            return [];
        }

        $from = $periods[0]->start->toDateString();
        $to = $periods[array_key_last($periods)]->end->toDateString();
        $result = [];

        foreach (MfgWorkCenter::query()->where('tenant_id', $tenantId)->whereIn('id', $workCenterIds)->get() as $workCenter) {
            $weekly = $this->weeklyHours($workCenter);
            $exceptions = [];
            foreach (MfgWorkCenterCapacity::query()->where('work_center_id', $workCenter->id)->whereDate('calendar_date', '>=', $from)->whereDate('calendar_date', '<=', $to)->get() as $exception) {
                $exceptions[$exception->calendar_date->toDateString()] = (float) $workCenter->effectiveHours((string) $exception->available_hours);
            }

            $units = max(1, $workCenter->parallel_capacity_units);
            $dates = $this->calendars->workingDates($tenantId, $workCenter->working_calendar_id ?? $fallbackCalendarId, $periods);
            $hours = [];
            foreach ($periods as $period) {
                $total = 0.0;
                foreach ($dates[$period->index] ?? [] as $date) {
                    $total += $exceptions[$date] ?? $weekly[CarbonImmutable::parse($date)->isoWeekday()];
                }
                $hours[$period->index] = round($total * $units, 4);
            }
            $result[(string) $workCenter->id] = ['name' => $workCenter->name, 'hours' => $hours];
        }

        return $result;
    }

    /**
     * Effective hours per ISO weekday (1 = Monday).
     *
     * @return array<int, float>
     */
    private function weeklyHours(MfgWorkCenter $workCenter): array
    {
        $shifts = MfgWorkCenterShift::query()->where('work_center_id', $workCenter->id)->get();
        $weekly = [];
        for ($weekday = 1; $weekday <= 7; $weekday++) {
            $shift = $shifts->first(static fn (MfgWorkCenterShift $row): bool => $row->weekday === $weekday);
            $gross = $shifts->isNotEmpty()
                ? ($shift instanceof MfgWorkCenterShift ? (string) $shift->available_hours : '0')
                : ($weekday <= 5 ? (string) $workCenter->capacity_hours_per_day : '0');
            $weekly[$weekday] = (float) $workCenter->effectiveHours($gross);
        }

        return $weekly;
    }
}
