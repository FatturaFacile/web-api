<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Models\SampleBag;

/**
 * @mixin SampleBag
 */
final class SampleBagResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'reference' => $this->reference,
            'agent_contact_id' => $this->agent_contact_id,
            'agent_name' => $this->agent_name,
            'campaign' => $this->campaign,
            'campaign_year' => $this->campaign_year,
            'status' => $this->status->value,
            'assigned_at' => $this->assigned_at?->toIso8601String(),
            'reconciled_at' => $this->reconciled_at?->toIso8601String(),
            'outlet_warehouse_id' => $this->outlet_warehouse_id,
            'missing_resolution' => $this->missing_resolution?->value,
            'invoice_id' => $this->invoice_id,
            'missing_amount' => $this->missing_amount,
            'commission_deduction' => $this->commission_deduction,
            'items_count' => $this->items_count ?? null,
            'open_items_count' => $this->open_items_count ?? null,
            'items' => $this->relationLoaded('items') ? SampleBagItemResource::collection($this->items) : [],
        ];
    }
}
