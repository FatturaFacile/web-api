<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Queries;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Illuminate\Support\Collection;
use Modules\Cmms\Application\Services\AssetService;
use Modules\Cmms\Domain\Enums\OperationalStatus;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Domain\Enums\WorkOrderType;
use Modules\Cmms\Domain\Services\ReliabilityCalculator;
use Modules\Cmms\Domain\ValueObjects\ReliabilityMetrics;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsWorkOrder;

/**
 * MTBF / MTTR / availability per asset, rolled up through the hierarchy (a failure of a component counts for its sub-assembly, machine, line and plant), the
 * dashboard of the maintenance KPIs, the failure Pareto and the maintenance costs.
 */
final class ReliabilityQuery
{
    public function __construct(private readonly ReliabilityCalculator $calculator, private readonly AssetService $assets) {}

    /**
     * @return array{0: CarbonImmutable, 1: CarbonImmutable}
     */
    public function period(?string $from, ?string $to): array
    {
        $end = $to !== null && $to !== '' ? CarbonImmutable::parse($to)->endOfDay() : CarbonImmutable::now();
        $start = $from !== null && $from !== '' ? CarbonImmutable::parse($from)->startOfDay() : $end->subDays(90)->startOfDay();

        return [$start, $end];
    }

    /**
     * Reliability of every asset of the registry (or of the subtree of one), the failures of the descendants included.
     *
     * @return list<array<string, mixed>>
     */
    public function byAsset(CarbonImmutable $from, CarbonImmutable $to, ?string $rootId = null, ?string $level = null): array
    {
        $root = $rootId !== null ? CmmsAsset::query()->findOrFail($rootId) : null;
        $assets = CmmsAsset::query()
            ->when($root !== null, static fn ($query) => $query->where('path', 'like', $root->path.'%'))
            ->orderBy('path')
            ->get(['id', 'parent_id', 'code', 'name', 'asset_level', 'path', 'operating_hours_per_day']);

        $failures = $this->failures($from, $to);
        $rows = [];

        foreach ($assets as $asset) {
            if ($level !== null && $asset->asset_level->value !== $level) {
                continue;
            }

            $subtree = $failures->filter(static fn (array $failure): bool => str_starts_with($failure['path'], $asset->path))->all();
            $direct = $failures->where('asset_id', (string) $asset->id)->count();
            $metrics = $this->calculator->calculate(array_values($subtree), $from, $to, (float) $asset->operating_hours_per_day, CarbonImmutable::now());

            $rows[] = [
                'asset_id' => (string) $asset->id,
                'code' => $asset->code,
                'name' => $asset->name,
                'asset_level' => $asset->asset_level->value,
                'parent_id' => $asset->parent_id,
                'direct_failures' => $direct,
            ] + $metrics->toArray();
        }

        return $rows;
    }

    public function forAsset(CmmsAsset $asset, CarbonImmutable $from, CarbonImmutable $to): ReliabilityMetrics
    {
        $failures = $this->failures($from, $to)->filter(static fn (array $failure): bool => str_starts_with($failure['path'], $asset->path));

        return $this->calculator->calculate($failures->values()->all(), $from, $to, (float) $asset->operating_hours_per_day, CarbonImmutable::now());
    }

