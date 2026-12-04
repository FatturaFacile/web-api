<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalRetail\Models\RetailStockReservation;

/**
 * Stock held for a channel.
 *
 * @mixin RetailStockReservation
 */
final class RetailStockReservationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'product_id' => $this->product_id,
            'warehouse_id' => $this->warehouse_id,
            'channel' => $this->channel,
            'quantity' => $this->quantity,
            'status' => $this->status,
            'reference' => $this->reference,
            'expires_at' => $this->expires_at?->toIso8601String(),
        ];
    }
}
