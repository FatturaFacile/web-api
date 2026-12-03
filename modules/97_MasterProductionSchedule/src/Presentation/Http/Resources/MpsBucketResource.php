<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Presentation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MasterProductionSchedule\Infrastructure\Models\MpsTimeBucket;

/**
 * One cell column of the matrix: the eight metric lines of a bucket plus its governance flags.
 *
 * @mixin MpsTimeBucket
 */
final class MpsBucketResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'schedule_id' => $this->mps_item_schedule_id,
            'bucket_index' => $this->bucket_index,
            'period_start' => $this->period_start->toDateString(),
            'period_end' => $this->period_end->toDateString(),
            'working_days_count' => $this->working_days_count,
            'time_fence_zone' => $this->time_fence_zone->value,
            'is_frozen' => $this->is_frozen,
            'is_manually_locked' => $this->is_manually_locked,
            'forecast_demand_qty' => (float) $this->forecast_demand_qty,
            'forecast_is_manual' => $this->forecast_is_manual,
            'firm_sales_order_qty' => (float) $this->firm_sales_order_qty,
            'consumed_forecast_qty' => (float) $this->consumed_forecast_qty,
            'net_demand_qty' => (float) $this->net_demand_qty,
            'suggested_mps_receipt_qty' => (float) $this->suggested_mps_receipt_qty,
            'confirmed_mps_receipt_qty' => $this->confirmed_mps_receipt_qty === null ? null : (float) $this->confirmed_mps_receipt_qty,
            'confirmed_is_manual' => $this->confirmed_is_manual,
            'projected_available_balance_pab' => (float) $this->projected_available_balance_pab,
            'available_to_promise_atp' => $this->available_to_promise_atp === null ? null : (float) $this->available_to_promise_atp,
            'override_reason' => $this->override_reason,
            'released_at' => $this->released_at?->toIso8601String(),
        ];
    }
}