    /**
     * @return array<string, mixed>
     */
    public function summary(CmmsAsset $asset, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $subtree = $this->assets->subtreeIds($asset);
        $metrics = $this->forAsset($asset, $from, $to);

        return [
            'open_work_orders' => CmmsWorkOrder::query()->whereIn('asset_id', $subtree)->whereIn('status', WorkOrderStatus::openValues())->count(),
            'total_maintenance_cost' => round((float) CmmsWorkOrder::query()->whereIn('asset_id', $subtree)->where('status', '!=', WorkOrderStatus::Cancelled->value)->sum('total_cost'), 2),
            'availability_percentage' => $metrics->availabilityPercentage,
            'mtbf_hours' => $metrics->mtbfHours,
            'mttr_hours' => $metrics->mttrHours,
            'failures_count' => $metrics->failuresCount,
            'downtime_minutes' => $metrics->downtimeMinutes,
            'children_count' => CmmsAsset::query()->where('parent_id', $asset->id)->count(),
            'breadcrumb' => $this->assets->breadcrumb($asset),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function dashboard(CarbonImmutable $from, CarbonImmutable $to, ?string $assetId = null): array
    {
        $scope = $assetId !== null ? $this->assets->subtreeIds(CmmsAsset::query()->findOrFail($assetId)) : null;
        $inScope = static fn ($query) => $scope !== null ? $query->whereIn('asset_id', $scope) : $query;

        $equipment = $inScope(CmmsAsset::query())->where('operational_status', '!=', OperationalStatus::Decommissioned->value)->get(['id', 'parent_id', 'path', 'operating_hours_per_day']);
        $parents = $equipment->pluck('parent_id')->filter()->flip();
        $hoursPerDay = (float) $equipment->filter(static fn (CmmsAsset $asset): bool => ! $parents->has((string) $asset->id))->sum('operating_hours_per_day');

        $failures = $this->failures($from, $to);

        if ($scope !== null) {
            $failures = $failures->filter(static fn (array $failure): bool => in_array($failure['asset_id'], $scope, true));
        }

        $metrics = $this->calculator->calculate($failures->values()->all(), $from, $to, $hoursPerDay, CarbonImmutable::now());

        $orders = $inScope(CmmsWorkOrder::query())->where('status', '!=', WorkOrderStatus::Cancelled->value)->whereBetween('created_at', [$from, $to])->get(['id', 'type', 'status', 'labor_cost', 'parts_cost', 'total_cost']);
        $done = $orders->filter(static fn (CmmsWorkOrder $order): bool => in_array($order->status, [WorkOrderStatus::Completed, WorkOrderStatus::Closed], true));
        $preventive = $orders->filter(static fn (CmmsWorkOrder $order): bool => $order->type !== WorkOrderType::Corrective)->count();

        return $metrics->toArray() + [
            'open_work_orders' => $inScope(CmmsWorkOrder::query())->whereIn('status', WorkOrderStatus::openValues())->count(),
            'overdue_work_orders' => $inScope(CmmsWorkOrder::query())->whereIn('status', WorkOrderStatus::openValues())->whereDate('due_date', '<', now()->toDateString())->count(),
            'preventive_ratio' => $orders->count() > 0 ? round($preventive / $orders->count() * 100, 1) : 0.0,
            'maintenance_cost' => [
                'labor' => round((float) $orders->sum('labor_cost'), 2),
                'parts' => round((float) $orders->sum('parts_cost'), 2),
                'total' => round((float) $orders->sum('total_cost'), 2),
            ],
            'completed_work_orders' => $done->count(),
            'work_orders_by_status' => $orders->groupBy(static fn (CmmsWorkOrder $order): string => $order->status->value)->map->count()->all(),
            'work_orders_by_type' => $orders->groupBy(static fn (CmmsWorkOrder $order): string => $order->type->value)->map->count()->all(),
        ];
    }

    /**
     * Failure Pareto by asset or by cause (root cause, else failure mode), most frequent first with the cumulative share.
     *
     * @return list<array<string, mixed>>
     */
    public function pareto(CarbonImmutable $from, CarbonImmutable $to, string $by = 'asset', ?string $assetId = null): array
    {
        $failures = $this->failures($from, $to);

        if ($assetId !== null) {
            $scope = $this->assets->subtreeIds(CmmsAsset::query()->findOrFail($assetId));
            $failures = $failures->filter(static fn (array $failure): bool => in_array($failure['asset_id'], $scope, true));
        }

        $groups = $failures->groupBy(static fn (array $failure): string => $by === 'cause' ? mb_strtolower($failure['cause'] ?? '') : $failure['asset_id']);
        $total = max(1, $failures->count());
        $cumulative = 0;
        $rows = [];

        $sorted = $groups->map(static fn (Collection $group): array => [
            'first' => $group->first(),
            'count' => $group->count(),
            'downtime' => (int) $group->sum('downtime_minutes'),
        ])->sortBy([['count', 'desc'], ['downtime', 'desc']]);

        foreach ($sorted as $key => $group) {
            $cumulative += $group['count'];
            $rows[] = [
                'id' => $by === 'asset' ? (string) $key : null,
                'label' => $by === 'asset' ? $group['first']['asset_label'] : ($group['first']['cause'] ?? ''),
                'count' => $group['count'],
                'downtime_minutes' => $group['downtime'],
                'cumulative_percentage' => round($cumulative / $total * 100, 1),
            ];
        }

        return $rows;
    }

    /**
     * @return array{by_asset: list<array<string, mixed>>, by_month: list<array<string, mixed>>}
     */
    public function costs(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $orders = CmmsWorkOrder::query()
            ->with('asset:id,code,name')
            ->where('status', '!=', WorkOrderStatus::Cancelled->value)
            ->whereBetween('created_at', [$from, $to])
            ->get(['id', 'asset_id', 'created_at', 'labor_cost', 'parts_cost', 'total_cost']);

        $byAsset = $orders->groupBy('asset_id')->map(static function (Collection $group, string $assetId): array {
            $asset = $group->first()->asset;

            return [
                'asset_id' => $assetId,
                'code' => $asset?->code,
                'name' => $asset?->name,
                'labor' => round((float) $group->sum('labor_cost'), 2),
                'parts' => round((float) $group->sum('parts_cost'), 2),
                'total' => round((float) $group->sum('total_cost'), 2),
            ];
        })->sortByDesc('total')->values()->all();

        $byMonth = $orders->groupBy(static fn (CmmsWorkOrder $order): string => $order->created_at->format('Y-m'))->map(static fn (Collection $group, string $month): array => [
            'month' => $month,
            'labor' => round((float) $group->sum('labor_cost'), 2),
            'parts' => round((float) $group->sum('parts_cost'), 2),
            'total' => round((float) $group->sum('total_cost'), 2),
        ])->sortKeys()->values()->all();

        return ['by_asset' => $byAsset, 'by_month' => $byMonth];
    }

    /**
     * The corrective failures that overlap the period, with the path of their asset for the roll-up.
     *
     * @return Collection<int, array{asset_id: string, asset_label: string, path: string, failed_at: CarbonInterface, restored_at: CarbonInterface|null, started_at: CarbonInterface|null, completed_at: CarbonInterface|null, downtime_minutes: int, cause: string|null}>
     */
    private function failures(CarbonImmutable $from, CarbonImmutable $to): Collection
    {
        return CmmsWorkOrder::query()
            ->with('asset:id,code,name,path')
            ->where('type', WorkOrderType::Corrective->value)
            ->whereNotIn('status', [WorkOrderStatus::Draft->value, WorkOrderStatus::Cancelled->value])
            ->whereNotNull('failed_at')
            ->where('failed_at', '<=', $to)
            ->where(static fn ($query) => $query->whereNull('restored_at')->orWhere('restored_at', '>=', $from))
            ->get()
            ->filter(static fn (CmmsWorkOrder $order): bool => $order->asset !== null)
            ->map(static fn (CmmsWorkOrder $order): array => [
                'asset_id' => (string) $order->asset_id,
                'asset_label' => $order->asset->code.' — '.$order->asset->name,
                'path' => (string) $order->asset->path,
                'failed_at' => $order->failed_at ?? now(),
                'restored_at' => $order->restored_at,
                'started_at' => $order->started_at,
                'completed_at' => $order->completed_at,
                'downtime_minutes' => (int) $order->downtime_minutes,
                'cause' => $order->root_cause ?: $order->failure_mode,
            ])
            ->values();
    }
}
