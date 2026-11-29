<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Services;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Enums\ShipmentStatus;
use Modules\Wms\Enterprise\Models\WmsCarrierService;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Models\WmsTask;

/**
 * Numbers of the WMS command center: space utilisation, load units by state, open internal tasks, shipments by state,
 * carrier cut-off countdowns and the dispatch trend of the last days.
 */
final class EnterpriseOverviewService
{
    public function __construct(private readonly WarehouseMapService $map) {}

    /**
     * @return array<string, mixed>
     */
    public function summary(string $tenantId, ?string $warehouseId, int $days = 7): array
    {
        $warehouse = $warehouseId !== null
            ? Warehouse::query()->find($warehouseId)
            : Warehouse::query()->where('is_active', true)->orderByDesc('is_primary')->orderBy('code')->first();
        $topology = $warehouse !== null ? $this->map->map($warehouse, 'occupancy') : null;
        $scope = static fn ($query) => $query->where('tenant_id', $tenantId)->when($warehouse !== null, static fn ($inner) => $inner->where('warehouse_id', $warehouse?->id));

        return [
            'warehouse' => $warehouse !== null ? ['id' => (string) $warehouse->id, 'code' => $warehouse->code, 'name' => $warehouse->name] : null,
            'space' => $topology !== null ? [
                'bins' => $topology['summary']['bins'],
                'occupied_bins' => $topology['summary']['occupied_bins'],
                'blocked_bins' => $topology['summary']['blocked_bins'],
                'average_occupancy_pct' => $topology['summary']['average_occupancy_pct'],
                'buckets' => $topology['buckets'],
            ] : null,
            'load_units' => $this->counts($scope(WmsLoadUnit::query()), LoadUnitStatus::values()),
            'open_tasks' => $this->openTasks($scope(WmsTask::query())),
            'shipments' => $this->counts($scope(WmsShipment::query()), ShipmentStatus::values()),
            'staged_units' => $scope(WmsLoadUnit::query())->where('status', LoadUnitStatus::Staged->value)->whereNull('parent_load_unit_id')->count(),
            'cutoffs' => $this->cutoffs($tenantId, $warehouse?->id !== null ? (string) $warehouse->id : null),
            'dispatch_trend' => $this->trend($scope(WmsShipment::query()), $days),
        ];
    }

    /**
     * @param  \Illuminate\Database\Eloquent\Builder<*>  $query
     * @param  list<string>  $statuses
     * @return array<string, int>
     */
    private function counts($query, array $statuses): array
    {
        $rows = $query->selectRaw('status, COUNT(*) AS total')->groupBy('status')->toBase()->pluck('total', 'status');

        return array_combine($statuses, array_map(static fn (string $status): int => (int) ($rows[$status] ?? 0), $statuses));
    }

    /**
     * @param  \Illuminate\Database\Eloquent\Builder<*>  $query
     * @return array<string, int>
     */
    private function openTasks($query): array
    {
        $rows = $query->whereIn('status', [WmsTask::Open, WmsTask::Assigned, WmsTask::InProgress])->selectRaw('task_type, COUNT(*) AS total')->groupBy('task_type')->toBase()->pluck('total', 'task_type');

        return array_combine(WmsTask::TaskTypes, array_map(static fn (string $type): int => (int) ($rows[$type] ?? 0), WmsTask::TaskTypes));
    }

    /**
     * Seconds until today's cut-off of every active carrier service (null once it has passed) and the shipments still open
     * for it.
     *
     * @return list<array<string, mixed>>
     */
    private function cutoffs(string $tenantId, ?string $warehouseId): array
    {
        $now = Carbon::now();
        $out = [];

        foreach (WmsCarrierService::query()->with('carrier:id,code,name')->where('tenant_id', $tenantId)->where('is_active', true)->whereNotNull('cutoff_time')->orderBy('cutoff_time')->get() as $service) {
            $cutoff = Carbon::parse($now->toDateString().' '.$service->cutoff_time);
            $open = WmsShipment::query()
                ->where('carrier_service_id', $service->id)
                ->whereIn('status', [ShipmentStatus::Draft->value, ShipmentStatus::Labelled->value, ShipmentStatus::Manifested->value])
                ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
                ->count();
            $out[] = [
                'service_id' => (string) $service->id,
                'service_code' => $service->code,
                'service_name' => $service->name,
                'carrier_name' => $service->carrier?->name,
                'cutoff_time' => substr((string) $service->cutoff_time, 0, 5),
                'seconds_remaining' => $cutoff->greaterThan($now) ? (int) $now->diffInSeconds($cutoff) : null,
                'open_shipments' => $open,
            ];
        }

        return $out;
    }

    /**
     * @param  Builder<WmsShipment>  $query
     * @return list<array{date: string, shipments: int}>
     */
    private function trend($query, int $days): array
    {
        $from = Carbon::now()->subDays($days - 1)->startOfDay();
        $dispatched = [];

        foreach ($query->where('status', ShipmentStatus::Dispatched->value)->where('dispatched_at', '>=', $from)->get(['dispatched_at']) as $shipment) {
            $day = (string) $shipment->dispatched_at?->toDateString();
            $dispatched[$day] = ($dispatched[$day] ?? 0) + 1;
        }

        $out = [];

        for ($offset = 0; $offset < $days; $offset++) {
            $date = $from->copy()->addDays($offset)->toDateString();
            $out[] = ['date' => $date, 'shipments' => (int) ($dispatched[$date] ?? 0)];
        }

        return $out;
    }
}
