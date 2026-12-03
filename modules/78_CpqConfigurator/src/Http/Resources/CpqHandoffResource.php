<?php

declare(strict_types=1);

namespace Modules\CpqConfigurator\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CpqConfigurator\Models\CpqProductionHandoff;
use Modules\Manufacturing\Models\MfgProductionOrder;

/**
 * A production order planned from a configured instance.
 *
 * @mixin CpqProductionHandoff
 */
final class CpqHandoffResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $order = MfgProductionOrder::query()->find($this->production_order_id);

        return [
            'id' => $this->id,
            'instance_id' => $this->instance_id,
            'production_order_id' => $this->production_order_id,
            'order_number' => $order?->order_number,
            'order_status' => $order?->status,
            'sales_order_id' => $this->sales_order_id,
            'quote_id' => $this->quote_id,
            'quantity' => $this->quantity,
            'planned_start_date' => $this->planned_start_date?->toDateString(),
            'planned_end_date' => $this->planned_end_date?->toDateString(),
            'notes' => $this->notes,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
