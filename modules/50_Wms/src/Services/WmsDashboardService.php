<?php

declare(strict_types=1);

namespace Modules\Wms\Services;

use App\Models\SalesOrder;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\Inventory\Services\SalesOrderReservationService;
use Modules\Wms\Contracts\WmsOperationsFeed;
use Modules\Wms\Enterprise\Enums\ShipmentStatus;
use Modules\Wms\Enterprise\Models\WmsShipment;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveOrder;
use Modules\Wms\Models\WmsCrossDockOrder;
use Modules\Wms\Models\WmsDockAppointment;
use Modules\Wms\Models\WmsDockDoor;
use Modules\Wms\Models\WmsSlottingRecommendation;
use Modules\Wms\Models\WmsTask;
use Modules\Wms\Models\WmsWave;
use Modules\Wms\Picking\Enums\WaveOrderStatus;
use Modules\Wms\Picking\Services\WaveConsolidationService;

/**
 * The numbers of the warehouse floor: task throughput per day and type, the open work, the share of picks closed short and
 * the utilization of the dock doors (booked time over the operating time of the period).
 */
final class WmsDashboardService
{
    public function __construct(private readonly WmsOperationsFeed $feed) {}

    /**
     * @return array<string, mixed>
     */
    public function summary(string $tenantId, int $days, ?string $warehouseId, int $operatingHours): array
    {
        $to = now();
        $from = $to->copy()->subDays($days - 1)->startOfDay();
        $limit = (int) config('wms_logistics.dashboard.list_limit');

        return [
            'stock_alerts' => $this->feed->stockAlerts($tenantId, $warehouseId, $to, (int) config('wms_logistics.dashboard.expiry_horizon_days'), $limit),
            'inbound_queue' => $this->feed->inboundQueue($tenantId, $warehouseId, $to, (int) config('wms_logistics.dashboard.inbound_horizon_days'), $limit),
            'outbound_queue' => $this->outboundQueue($tenantId, $warehouseId, $limit),
            'dock_bays' => $this->dockBays($tenantId, $warehouseId, $to),
            'period' => ['from' => $from->toDateString(), 'to' => $to->toDateString(), 'days' => $days],
            'throughput' => $this->throughput($tenantId, $warehouseId, $from, $to),
            'open_tasks' => $this->openTasks($tenantId, $warehouseId),
            'pick_short_rate_percent' => $this->pickShortRate($tenantId, $warehouseId, $from, $to),
            'dock_utilization' => $this->dockUtilization($tenantId, $warehouseId, $from, $to, $days, $operatingHours),
            'pending_recommendations' => WmsSlottingRecommendation::query()->where('tenant_id', $tenantId)->where('status', WmsSlottingRecommendation::Pending)
                ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))->count(),
            'open_waves' => WmsWave::query()->where('tenant_id', $tenantId)->whereIn('status', [WmsWave::Planned, WmsWave::Released])
                ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))->count(),
            'open_cross_docks' => WmsCrossDockOrder::query()->where('tenant_id', $tenantId)->whereIn('status', [WmsCrossDockOrder::Planned, WmsCrossDockOrder::Received])
                ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))->count(),
        ];
    }

    /**
     * Orders waiting to be waved, picked, packed and shipped: counts by stage, the oldest orders in pick and pack, and the
     * shipments that have not left yet.
     *
     * @return array{totals: array<string, int>, orders: list<array<string, mixed>>, shipments: list<array<string, mixed>>}
     */
    private function outboundQueue(string $tenantId, ?string $warehouseId, int $limit): array
    {
        $activeWaves = PickingWave::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('status', WaveConsolidationService::ActiveWaveStatuses)
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->select('id');
        $waveOrders = static fn () => PickingWaveOrder::query()->where('tenant_id', $tenantId)->whereIn('picking_wave_id', $activeWaves);
        $pickStatuses = [WaveOrderStatus::Pending->value, WaveOrderStatus::Picking->value];
        $packStatuses = [WaveOrderStatus::Picked->value, WaveOrderStatus::Staged->value, WaveOrderStatus::ShortPicked->value];
        $openShipments = WmsShipment::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('status', [ShipmentStatus::Draft->value, ShipmentStatus::Labelled->value, ShipmentStatus::Manifested->value])
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId));
        $awaitingWave = SalesOrder::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('status', SalesOrderReservationService::RESERVABLE_STATUSES)
            ->when($warehouseId !== null, static fn ($query) => $query->where(static fn ($inner) => $inner->whereNull('warehouse_id')->orWhere('warehouse_id', $warehouseId)))
            ->whereNotIn('id', DB::table('picking_wave_orders as pwo')
                ->join('picking_waves as pw', 'pw.id', '=', 'pwo.picking_wave_id')
                ->where('pwo.tenant_id', $tenantId)
                ->whereNull('pw.deleted_at')
                ->whereNull('pwo.deleted_at')
                ->whereIn('pw.status', WaveConsolidationService::ActiveWaveStatuses)
                ->select('pwo.sales_order_id'))
            ->whereNotIn('id', DB::table('stock_pick_lists')
                ->where('origin_document_type', (new SalesOrder)->getMorphClass())
                ->whereNotIn('status', ['cancelled', 'shipped'])
                ->whereNotNull('origin_document_id')
                ->select('origin_document_id'))
            ->count();

        $orders = $waveOrders()
            ->whereIn('status', [...$pickStatuses, ...$packStatuses])
            ->with(['wave:id,wave_number,status,released_at,created_at', 'salesOrder:id,order_number'])
            ->orderBy('created_at')
            ->orderBy('sequence_no')
            ->limit($limit)
            ->get();

        return [
            'totals' => [
                'awaiting_wave' => $awaitingWave,
                'awaiting_pick' => $waveOrders()->whereIn('status', $pickStatuses)->count(),
                'awaiting_pack' => $waveOrders()->whereIn('status', $packStatuses)->count(),
                'awaiting_ship' => (clone $openShipments)->count(),
            ],
            'orders' => $orders->map(static fn (PickingWaveOrder $order): array => [
                'sales_order_id' => (string) $order->sales_order_id,
                'order_number' => $order->salesOrder?->order_number,
                'wave_id' => (string) $order->picking_wave_id,
                'wave_number' => $order->wave?->wave_number,
                'stage' => in_array($order->status, $pickStatuses, true) ? 'pick' : 'pack',
                'status' => $order->status,
                'since' => ($order->wave->released_at ?? $order->created_at)?->toIso8601String(),
            ])->all(),
            'shipments' => $openShipments->orderBy('planned_at')->orderBy('shipment_number')->limit($limit)->get()->map(static fn (WmsShipment $shipment): array => [
                'id' => (string) $shipment->id,
                'shipment_number' => $shipment->shipment_number,
                'status' => $shipment->status,
                'planned_at' => $shipment->planned_at?->toIso8601String(),
                'parcels_count' => (int) $shipment->parcels_count,
                'pallets_count' => (int) $shipment->pallets_count,
            ])->all(),
        ];
    }

    /**
     * Live state of the dock doors: blocked (inactive), occupied (a carrier is checked in) or free, with the carrier at the door
     * and the next booking.
     *
     * @return array{totals: array<string, int>, doors: list<array<string, mixed>>}
     */
    private function dockBays(string $tenantId, ?string $warehouseId, Carbon $now): array
    {
        $doors = WmsDockDoor::query()->where('tenant_id', $tenantId)
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->orderBy('code')->get();
        $appointments = WmsDockAppointment::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('dock_door_id', $doors->modelKeys())
            ->whereIn('status', [WmsDockAppointment::CheckedIn, WmsDockAppointment::Scheduled])
            ->orderBy('starts_at')
            ->get();
        $totals = ['free' => 0, 'occupied' => 0, 'blocked' => 0];
        $rows = [];

        foreach ($doors as $door) {
            $mine = $appointments->where('dock_door_id', $door->id);
            $current = $mine->firstWhere('status', WmsDockAppointment::CheckedIn);
            $next = $mine->first(static fn (WmsDockAppointment $appointment): bool => $appointment->status === WmsDockAppointment::Scheduled && $appointment->ends_at->greaterThan($now));
            $status = ! $door->is_active ? 'blocked' : ($current !== null ? 'occupied' : 'free');
            $totals[$status]++;
            $rows[] = [
                'door_id' => (string) $door->id,
                'code' => $door->code,
                'name' => $door->name,
                'warehouse_id' => (string) $door->warehouse_id,
                'direction' => $door->direction,
                'status' => $status,
                'current' => $current !== null ? ['carrier_name' => $current->carrier_name, 'reference' => $current->reference, 'direction' => $current->direction, 'since' => ($current->checked_in_at ?? $current->starts_at)->toIso8601String()] : null,
                'next' => $next !== null ? ['carrier_name' => $next->carrier_name, 'reference' => $next->reference, 'direction' => $next->direction, 'starts_at' => $next->starts_at->toIso8601String()] : null,
            ];
        }

        return ['totals' => $totals + ['total' => count($rows)], 'doors' => $rows];
    }

    /**
     * Tasks closed by the operators (completed or short) per day, in total and by type.
     *
     * @return array{total: int, by_type: array<string, int>, per_day: list<array<string, int|string>>}
     */
    private function throughput(string $tenantId, ?string $warehouseId, Carbon $from, Carbon $to): array
    {
        $rows = WmsTask::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('status', [WmsTask::Completed, WmsTask::ShortCompleted])
            ->whereBetween('completed_at', [$from, $to])
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->get(['task_type', 'completed_at']);

        $byType = array_fill_keys(WmsTask::TaskTypes, 0);
        $perDay = [];

        for ($day = $from->copy(); $day->lessThanOrEqualTo($to); $day->addDay()) {
            $perDay[$day->toDateString()] = ['total' => 0, ...array_fill_keys(WmsTask::TaskTypes, 0)];
        }

        foreach ($rows as $row) {
            $byType[$row->task_type]++;
            $date = $row->completed_at->toDateString();

            if (isset($perDay[$date])) {
                $perDay[$date]['total']++;
                $perDay[$date][$row->task_type]++;
            }
        }

        $days = [];

        foreach ($perDay as $date => $counts) {
            $days[] = ['date' => $date, ...$counts];
        }

        return ['total' => $rows->count(), 'by_type' => $byType, 'per_day' => $days];
    }

    /**
     * @return array{by_status: array<string, int>, by_type: array<string, int>, total: int}
     */
    private function openTasks(string $tenantId, ?string $warehouseId): array
    {
        $open = [WmsTask::Open, WmsTask::Assigned, WmsTask::InProgress];
        $rows = WmsTask::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('status', $open)
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->groupBy('status', 'task_type')
            ->selectRaw('status, task_type, COUNT(*) as total')
            ->toBase()
            ->get();

        $byStatus = array_fill_keys($open, 0);
        $byType = array_fill_keys(WmsTask::TaskTypes, 0);

        foreach ($rows as $row) {
            $byStatus[$row->status] += (int) $row->total;
            $byType[$row->task_type] += (int) $row->total;
        }

        return ['by_status' => $byStatus, 'by_type' => $byType, 'total' => array_sum($byStatus)];
    }

    /**
     * Share of the pick tasks closed in the period that were closed short; null when none was closed.
     */
    private function pickShortRate(string $tenantId, ?string $warehouseId, Carbon $from, Carbon $to): ?string
    {
        $counts = WmsTask::query()
            ->where('tenant_id', $tenantId)
            ->where('task_type', 'pick')
            ->whereIn('status', [WmsTask::Completed, WmsTask::ShortCompleted])
            ->whereBetween('completed_at', [$from, $to])
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->groupBy('status')
            ->selectRaw('status, COUNT(*) as total')
            ->toBase()
            ->pluck('total', 'status');
        $short = (int) ($counts[WmsTask::ShortCompleted] ?? 0);
        $closed = $short + (int) ($counts[WmsTask::Completed] ?? 0);

        return $closed === 0 ? null : bcround(bcdiv(bcmul((string) $short, '100', 8), (string) $closed, 8), 2, \RoundingMode::HalfAwayFromZero);
    }

    /**
     * Booked minutes of the appointments (clipped to the period) over the operating minutes of the period, per active door
     * and overall; capped at 100.
     *
     * @return array{overall_percent: string, doors: list<array<string, mixed>>}
     */
    private function dockUtilization(string $tenantId, ?string $warehouseId, Carbon $from, Carbon $to, int $days, int $operatingHours): array
    {
        $doors = WmsDockDoor::query()->where('tenant_id', $tenantId)->where('is_active', true)
            ->when($warehouseId !== null, static fn ($query) => $query->where('warehouse_id', $warehouseId))
            ->orderBy('code')->get(['id', 'code', 'name']);
        $appointments = WmsDockAppointment::query()
            ->where('tenant_id', $tenantId)
            ->whereIn('dock_door_id', $doors->modelKeys())
            ->whereIn('status', [WmsDockAppointment::Scheduled, WmsDockAppointment::CheckedIn, WmsDockAppointment::Completed])
            ->where('starts_at', '<', $to)
            ->where('ends_at', '>', $from)
            ->get(['dock_door_id', 'starts_at', 'ends_at'])
            ->groupBy('dock_door_id');

        $available = $days * $operatingHours * 60;
        $rows = [];
        $bookedTotal = 0;

        foreach ($doors as $door) {
            $booked = 0;

            foreach ($appointments->get($door->id, []) as $appointment) {
                $start = $appointment->starts_at->greaterThan($from) ? $appointment->starts_at : $from;
                $end = $appointment->ends_at->lessThan($to) ? $appointment->ends_at : $to;
                $booked += max(0, (int) $start->diffInMinutes($end, true));
            }

            $bookedTotal += $booked;
            $rows[] = ['door_id' => $door->id, 'code' => $door->code, 'name' => $door->name, 'booked_hours' => bcdiv((string) $booked, '60', 2), 'utilization_percent' => $this->percent($booked, $available)];
        }

        return ['overall_percent' => $this->percent($bookedTotal, $available * max(1, $doors->count())), 'doors' => $rows];
    }

    private function percent(int $booked, int $available): string
    {
        if ($available <= 0) {
            return '0.00';
        }

        $percent = bcround(bcdiv(bcmul((string) $booked, '100', 8), (string) $available, 8), 2, \RoundingMode::HalfAwayFromZero);

        return bccomp($percent, '100', 2) > 0 ? '100.00' : $percent;
    }
}
