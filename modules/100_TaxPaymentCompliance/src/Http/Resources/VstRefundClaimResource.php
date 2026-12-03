<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\VstRefundClaim;

/**
 * @mixin VstRefundClaim
 */
final class VstRefundClaimResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $days = (int) CarbonImmutable::today()->diffInDays($this->claim_deadline->startOfDay(), false);

        return [
            'id' => $this->id,
            'declaration_id' => $this->declaration_id,
            'claimant_name' => $this->claimant_name,
            'claim_year' => $this->claim_year,
            'due_date' => $this->due_date->toDateString(),
            'gross_income' => $this->gross_income,
            'rate_percent' => $this->rate_percent,
            'withheld_amount' => $this->withheld_amount,
            'refund_amount' => $this->refund_amount,
            'claim_deadline' => $this->claim_deadline->toDateString(),
            'days_remaining' => $this->isOpen() ? $days : null,
            'expired' => $this->status === VstRefundClaim::Draft && $days < 0,
            'status' => $this->status,
            'filed_at' => $this->filed_at?->toIso8601String(),
            'refunded_on' => $this->refunded_on?->toDateString(),
            'refunded_amount' => $this->refunded_amount,
            'form_data' => $this->form_data,
            'notes' => $this->notes,
        ];
    }
}
