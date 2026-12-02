<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\RavvedimentoOperosoCalculation;

/**
 * @mixin RavvedimentoOperosoCalculation
 */
final class RavvedimentoCalculationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'f24_id' => $this->f24_id,
            'original_tax_code' => $this->original_tax_code,
            'original_tax_amount' => $this->original_tax_amount,
            'original_due_date' => $this->original_due_date?->toDateString(),
            'planned_late_payment_date' => $this->planned_late_payment_date?->toDateString(),
            'delay_days_count' => $this->delay_days_count,
            'regime' => $this->regime,
            'ravvedimento_tier' => $this->ravvedimento_tier,
            'tier_rule_code' => $this->tier_rule_code,
            'reduced_penalty_percentage' => $this->reduced_penalty_percentage,
            'calculated_penalty_amount' => $this->calculated_penalty_amount,
            'penalty_tax_code' => $this->penalty_tax_code,
            'interest_breakdown_by_year' => $this->interest_breakdown_by_year,
            'calculated_interest_amount' => $this->calculated_interest_amount,
            'interest_tax_code' => $this->interest_tax_code,
            'interest_added_to_tax' => $this->interest_added_to_tax,
        ];
    }
}
