<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Modules\Manufacturing\Models\MfgItem;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\Manufacturing\Support\Money;
use Modules\ManufacturingCosting\Application\Services\ProductionOrderSettlementPlanner;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Domain\Services\VarianceCalculator;
use Modules\ManufacturingCosting\Models\CoProductCostAllocationRule;
use Modules\ManufacturingCosting\Models\ProductionCostLedgerEntry;
use Modules\ManufacturingCosting\Models\ProductionCostVarianceBreakdown;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;
use Modules\ManufacturingCosting\Models\StandardCostItemBreakdown;
use Modules\ManufacturingCosting\Models\StandardCostRollupNode;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;

/**
 * Read side of the manufacturing costing module: rollup versions with their item summaries and trees, order cost ledgers and the cost sheet of an order.
 */
final readonly class CostingQueries
{
    public function __construct(private ProductionOrderSettlementPlanner $planner) {}

    /**
     * @return LengthAwarePaginator<int, StandardCostRollupVersion>
     */
    public function versions(?int $fiscalYear, ?string $status, int $perPage): LengthAwarePaginator
    {
        return StandardCostRollupVersion::query()
            ->when($fiscalYear !== null, static fn ($query) => $query->where('fiscal_year', $fiscalYear))
            ->when($status !== null, static fn ($query) => $query->where('status', $status))
            ->orderByDesc('fiscal_year')->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function version(string $id): StandardCostRollupVersion
    {
        return StandardCostRollupVersion::query()->whereKey($id)->first() ?? throw ManufacturingCostingException::notFound('version_not_found');
    }

    /**
     * Item summaries of a version, with the code and name of the item.
     *
     * @return LengthAwarePaginator<int, StandardCostItemBreakdown>
     */
    public function versionItems(string $versionId, ?string $search, int $perPage): LengthAwarePaginator
    {
        $this->version($versionId);
        $page = StandardCostItemBreakdown::query()
            ->where('rollup_version_id', $versionId)
            ->when($search !== null, static fn ($query) => $query->whereIn('mfg_item_id', MfgItem::query()->where(static fn ($inner) => $inner->whereRaw('LOWER(item_code) LIKE ?', ['%'.mb_strtolower($search).'%'])->orWhereRaw('LOWER(name) LIKE ?', ['%'.mb_strtolower($search).'%']))->select('id')))
            ->orderByDesc('low_level')->orderByDesc('total_standard_unit_cost')
            ->paginate($perPage);

        $items = MfgItem::query()->whereIn('id', collect($page->items())->pluck('mfg_item_id'))->get()->keyBy('id');
        foreach ($page->items() as $breakdown) {
            $item = $items->get($breakdown->mfg_item_id);
            $breakdown->setAttribute('item_code', $item?->item_code);
            $breakdown->setAttribute('item_name', $item?->name);
        }

        return $page;
    }

    /**
     * The exploded tree of one root item of a version (the first root when none is given), in depth-first order.
     *
     * @return Collection<int, StandardCostRollupNode>
     */
    public function tree(string $versionId, ?string $rootItemId): Collection
    {
        $version = $this->version($versionId);
        $root = $rootItemId ?? ($version->root_item_ids[0] ?? null);
        if ($root === null) {
            return new Collection;
        }

        return StandardCostRollupNode::query()->where('rollup_version_id', $versionId)->where('root_item_id', $root)->orderBy('sequence')->get();
    }

    /**
     * @return LengthAwarePaginator<int, ProductionOrderCostLedger>
     */
    public function ledgers(?string $status, ?string $search, int $perPage): LengthAwarePaginator
    {
        return ProductionOrderCostLedger::query()->with('productionOrder.mfgItem')
            ->when($status !== null, static fn ($query) => $query->where('status', $status))
            ->when($search !== null, static fn ($query) => $query->whereIn('production_order_id', MfgProductionOrder::query()->whereRaw('LOWER(order_number) LIKE ?', ['%'.mb_strtolower($search).'%'])->select('id')))
            ->orderByDesc('updated_at')
            ->paginate($perPage);
    }

    /**
     * Production orders that have no cost ledger yet but moved material or time (so the cost sheet can open them).
     *
     * @return Collection<int, MfgProductionOrder>
     */
    public function ordersWithoutLedger(int $limit = 50): Collection
    {
        return MfgProductionOrder::query()->with('mfgItem')
            ->whereIn('status', ['released', 'in_progress', 'completed'])
            ->whereNotIn('id', ProductionOrderCostLedger::query()->select('production_order_id'))
            ->orderByDesc('updated_at')->limit($limit)->get();
    }

    /**
     * @return Collection<int, ProductionCostLedgerEntry>
     */
    public function entries(string $orderId, ?string $type): Collection
    {
        return ProductionCostLedgerEntry::query()->where('production_order_id', $orderId)
            ->when($type !== null, static fn ($query) => $query->where('entry_type', $type))
            ->orderBy('created_at')->orderBy('id')->limit(1000)->get();
    }

    /**
     * @return Collection<int, ProductionCostVarianceBreakdown>
     */
    public function variances(string $orderId): Collection
    {
        return ProductionCostVarianceBreakdown::query()->where('production_order_id', $orderId)->orderByRaw("CASE WHEN scope = 'order' THEN 0 ELSE 1 END")->orderBy('line_reference')->get();
    }

    /**
     * @return Collection<int, CoProductCostAllocationRule>
     */
    public function rules(?string $bomId): Collection
    {
        return CoProductCostAllocationRule::query()->when($bomId !== null, static fn ($query) => $query->where('bom_id', $bomId))->orderBy('product_type')->get();
    }

    /**
     * The cost sheet of an order: planned against actual cost per bucket, the WIP balance, the unit costs, the waterfall from standard to actual cost and
     * the settlement preview (the stored settlement once the order is settled).
     *
     * @return array<string, mixed>
     */
    public function costSheet(string $orderId): array
    {
        /** @var MfgProductionOrder $order */
        $order = MfgProductionOrder::query()->with('mfgItem')->whereKey($orderId)->first() ?? throw ManufacturingCostingException::notFound('order_not_found');
        $ledger = ProductionOrderCostLedger::query()->where('production_order_id', $order->id)->first();
        $method = $ledger?->valuation_method ?? (CostValuationMethod::tryFrom((string) config('manufacturing_costing.default_valuation_method')) ?? CostValuationMethod::StandardCost);

        $plan = in_array($order->status, ['planned', 'cancelled'], true) ? null : $this->planner->plan($order, $ledger, $method);
        $settled = $ledger?->isSettled() === true;

        return [
            'order' => [
                'id' => (string) $order->id, 'order_number' => $order->order_number, 'status' => $order->status, 'item_id' => (string) $order->mfg_item_id,
                'item_code' => $order->mfgItem?->item_code, 'item_name' => $order->mfgItem?->name, 'target_quantity' => (float) $order->target_quantity,
                'completed_quantity' => (float) $order->completed_quantity, 'scrapped_quantity' => (float) $order->scrapped_quantity, 'uom' => $order->uom,
            ],
            'ledger' => $ledger !== null ? $this->ledgerSummary($ledger) : null,
            'buckets' => $this->buckets($order, $ledger),
            'wip_balance' => (float) ($ledger?->current_wip_balance ?? $order->wipBalance()),
            'planned_unit_cost' => (float) $order->standardUnitCost(),
            'actual_unit_cost' => $plan !== null ? (float) $plan['actual_unit_cost'] : 0.0,
            'waterfall' => $plan !== null ? $this->waterfall($plan, $settled ? $this->storedTotals($order->id) : null) : [],
            'settlement' => $plan !== null ? $this->settlementSummary($plan) : null,
            'is_settled' => $settled,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function ledgerSummary(ProductionOrderCostLedger $ledger): array
    {
        return [
            'id' => (string) $ledger->id, 'status' => $ledger->status->value, 'valuation_method' => $ledger->valuation_method->value, 'post_to_gl' => (bool) $ledger->post_to_gl,
            'standard_cost_rollup_version_id' => $ledger->standard_cost_rollup_version_id, 'settled_at' => $ledger->settled_at?->toIso8601String(),
            'settled_finished_goods_value' => (float) $ledger->settled_finished_goods_value, 'total_variance_amount' => (float) $ledger->total_variance_amount,
            'co_product_allocated_cost' => (float) $ledger->co_product_allocated_cost, 'by_product_scrap_credit' => (float) $ledger->by_product_scrap_credit,
        ];
    }

    /**
     * Planned against actual per cost bucket; positive variance = actual above plan.
     *
     * @return list<array{key: string, planned: float, actual: float, variance: float}>
     */
    private function buckets(MfgProductionOrder $order, ?ProductionOrderCostLedger $ledger): array
    {
        $target = Money::of($order->target_quantity);
        $overheadPlanned = Money::mul($order->std_unit_overhead_cost, $target);
        $rows = $ledger !== null
            ? [
                'material' => [$ledger->planned_material_cost, $ledger->actual_material_cost], 'labor' => [$ledger->planned_labor_cost, $ledger->actual_labor_cost],
                'machine' => [$ledger->planned_machine_cost, $ledger->actual_machine_cost], 'subcontracting' => [$ledger->planned_subcontracting_cost, $ledger->actual_subcontracting_cost],
                'overhead' => [$ledger->planned_overhead_cost, $ledger->applied_overhead_cost],
            ]
            : [
                'material' => [Money::mul($order->std_unit_material_cost, $target), $order->actual_material_cost], 'labor' => [Money::mul($order->std_unit_labor_cost, $target), $order->actual_labor_cost],
                'machine' => ['0', '0'], 'subcontracting' => [Money::mul($order->std_unit_subcontract_cost, $target), $order->actual_subcontract_cost],
                'overhead' => [$overheadPlanned, $order->actual_overhead_cost],
            ];

        $result = [];
        foreach ($rows as $key => [$planned, $actual]) {
            $result[] = ['key' => $key, 'planned' => (float) Money::round($planned, 4), 'actual' => (float) Money::round($actual, 4), 'variance' => (float) Money::round(Money::sub($actual, $planned), 4)];
        }

        return $result;
    }

    /**
     * Standard cost for the output, one delta per variance and the actual cost of the main product.
     *
     * @param  array<string, mixed>  $plan
     * @param  array<string, string>|null  $stored  the totals stored at settlement
     * @return list<array{key: string, type: string, value: float}>
     */
    private function waterfall(array $plan, ?array $stored): array
    {
        $totals = $stored ?? $plan['variance_totals'];
        $steps = [['key' => 'standard_cost', 'type' => 'total', 'value' => (float) $plan['standard_for_output']]];
        foreach (VarianceCalculator::VarianceColumns as $column) {
            $steps[] = ['key' => $column, 'type' => 'delta', 'value' => (float) ($totals[$column] ?? 0)];
        }
        $steps[] = ['key' => 'actual_cost', 'type' => 'total', 'value' => (float) $plan['actual']['main_product']];

        return $steps;
    }

    /**
     * @return array<string, string>
     */
    private function storedTotals(string $orderId): array
    {
        $row = ProductionCostVarianceBreakdown::query()->where('production_order_id', $orderId)->where('scope', 'order')->first();

        return $row === null ? [] : collect(VarianceCalculator::VarianceColumns)->mapWithKeys(static fn (string $column): array => [$column => (string) $row->getAttribute($column)])->all();
    }

    /**
     * @param  array<string, mixed>  $plan
     * @return array<string, mixed>
     */
    private function settlementSummary(array $plan): array
    {
        return [
            'valuation_method' => $plan['valuation_method'], 'output_quantity' => (float) $plan['output_quantity'], 'wip_before' => (float) $plan['wip_before'],
            'actual' => array_map('floatval', $plan['actual']), 'standard_for_output' => (float) $plan['standard_for_output'], 'actual_unit_cost' => (float) $plan['actual_unit_cost'],
            'standard_unit_cost' => (float) $plan['standard_unit_cost'], 'finished_goods_value' => (float) $plan['finished_goods_value'], 'total_variance' => (float) $plan['total_variance'],
            'identity_holds' => (bool) $plan['identity_holds'],
            'co_products' => array_map(static fn (array $row): array => ['item_id' => $row['item_id'], 'quantity' => (float) $row['quantity'], 'share_percentage' => (float) $row['share_percentage'], 'allocated_cost' => (float) $row['allocated_cost'], 'unit_cost' => (float) $row['unit_cost']], $plan['co_products']),
        ];
    }
}
