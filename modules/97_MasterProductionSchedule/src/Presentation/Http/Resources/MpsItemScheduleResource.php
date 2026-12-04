<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsItemSchedule;

/**
 * @mixin MpsItemSchedule
 */
final class MpsItemScheduleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'horizon_id' => $this->mps_planning_horizon_id,
            'mfg_item_id' => $this->mfg_item_id,
            'product_id' => $this->product_id,
            'warehouse_id' => $this->warehouse_id,
            'lot_sizing_policy' => $this->lot_sizing_policy->value,
            'fixed_order_qty' => (float) $this->fixed_order_qty,
            'eoq_qty' => (float) $this->eoq_qty,
            'period_order_buckets' => $this->period_order_buckets,
            'minimum_order_qty' => (float) $this->minimum_order_qty,
            'order_multiple_qty' => (float) $this->order_multiple_qty,
            'lead_time_days' => $this->lead_time_days,
            'safety_stock_qty' => (float) $this->safety_stock_qty,
            'initial_on_hand_qty' => (float) $this->initial_on_hand_qty,
            'net_demand_consumption_rule' => $this->net_demand_consumption_rule?->value,
            'sales_quota_share_pct' => (float) $this->sales_quota_share_pct,
            'status' => $this->status->value,
        ];
    }
}
