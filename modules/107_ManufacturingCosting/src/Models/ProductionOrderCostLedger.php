<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\ManufacturingCosting\Domain\Enums\CostValuationMethod;
use Modules\ManufacturingCosting\Domain\Enums\LedgerStatus;

/**
 * The cost ledger of a production order (1:1): planned versus actual cost per bucket, the applied overhead, the WIP balance and, once settled, the
 * actual unit cost and the value of the finished goods.
 *
 * @property string $production_order_id
 * @property string|null $standard_cost_rollup_version_id
 * @property CostValuationMethod $valuation_method
 * @property LedgerStatus $status
 * @property string $currency_code
 * @property string $planned_material_cost
 * @property string $actual_material_cost
 * @property string $planned_labor_cost
 * @property string $actual_labor_cost
 * @property string $planned_machine_cost
 * @property string $actual_machine_cost
 * @property string $planned_subcontracting_cost
 * @property string $actual_subcontracting_cost
 * @property string $planned_overhead_cost
 * @property string $applied_overhead_cost
 * @property string $co_product_allocated_cost
 * @property string $by_product_scrap_credit
 * @property string $current_wip_balance
 * @property string $settled_finished_goods_value
 * @property string $total_variance_amount
 * @property string $planned_labor_minutes
 * @property string $actual_labor_minutes
 * @property string $planned_machine_minutes
 * @property string $actual_machine_minutes
 * @property string $actual_unit_cost
 * @property string $standard_unit_cost
 * @property string $target_quantity
 * @property string $completed_quantity
 * @property string $scrapped_quantity
 * @property bool $post_to_gl
 * @property Carbon|null $settled_at
 * @property string|null $settled_by
 * @property string|null $settlement_journal_entry_id
 */
final class ProductionOrderCostLedger extends BaseEnterpriseModel
{
    /** Amount columns that make up the planned and the actual cost of the order. */
    public const array ActualBuckets = ['actual_material_cost', 'actual_labor_cost', 'actual_machine_cost', 'actual_subcontracting_cost', 'applied_overhead_cost'];

    protected $table = 'production_order_cost_ledgers';

    protected function casts(): array
    {
        $casts = [
            'valuation_method' => CostValuationMethod::class,
            'status' => LedgerStatus::class,
            'post_to_gl' => 'boolean',
            'settled_at' => 'datetime',
            'actual_unit_cost' => 'decimal:6',
            'standard_unit_cost' => 'decimal:6',
        ];

        foreach ([
            'planned_material_cost', 'actual_material_cost', 'planned_labor_cost', 'actual_labor_cost', 'planned_machine_cost', 'actual_machine_cost',
            'planned_subcontracting_cost', 'actual_subcontracting_cost', 'planned_overhead_cost', 'applied_overhead_cost', 'co_product_allocated_cost',
            'by_product_scrap_credit', 'current_wip_balance', 'settled_finished_goods_value', 'total_variance_amount', 'planned_labor_minutes',
            'actual_labor_minutes', 'planned_machine_minutes', 'actual_machine_minutes', 'target_quantity', 'completed_quantity', 'scrapped_quantity',
        ] as $column) {
            $casts[$column] = 'decimal:4';
        }

        return $casts;
    }

    public function isSettled(): bool
    {
        return $this->status === LedgerStatus::SettledClosed;
    }

    /**
     * @return BelongsTo<MfgProductionOrder, $this>
     */
    public function productionOrder(): BelongsTo
    {
        return $this->belongsTo(MfgProductionOrder::class, 'production_order_id');
    }

    /**
     * @return BelongsTo<StandardCostRollupVersion, $this>
     */
    public function rollupVersion(): BelongsTo
    {
        return $this->belongsTo(StandardCostRollupVersion::class, 'standard_cost_rollup_version_id');
    }

    /**
     * @return HasMany<ProductionCostLedgerEntry, $this>
     */
    public function entries(): HasMany
    {
        return $this->hasMany(ProductionCostLedgerEntry::class, 'cost_ledger_id')->orderBy('created_at')->orderBy('id');
    }

    /**
     * @return HasMany<ProductionCostVarianceBreakdown, $this>
     */
    public function variances(): HasMany
    {
        return $this->hasMany(ProductionCostVarianceBreakdown::class, 'cost_ledger_id');
    }
}
