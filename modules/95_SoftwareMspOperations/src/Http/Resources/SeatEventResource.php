<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SoftwareMspOperations\Application\Support\ContactName;
use Modules\SoftwareMspOperations\Models\SubscriptionSeatEvent;

/**
 * A seat / GB change of a cloud subscription with its pro-rata.
 *
 * @mixin SubscriptionSeatEvent
 */
final class SeatEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'cloud_subscription_id' => $this->cloud_subscription_id,
            'event_type' => $this->event_type->value,
            'status' => $this->status->value,
            'source' => $this->source,
            'delta_quantity' => (float) $this->getRawOriginal('delta_quantity'),
            'quantity_before' => (float) $this->getRawOriginal('quantity_before'),
            'quantity_after' => (float) $this->getRawOriginal('quantity_after'),
            'effective_date' => $this->effective_date->toDateString(),
            'unit_price' => (float) $this->getRawOriginal('unit_price'),
            'period_start' => $this->period_start?->toDateString(),
            'period_end' => $this->period_end?->toDateString(),
            'period_days' => $this->period_days,
            'active_days' => $this->active_days,
            'prorata_ratio' => (float) $this->getRawOriginal('prorata_ratio'),
            'prorata_amount' => (float) $this->getRawOriginal('prorata_amount'),
            'reason' => $this->reason,
            'decided_at' => $this->decided_at?->toIso8601String(),
            'product_name' => $this->subscription?->product_name,
            'customer_name' => ContactName::of($this->subscription?->customer),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
