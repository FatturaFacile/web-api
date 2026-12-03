<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Manufacturing\Models\MfgItem;
use Modules\MasterProductionSchedule\Application\Queries\GetMpsMatrixGridQuery;
use Modules\MasterProductionSchedule\Application\Queries\GetMpsRccpCapacitySummaryQuery;
use Modules\MasterProductionSchedule\Application\Services\MpsBucketBuilder;
use Modules\MasterProductionSchedule\Application\Services\MpsLookup;
use Modules\MasterProductionSchedule\Domain\Services\TimeFenceClassifier;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsPlanningHorizon;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;
use Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsBucketResource;
use Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsHorizonResource;
use Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsItemScheduleResource;

/**
 * Builds the matrix payload of the grid: the bucket columns (period, working days, time fence zone), one row block per item
 * schedule with the eight metric lines of every bucket, and the RCCP series per work centre.
 */
final class GetMpsMatrixGridHandler
{
    public function __construct(
        private readonly MpsLookup $lookup,
        private readonly MpsBucketBuilder $builder,
        private readonly TimeFenceClassifier $classifier,
        private readonly GetMpsRccpCapacitySummaryHandler $rccp,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetMpsMatrixGridQuery $query): array
    {
        $horizon = $this->lookup->horizon($query->tenantId, $query->horizonId);

        $schedules = MpsItemSchedule::query()->where('mps_planning_horizon_id', $horizon->id)
            ->when($query->warehouseId !== null, static fn ($builder) => $builder->where('warehouse_id', $query->warehouseId))
            ->orderBy('created_at')->get();
        $items = MfgItem::query()->whereIn('id', $schedules->pluck('mfg_item_id')->all())->get()->keyBy('id');
        $warehouseNames = DB::table('warehouses')->where('tenant_id', $query->tenantId)->whereIn('id', $schedules->pluck('warehouse_id')->filter()->all())->pluck('name', 'id');

        if ($query->search !== null && trim($query->search) !== '') {
            $needle = mb_strtolower(trim($query->search));
            $schedules = $schedules->filter(static function (MpsItemSchedule $schedule) use ($items, $needle): bool {
                $item = $items->get($schedule->mfg_item_id);

                return $item !== null && (str_contains(mb_strtolower($item->item_code), $needle) || str_contains(mb_strtolower($item->name), $needle));
            })->values();
        }

        $buckets = MpsTimeBucket::query()->whereIn('mps_item_schedule_id', $schedules->pluck('id')->all())->orderBy('bucket_index')->get()->groupBy('mps_item_schedule_id');

        $rows = [];
        foreach ($schedules as $schedule) {
            $item = $items->get($schedule->mfg_item_id);
            $rows[] = [
                'schedule' => [...(new MpsItemScheduleResource($schedule))->resolve(), 'warehouse_name' => $schedule->warehouse_id === null ? null : ($warehouseNames[$schedule->warehouse_id] ?? null), 'item_code' => $item?->item_code, 'item_name' => $item?->name, 'uom' => $item?->uom],
                'cells' => ($buckets->get($schedule->id) ?? collect())->map(static fn (MpsTimeBucket $bucket): array => (new MpsBucketResource($bucket))->resolve())->values()->all(),
            ];
        }

        return [
            'horizon' => (new MpsHorizonResource($horizon))->resolve(),
            'columns' => $this->columns($horizon, $buckets->flatten(1)->all()),
            'rows' => $rows,
            'rccp' => $this->rccp->handle(new GetMpsRccpCapacitySummaryQuery($query->tenantId, $query->horizonId)),
        ];
    }

    /**
     * @param  list<MpsTimeBucket>  $buckets
     * @return list<array<string, mixed>>
     */
    private function columns(MpsPlanningHorizon $horizon, array $buckets): array
    {
        $storedDays = [];
        foreach ($buckets as $bucket) {
            $storedDays[$bucket->bucket_index] = $bucket->working_days_count;
        }
        $workingDays = $storedDays !== [] ? $storedDays : $this->builder->workingDays($horizon);
        $anchor = CarbonImmutable::parse($horizon->anchor_date);

        $columns = [];
        foreach ($this->builder->periods($horizon) as $period) {
            $zone = $this->classifier->classify($anchor, $period->start, $horizon->frozen_time_fence_days, $horizon->slushy_time_fence_days);
            $columns[] = [
                'index' => $period->index,
                'period_start' => $period->start->toDateString(),
                'period_end' => $period->end->toDateString(),
                'working_days' => $workingDays[$period->index] ?? 0,
                'time_fence_zone' => $zone->value,
            ];
        }

        return $columns;
    }
}
