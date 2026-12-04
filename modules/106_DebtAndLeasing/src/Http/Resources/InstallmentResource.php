<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;

/**
 * @mixin AmortizationInstallment
 */
final class InstallmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'owner_type' => $this->owner_type->value,
            'owner_id' => $this->owner_id,
            'installment_number' => $this->installment_number,
            'due_date' => $this->due_date->toDateString(),
            'period_start_date' => $this->period_start_date->toDateString(),
            'period_end_date' => $this->period_end_date->toDateString(),
            'day_count_days' => $this->day_count_days,
            'applied_annual_rate_percent' => (string) $this->applied_annual_rate_percent,
            'opening_principal' => bcadd((string) $this->opening_principal, '0', 2),
            'principal_share' => bcadd((string) $this->principal_share, '0', 2),
            'interest_share' => bcadd((string) $this->interest_share, '0', 2),
            'ancillary_fees' => bcadd((string) $this->ancillary_fees, '0', 2),
            'total_installment_amount' => bcadd((string) $this->total_installment_amount, '0', 2),
            'closing_principal' => bcadd((string) $this->closing_principal, '0', 2),
            'indirect_amortization_contribution' => bcadd((string) $this->indirect_amortization_contribution, '0', 2),
            'maxicanone_deferral_quota' => bcadd((string) $this->maxicanone_deferral_quota, '0', 2),
            'is_recalculated' => $this->is_recalculated,
            'payment_status' => $this->payment_status->value,
            'journal_entry_id' => $this->journal_entry_id,
            'posted_at' => $this->posted_at?->toIso8601String(),
            'paid_at' => $this->paid_at?->toDateString(),
            'cashflow_synced_at' => $this->cashflow_synced_at?->toIso8601String(),
        ];
    }
}
