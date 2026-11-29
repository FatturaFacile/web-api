<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EyewearManufacturing\Application\Services\ContactLabel;
use Modules\EyewearManufacturing\Models\TradeOrder;

/**
 * @mixin TradeOrder
 */
final class TradeOrderResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'reference' => $this->reference,
            'customer_contact_id' => $this->customer_contact_id,
            'customer_name' => $this->relationLoaded('customer') ? ContactLabel::of($this->customer) : null,
            'campaign' => $this->campaign,
            'status' => $this->status->value,
            'total_quantity' => $this->total_quantity,
            'total_amount' => $this->total_amount,
            'pop_assignments' => $this->pop_assignments ?? [],
            'lines_count' => $this->lines_count ?? null,
            'lines' => $this->relationLoaded('lines') ? TradeOrderLineResource::collection($this->lines) : [],
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
