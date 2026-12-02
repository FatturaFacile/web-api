<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\IndustrialCostAccounting\Domain\Enums\RunStatus;
use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;
use Modules\IndustrialCostAccounting\Models\AbcActivityPool;
use Modules\IndustrialCostAccounting\Models\AbcProductCostCalculation;
use Modules\IndustrialCostAccounting\Models\CostAllocationCascadeRun;
use Modules\IndustrialCostAccounting\Models\WipInventoryValuation;

/**
 * Read side: runs, the BAB matrix, the Sankey cost flow graph, the ABC calculations and the valuation lines.
 */
final class IndustrialCostQueries
{
    /**
     * @return LengthAwarePaginator<int, CostAllocationCascadeRun>
     */
    public function runs(?int $year, ?int $month, ?string $status, int $perPage): LengthAwarePaginator
    {
        return CostAllocationCascadeRun::query()
            ->when($year !== null, fn ($q) => $q->where('period_year', $year))
            ->when($month !== null, fn ($q) => $q->where('period_month', $month))
            ->when($status !== null, fn ($q) => $q->where('status', $status))
            ->latest('created_at')->paginate($perPage);
    }

    public function run(string $id): CostAllocationCascadeRun
    {
        return CostAllocationCascadeRun::query()->with('results.costCenter')->findOrFail($id);
    }

    /**
     * The BAB sheet: one column per cost center, one row per cost tier (primary fixed and variable, imputed, secondary in / out, total, hours, rates).
     *
     * @return array{run: CostAllocationCascadeRun, columns: list<array<string, mixed>>, rows: list<array{key: string, values: array<string, float>}>, transfers: array<int, mixed>}
     */
    public function babMatrix(string $runId): array
    {
        $run = $this->run($runId);
        $results = $run->results->sortBy(static fn ($r): array => [data_get($r, 'costCenter.allocation_order', 0), data_get($r, 'costCenter.code', '')]);
        $tiers = [
            'primary_fixed' => 'primary_fixed_costs', 'primary_variable' => 'primary_variable_costs', 'kalkulatorische' => 'kalkulatorische_costs',
            'secondary_received' => 'secondary_received_costs', 'secondary_ceded' => 'secondary_ceded_costs', 'total' => 'total_allocated_cost',
            'actual_hours' => 'actual_hours', 'standard_hours' => 'standard_hours_allowed', 'normal_hours' => 'capacity_normal_hours',
            'actual_rate' => 'actual_hourly_rate', 'standard_rate' => 'standard_hourly_rate',
        ];
        $rows = [];

        foreach ($tiers as $key => $column) {
            $values = [];

            foreach ($results as $result) {
                $value = (float) $result->{$column};
                $values[$result->cost_center_id] = $key === 'secondary_ceded' ? -$value : $value;
            }

            $rows[] = ['key' => $key, 'values' => $values];
        }

        return [
            'run' => $run,
            'columns' => $results->map(static fn ($r): array => [
                'cost_center_id' => $r->cost_center_id, 'code' => $r->costCenter?->code, 'name' => $r->costCenter?->name, 'category' => $r->costCenter?->category->value,
            ])->values()->all(),
            'rows' => $rows,
            'transfers' => ($run->step_down_allocations_json['transfers'] ?? []),
        ];
    }

