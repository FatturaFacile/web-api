<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Models\InternalTransfer;

/**
 * @mixin InternalTransfer
 */
final class TransferResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'from_center_id' => (string) $this->from_center_id,
            'from_center_code' => $this->fromCenter?->code,
            'from_center_name' => $this->fromCenter?->name,
            'to_center_id' => (string) $this->to_center_id,
            'to_center_code' => $this->toCenter?->code,
            'to_center_name' => $this->toCenter?->name,
            'transfer_date' => $this->transfer_date->toDateString(),
            'description' => $this->description,
            'quantity' => (string) $this->quantity,
            'unit_cost' => (string) $this->unit_cost,
            'pricing_rule' => $this->pricing_rule->value,
            'markup_pct' => (string) $this->markup_pct,
            'standard_cost_amount' => (string) $this->standard_cost_amount,
            'amount' => (string) $this->amount,
            'currency' => $this->currency,
            'reference' => $this->reference,
        ];
    }
}
