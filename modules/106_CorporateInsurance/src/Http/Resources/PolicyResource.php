<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CorporateInsurance\Application\Services\PolicyService;
use Modules\CorporateInsurance\Models\CorporatePolicy;

/**
 * @mixin CorporatePolicy
 */
final class PolicyResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'policy_number' => $this->policy_number,
            'internal_protocol' => $this->internal_protocol,
            'category' => $this->category->value,
            'status' => $this->status->value,
            'insurer_id' => $this->insurer_id,
            'insurer_name' => $this->insurer_name,
            'broker_id' => $this->broker_id,
            'broker_name' => $this->broker_name,
            'broker_email' => $this->broker_email,
            'broker_phone' => $this->broker_phone,
            'effective_date' => $this->effective_date->toDateString(),
            'expiration_date' => $this->expiration_date->toDateString(),
            'tacit_renewal' => (bool) $this->tacit_renewal,
            'cancellation_notice_days' => (int) $this->cancellation_notice_days,
            'alert_thresholds' => $this->alert_thresholds ?? (array) config('corporate_insurance.alert_thresholds'),
            'renewal' => app(PolicyService::class)->evaluate($this->resource),
            'provisional_premium' => (float) $this->provisional_premium,
            'payment_frequency' => $this->payment_frequency->value,
            'currency' => $this->currency,
            'fiscal_jurisdiction' => $this->fiscal_jurisdiction->value,
            'tax_kind' => config('corporate_insurance.tax_kind.'.$this->fiscal_jurisdiction->value),
            'tax_rate' => (float) $this->tax_rate,
            'tax_amount' => (float) $this->tax_amount,
            'gross_premium' => (float) $this->gross_premium,
            'vat_exemption_code' => $this->vat_exemption_code,
            'ceiling_amount' => $this->ceiling_amount === null ? null : (float) $this->ceiling_amount,
            'sub_limits' => $this->sub_limits ?? [],
            'deductible_fixed' => (float) $this->deductible_fixed,
            'uncovered_percentage' => (float) $this->uncovered_percentage,
            'uncovered_min' => (float) $this->uncovered_min,
            'uncovered_max' => $this->uncovered_max === null ? null : (float) $this->uncovered_max,
            'is_adjustable' => (bool) $this->is_adjustable,
            'adjustment_basis' => $this->adjustment_basis?->value,
            'adjustment_rate_per_mille' => $this->adjustment_rate_per_mille === null ? null : (float) $this->adjustment_rate_per_mille,
            'adjustment_rate_overrides' => $this->adjustment_rate_overrides ?? [],
            'minimum_guaranteed_premium' => $this->minimum_guaranteed_premium === null ? null : (float) $this->minimum_guaranteed_premium,
            'inception_journal_entry_id' => $this->inception_journal_entry_id,
            'notes' => $this->notes,
            'assets_count' => $this->whenCounted('assets'),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