    /**
     * Sankey graph: primary costs → cost centers → centers (secondary) → ABC pools → products → net margin.
     *
     * @return array{run_id: string, nodes: list<array{id: string, kind: string, label: string}>, links: list<array{source: string, target: string, value: float}>}
     */
    public function sankey(?string $runId, ?int $year, ?int $month): array
    {
        $run = CostAllocationCascadeRun::query()
            ->when($runId !== null, fn ($q) => $q->whereKey($runId))
            ->when($runId === null && $year !== null, fn ($q) => $q->where('period_year', $year))
            ->when($runId === null && $month !== null, fn ($q) => $q->where('period_month', $month))
            ->orderByRaw("CASE status WHEN '".RunStatus::CLOSED->value."' THEN 0 WHEN '".RunStatus::EXPORTED->value."' THEN 0 ELSE 1 END")
            ->latest('created_at')->with('results.costCenter')->first();

        if ($run === null) {
            throw IndustrialCostException::notFound('run_not_found');
        }

        $nodes = [];
        $links = [];
        $node = static function (string $id, string $kind, string $label) use (&$nodes): void {
            $nodes[$id] ??= ['id' => $id, 'kind' => $kind, 'label' => $label];
        };
        $link = static function (string $source, string $target, float $value) use (&$links): void {
            if ($value > 0.0) {
                $key = $source.'>'.$target;
                $links[$key] = ['source' => $source, 'target' => $target, 'value' => round(($links[$key]['value'] ?? 0.0) + $value, 4)];
            }
        };

        $node('primary:payables', 'primary', 'payables');
        $node('primary:imputed', 'primary', 'imputed');

        foreach ($run->results as $result) {
            $center = $result->costCenter;

            if ($center === null) {
                continue;
            }

            $node('center:'.$center->id, 'center', $center->code.' · '.$center->name);
            $link('primary:payables', 'center:'.$center->id, (float) $result->primary_fixed_costs + (float) $result->primary_variable_costs);
            $link('primary:imputed', 'center:'.$center->id, (float) $result->kalkulatorische_costs);
        }

        $byCode = $run->results->mapWithKeys(static fn ($r): array => [$r->costCenter?->code => $r->cost_center_id])->all();

        foreach ($run->step_down_allocations_json['transfers'] ?? [] as $transfer) {
            if (isset($byCode[$transfer['from']], $byCode[$transfer['to']])) {
                $link('center:'.$byCode[$transfer['from']], 'center:'.$byCode[$transfer['to']], (float) $transfer['amount']);
            }
        }

        foreach (AbcActivityPool::query()->get() as $pool) {
            $node('pool:'.$pool->id, 'pool', $pool->code.' · '.$pool->name);

            if ($pool->cost_center_id !== null && isset($nodes['center:'.$pool->cost_center_id])) {
                $link('center:'.$pool->cost_center_id, 'pool:'.$pool->id, (float) $pool->total_activity_cost);
            }
        }

        $calculations = AbcProductCostCalculation::query()->where(fn ($q) => $q->where('run_id', $run->id)->orWhereNull('run_id'))->latest('created_at')->limit(50)->get();

        foreach ($calculations as $calculation) {
            $productKey = 'product:'.($calculation->product_id ?? $calculation->id);
            $node($productKey, 'product', (string) ($calculation->lot_number ?? $calculation->product_id ?? $calculation->id));

            foreach ($calculation->abc_indirect_activities_json ?? [] as $activity) {
                $poolId = AbcActivityPool::query()->where('code', $activity['pool'])->value('id');

                if ($poolId !== null) {
                    $link('pool:'.$poolId, $productKey, (float) $activity['cost']);
                }
            }

            if ((float) $calculation->contribution_margin_3 > 0) {
                $node('margin', 'margin', 'margin');
                $link($productKey, 'margin', (float) $calculation->contribution_margin_3);
            }
        }

        // Drop nodes that no link touches and keep the graph acyclic for the renderer (a transfer back to an earlier node is skipped).
        $used = [];

        foreach ($links as $l) {
            $used[$l['source']] = $used[$l['target']] = true;
        }

        return [
            'run_id' => $run->id,
            'nodes' => array_values(array_filter($nodes, static fn (array $n): bool => isset($used[$n['id']]))),
            'links' => array_values($this->acyclic($links)),
        ];
    }

    /**
     * @return LengthAwarePaginator<int, AbcProductCostCalculation>
     */
    public function calculations(?string $productFamily, ?bool $eroding, int $perPage): LengthAwarePaginator
    {
        return AbcProductCostCalculation::query()
            ->when($productFamily !== null, fn ($q) => $q->where('product_family', $productFamily))
            ->when($eroding !== null, fn ($q) => $q->where('is_low_volume_margin_erosion', $eroding))
            ->latest('created_at')->paginate($perPage);
    }

    /**
     * @return LengthAwarePaginator<int, WipInventoryValuation>
     */
    public function valuations(?int $year, ?int $month, ?string $standard, int $perPage): LengthAwarePaginator
    {
        return WipInventoryValuation::query()
            ->when($year !== null, fn ($q) => $q->where('fiscal_year', $year))
            ->when($month !== null, fn ($q) => $q->where('period_month', $month))
            ->when($standard !== null, fn ($q) => $q->where('accounting_standard', $standard))
            ->orderBy('item_type')->orderBy('product_label')->paginate($perPage);
    }

    /**
     * Removes the links that close a cycle (a Sankey needs a DAG): depth-first, a back edge is dropped.
     *
     * @param  array<string, array{source: string, target: string, value: float}>  $links
     * @return array<string, array{source: string, target: string, value: float}>
     */
    private function acyclic(array $links): array
    {
        $graph = [];

        foreach ($links as $key => $l) {
            $graph[$l['source']][$key] = $l['target'];
        }

        $state = [];
        $drop = [];
        $visit = function (string $node) use (&$visit, &$state, &$drop, $graph): void {
            $state[$node] = 1;

            foreach ($graph[$node] ?? [] as $key => $target) {
                if (($state[$target] ?? 0) === 1) {
                    $drop[$key] = true;
                } elseif (($state[$target] ?? 0) === 0) {
                    $visit($target);
                }
            }

            $state[$node] = 2;
        };

        foreach (array_keys($graph) as $node) {
            if (($state[$node] ?? 0) === 0) {
                $visit($node);
            }
        }

        return array_diff_key($links, $drop);
    }
}
