<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BillsPortfolio\Models\EffectAllocation;

/**
 * @mixin EffectAllocation
 */
final class AllocationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'kind' => $this->kind,
            'invoice_installment_id' => $this->invoice_installment_id,
            'invoice_id' => $this->invoice_id,
            'ap_open_item_id' => $this->ap_open_item_id,
            'amount' => (string) $this->amount,
            'covered' => $this->reversed_at === null,
            'reversed_at' => $this->reversed_at?->toIso8601String(),
        ];
    }
}
