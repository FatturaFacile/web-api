<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiscalRetail\Models\RetailGiftCard;

/**
 * A gift card, voucher or store credit with its balance.
 *
 * @mixin RetailGiftCard
 */
final class RetailGiftCardResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'type' => $this->type,
            'initial_amount' => $this->initial_amount,
            'balance' => $this->balance,
            'currency' => $this->currency,
            'status' => $this->status,
            'contact_id' => $this->contact_id,
            'expires_at' => $this->expires_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
