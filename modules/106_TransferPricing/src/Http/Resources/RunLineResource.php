<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Models\AllocationRunLine;

/**
 * @mixin AllocationRunLine
 */
final class RunLineResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->getKey(),
            'agreement_id' => (string) $this->agreement_id,
            'recipient_tenant_id' => (string) $this->recipient_tenant_id,
            'cost_classification' => $this->cost_classification->value,
            'original_classification' => $this->original_classification?->value,
            'override_note' => $this->override_note,
            'raw_amount' => (string) $this->raw_amount,
            'driver_share_pct' => (string) $this->driver_share_pct,
            'allocated_base_amount' => (string) $this->allocated_base_amount,
            'markup_pct' => (string) $this->markup_pct,
            'markup_amount' => (string) $this->markup_amount,
            'total_line_amount' => (string) $this->total_line_amount,
            'source_reference_type' => $this->source_reference_type,
            'source_reference_id' => $this->source_reference_id,
            'source_description' => $this->source_description,
            'account_code' => $this->account_code,
            'cost_center_id' => $this->cost_center_id,
            'posting_date' => $this->posting_date?->toDateString(),
            'benefit_test_evidence' => $this->benefit_test_evidence,
        ];
    }
}
