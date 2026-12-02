<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CorporateInsurance\Models\PremiumAdjustment;

/**
 * @mixin PremiumAdjustment
 */
final class PremiumAdjustmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'policy_id' => $this->policy_id,
            'fiscal_year' => (int) $this->fiscal_year,
            'status' => $this->status->value,
            'extracted_data' => $this->extracted_data,
            'manual_overrides' => $this->manual_overrides ?? [],
            'override_notes' => $this->override_notes,
            'components' => $this->components ?? [],
            'declared_base' => (float) $this->declared_base,
            'computed_premium' => (float) $this->computed_premium,
            'minimum_applied' => (bool) $this->minimum_applied,
            'final_premium' => (float) $this->final_premium,
            'provisional_premium_paid' => (float) $this->provisional_premium_paid,
            'adjustment_delta' => (float) $this->adjustment_delta,
            'tax_rate' => (float) $this->tax_rate,
            'tax_amount' => (float) $this->tax_amount,
            'gross_delta' => (float) $this->gross_delta,
            'direction' => $this->direction,
            'currency' => $this->currency,
            'extracted_at' => $this->extracted_at?->toIso8601String(),
            'certified_at' => $this->certified_at?->toIso8601String(),
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'settled_at' => $this->settled_at?->toIso8601String(),
            'settlement_reference' => $this->settlement_reference,
            'accrual_journal_entry_id' => $this->accrual_journal_entry_id,
            'accrual_posting_date' => $this->accrual_posting_date?->toDateString(),
            'accrual_posted_at' => $this->accrual_posted_at?->toIso8601String(),
            'policy' => $this->whenLoaded('policy', fn (): array => [
                'id' => (string) $this->policy->id,
                'policy_number' => $this->policy->policy_number,
                'insurer_name' => $this->policy->insurer_name,
                'category' => $this->policy->category->value,
                'fiscal_jurisdiction' => $this->policy->fiscal_jurisdiction->value,
                'adjustment_basis' => $this->policy->adjustment_basis?->value,
            ]),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
