<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Infrastructure\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\MasterProductionSchedule\Domain\Enums\LotSizingPolicy;
use Modules\MasterProductionSchedule\Domain\Enums\MpsScheduleStatus;
use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ItemRef;
use Modules\MasterProductionSchedule\Domain\ValueObjects\ScheduleParameters;

/**
 * The master schedule of one finished or critical semi-finished item in one warehouse of a horizon.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $mps_planning_horizon_id
 * @property string $mfg_item_id
 * @property string|null $product_id
 * @property string|null $warehouse_id
 * @property LotSizingPolicy $lot_sizing_policy
 * @property string $fixed_order_qty
 * @property string $eoq_qty
 * @property int $period_order_buckets
 * @property string $minimum_order_qty
 * @property string $order_multiple_qty
 * @property int $lead_time_days
 * @property string $safety_stock_qty
 * @property string $initial_on_hand_qty
 * @property NetDemandConsumptionRule|null $net_demand_consumption_rule
 * @property string $sales_quota_share_pct
 * @property MpsScheduleStatus $status
 * @property-read MpsPlanningHorizon|null $horizon
 */
final class MpsItemSchedule extends BaseEnterpriseModel
{
    protected $table = 'mps_item_schedules';

    protected function casts(): array
    {
        return [
            'lot_sizing_policy' => LotSizingPolicy::class,
            'fixed_order_qty' => 'decimal:4',
            'eoq_qty' => 'decimal:4',
            'period_order_buckets' => 'integer',
            'minimum_order_qty' => 'decimal:4',
            'order_multiple_qty' => 'decimal:4',
            'lead_time_days' => 'integer',
            'safety_stock_qty' => 'decimal:4',
            'initial_on_hand_qty' => 'decimal:4',
            'net_demand_consumption_rule' => NetDemandConsumptionRule::class,
            'sales_quota_share_pct' => 'decimal:4',
            'status' => MpsScheduleStatus::class,
        ];
    }

    /**
     * @return BelongsTo<MpsPlanningHorizon, $this>
     */
    public function horizon(): BelongsTo
    {
        return $this->belongsTo(MpsPlanningHorizon::class, 'mps_planning_horizon_id');
    }

    /**
     * @return HasMany<MpsTimeBucket, $this>
     */
    public function buckets(): HasMany
    {
        return $this->hasMany(MpsTimeBucket::class, 'mps_item_schedule_id')->orderBy('bucket_index');
    }

    public function itemRef(): ItemRef
    {
        return new ItemRef($this->mfg_item_id, $this->product_id, $this->warehouse_id);
    }

    public function parameters(): ScheduleParameters
    {
        return new ScheduleParameters(
            $this->lot_sizing_policy,
            (float) $this->initial_on_hand_qty,
            (float) $this->safety_stock_qty,
            (float) $this->fixed_order_qty,
            (float) $this->eoq_qty,
            $this->period_order_buckets,
            (float) $this->minimum_order_qty,
            (float) $this->order_multiple_qty,
        );
    }

    /**
     * The consumption rule of the item, or the one of the horizon when the item has none of its own.
     */
    public function effectiveRule(MpsPlanningHorizon $horizon): NetDemandConsumptionRule
    {
        return $this->net_demand_consumption_rule ?? $horizon->net_demand_consumption_rule;
    }
}
