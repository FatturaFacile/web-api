<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CorporateInsurance\Models\ClaimCost;

/**
 * @mixin ClaimCost
 */
final class ClaimCostResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'claim_id' => $this->claim_id,
            'cost_type' => $this->cost_type->value,
            'description' => $this->description,
            'cost_date' => $this->cost_date->toDateString(),
            'amount' => (float) $this->amount,
            'supplier_id' => $this->supplier_id,
            'cost_center_id' => $this->cost_center_id,
            'document_reference' => $this->document_reference,
            'journal_entry_id' => $this->journal_entry_id,
        ];
    }
}
