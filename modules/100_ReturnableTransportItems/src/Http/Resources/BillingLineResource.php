<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBillingLine;

/**
 * @mixin RtiDemurrageBillingLine
 */
final class BillingLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'billing_id' => $this->billing_id,
            'movement_id' => $this->movement_id,
            'allocation_id' => $this->allocation_id,
            'rti_serialized_unit_id' => $this->rti_serialized_unit_id,
            'rti_container_type_id' => $this->rti_container_type_id,
            'description' => $this->description,
            'days_held' => $this->days_held,
            'free_days_deducted' => $this->free_days_deducted,
            'billable_days' => $this->billable_days,
            'daily_rate' => $this->daily_rate,
            'quantity' => $this->quantity,
            'line_total' => $this->line_total,
        ];
    }
}
