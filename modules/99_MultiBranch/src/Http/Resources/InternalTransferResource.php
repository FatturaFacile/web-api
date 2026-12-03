<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\MultiBranch\Models\Art36InternalTransfer;

/**
 * @mixin Art36InternalTransfer
 */
final class InternalTransferResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'document_number' => $this->document_number,
            'document_type_code' => 'TD27',
            'transfer_date' => $this->transfer_date->format('Y-m-d'),
            'from_activity_id' => $this->from_activity_id,
            'from_activity_code' => $this->relationLoaded('fromActivity') ? $this->fromActivity?->activity_code : null,
            'to_activity_id' => $this->to_activity_id,
            'to_activity_code' => $this->relationLoaded('toActivity') ? $this->toActivity?->activity_code : null,
            'branch_id' => $this->branch_id,
            'description' => $this->description,
            'taxable_amount' => $this->taxable_amount,
            'vat_rate' => $this->vat_rate,
            'vat_amount' => $this->vat_amount,
            'deduction_percentage' => $this->deduction_percentage,
            'deductible_vat' => $this->deductible_vat,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
