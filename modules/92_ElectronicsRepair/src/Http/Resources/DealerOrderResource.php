<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\DealerOrder;

/**
 * A board repair job of a partner shop.
 *
 * @mixin DealerOrder
 */
final class DealerOrderResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dealer_account_id' => $this->dealer_account_id,
            'ticket_id' => $this->ticket_id,
            'order_number' => $this->order_number,
            'service_type' => $this->service_type->value,
            'device_label' => $this->device_label,
            'serial_or_imei' => $this->serial_or_imei,
            'fault_description' => $this->fault_description,
            'list_price' => $this->list_price,
            'price' => $this->price,
            'currency' => $this->currency,
            'status' => $this->status->value,
            'billing_month' => $this->billing_month,
            'billed_at' => $this->billed_at?->toIso8601String(),
            'dealer_name' => $this->whenLoaded('dealer', fn () => $this->dealer?->name),
        ];
    }
}
