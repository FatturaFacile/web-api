<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ElectronicsRepair\Models\DealerAccount;

/**
 * A B2B partner shop.
 *
 * @mixin DealerAccount
 */
final class DealerResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contact_id' => $this->contact_id,
            'name' => $this->name,
            'vat_number' => $this->vat_number,
            'email' => $this->email,
            'phone' => $this->phone,
            'price_tier' => $this->price_tier->value,
            'discount_percent' => $this->discount_percent,
            'currency' => $this->currency,
            'is_active' => $this->is_active,
            'notes' => $this->notes,
            'orders_count' => $this->whenCounted('orders'),
        ];
    }
}
