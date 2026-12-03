<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\IndustrialEam\Application\Contracts\WorkCenterCapacityPort;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Models\EamCapacityBlock;
use Modules\IndustrialEam\Models\EamWorkOrder;

/**
 * The shared calendar of maintenance and production: the production operations scheduled on the work centers (read from the manufacturing module when it
 * is installed), the planned preventive and safety work orders, the breakdowns still running or just closed, and the capacity blocks. A production slot that
 * overlaps a maintenance slot of the same work center is flagged as a conflict.
 */
final class CalendarService
{
    public function __construct(private readonly WorkCenterCapacityPort $capacity, private readonly TenantContext $tenantContext) {}

    /**
     * @return array{from: string, to: string, items: list<array<string, mixed>>}
     */
    public function feed(CarbonImmutable $from, CarbonImmutable $to, ?string $workCenterId): array
    {
        $start = $from->startOfDay();
        $end = $to->endOfDay();
        $items = [];
        $listed = [];

        $orders = EamWorkOrder::query()
            ->with('asset:id,asset_code,name,work_center_id', 'plan:id,estimated_downtime_minutes')
            ->whereNotIn('status', [WorkOrderStatus::Cancelled->value])
            ->where(static function (Builder $query) use ($start, $end): void {
                $query->whereBetween('scheduled_for', [$start, $end])
                    ->orWhere(static fn (Builder $inner) => $inner->where('machine_stopped_at', '<=', $end)->where(static fn (Builder $open) => $open->whereNull('machine_restarted_at')->orWhere('machine_restarted_at', '>=', $start)));
            })
            ->when($workCenterId !== null, static fn (Builder $query) => $query->whereHas('asset', static fn (Builder $asset) => $asset->where('work_center_id', $workCenterId)))
            ->get();

        foreach ($orders as $order) {
            $isBreakdown = $order->maintenance_type === MaintenanceType::CorrectiveBreakdown;
            $starts = $isBreakdown ? ($order->machine_stopped_at ?? $order->scheduled_for) : ($order->scheduled_for ?? $order->machine_stopped_at);

            if ($starts === null) {
                continue;
            }

            $ends = $isBreakdown
                ? $order->machine_restarted_at
                : ($order->machine_restarted_at ?? $starts->copy()->addMinutes(max(60, $order->plan_id !== null ? $order->plan->estimated_downtime_minutes : 0)));

            $listed[(string) $order->id] = true;
            $items[] = [
                'id' => (string) $order->id,
                'kind' => $isBreakdown ? 'breakdown' : ($order->maintenance_type === MaintenanceType::SafetyInspection ? 'safety_inspection' : 'preventive'),
                'title' => $order->work_order_number.' · '.$order->asset->asset_code,
                'asset_id' => (string) $order->asset_id,
                'work_center_id' => $order->asset->work_center_id,
                'work_order_id' => (string) $order->id,
                'starts_at' => $starts->toIso8601String(),
                'ends_at' => $ends?->toIso8601String(),
                'status' => $order->status->value,
                'conflict' => false,
            ];
        }

        foreach ($this->capacity->overlapping($start, $end, $workCenterId) as $block) {
            if ($block->work_order_id !== null && isset($listed[(string) $block->work_order_id])) {
                continue;
            }

            $items[] = $this->blockItem($block);
        }

        $maintenance = array_values(array_filter($items, static fn (array $item): bool => $item['work_center_id'] !== null));
        $items = array_merge($items, $this->productionSlots($start, $end, $workCenterId, $maintenance));

        usort($items, static fn (array $a, array $b): int => strcmp((string) $a['starts_at'], (string) $b['starts_at']));

        return ['from' => $start->toDateString(), 'to' => $end->toDateString(), 'items' => $items];
    }

    /**
     * @return array<string, mixed>
     */
    private function blockItem(EamCapacityBlock $block): array
    {
        return [
            'id' => (string) $block->id,
            'kind' => 'capacity_block',
            'title' => $block->kind->value,
            'asset_id' => (string) $block->asset_id,
            'work_center_id' => $block->work_center_id,
            'work_order_id' => $block->work_order_id,
            'starts_at' => $block->starts_at->toIso8601String(),
            'ends_at' => $block->ends_at?->toIso8601String(),
            'status' => $block->released_at === null ? 'active' : 'released',
            'conflict' => false,
        ];
    }

    /**
     * Production operations of the manufacturing module scheduled in the period (one slot per scheduled day).
     *
     * @param  list<array<string, mixed>>  $maintenance
     * @return list<array<string, mixed>>
     */
    private function productionSlots(CarbonImmutable $start, CarbonImmutable $end, ?string $workCenterId, array $maintenance): array
    {
        if (! Schema::hasTable('mfg_production_order_operations')) {
            return [];
        }

        $rows = DB::table('mfg_production_order_operations')
            ->whereNull('deleted_at')
            ->where(fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $this->tenantContext->getTenantId()))
            ->whereBetween('scheduled_date', [$start->toDateString(), $end->toDateString()])
            ->whereNotIn(DB::raw('LOWER(status)'), ['completed', 'closed', 'cancelled', 'canceled'])
            ->when($workCenterId !== null, static fn ($query) => $query->where('work_center_id', $workCenterId))
            ->get(['id', 'production_order_id', 'work_center_id', 'operation_code', 'name', 'status', 'scheduled_date']);

        $slots = [];

        foreach ($rows as $row) {
            $day = CarbonImmutable::parse((string) $row->scheduled_date);
            $dayStart = $day->startOfDay();
            $dayEnd = $day->endOfDay();

            $conflict = false;

            foreach ($maintenance as $item) {
                if ($item['work_center_id'] !== (string) $row->work_center_id) {
                    continue;
                }

                $itemEnd = $item['ends_at'] !== null ? CarbonImmutable::parse((string) $item['ends_at']) : $end;

                if (CarbonImmutable::parse((string) $item['starts_at'])->lessThanOrEqualTo($dayEnd) && $itemEnd->greaterThanOrEqualTo($dayStart)) {
                    $conflict = true;
                    break;
                }
            }

            $slots[] = [
                'id' => (string) $row->id,
                'kind' => 'production',
                'title' => (string) ($row->name ?? $row->operation_code ?? $row->id),
                'asset_id' => null,
                'work_center_id' => (string) $row->work_center_id,
                'work_order_id' => null,
                'starts_at' => $dayStart->toIso8601String(),
                'ends_at' => $dayEnd->toIso8601String(),
                'status' => (string) $row->status,
                'conflict' => $conflict,
            ];
        }

        return $slots;
    }
}
