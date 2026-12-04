<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Support\ContactLabel;

/**
 * @mixin FinancialLoanOrMortgage
 */
final class LoanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'description' => $this->description,
            'contract_number' => $this->contract_number,
            'bank_partner_id' => $this->bank_partner_id,
            'bank_name' => ContactLabel::of($this->bank),
            'ledger_account_id' => $this->ledger_account_id,
            'interest_expense_account_id' => $this->interest_expense_account_id,
            'fees_expense_account_id' => $this->fees_expense_account_id,
            'payment_bank_account_id' => $this->payment_bank_account_id,
            'jurisdiction' => $this->jurisdiction->value,
            'loan_type' => $this->loan_type->value,
            'mortgage_rank' => $this->mortgage_rank->value,
            'currency' => $this->currency,
            'principal_amount' => bcadd((string) $this->principal_amount, '0', 2),
            'residual_principal' => bcadd((string) $this->residual_principal, '0', 2),
            'disbursement_date' => $this->disbursement_date->toDateString(),
            'first_installment_date' => $this->first_installment_date->toDateString(),
            'maturity_date' => $this->maturity_date->toDateString(),
            'duration_months' => $this->duration_months,
            'installment_frequency' => $this->installment_frequency->value,
            'interest_type' => $this->interest_type->value,
            'base_rate_percent' => (string) $this->base_rate_percent,
            'spread_bps' => (string) $this->spread_bps,
            'floor_rate_percent' => $this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent,
            'cap_rate_percent' => $this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent,
            'saron_lookback_days' => $this->saron_lookback_days,
            'saron_observation_shift' => $this->saron_observation_shift,
            'amortization_method' => $this->amortization_method->value,
            'amortization_mode' => $this->amortization_mode->value,
            'amortizing_amount' => $this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2),
            'amortization_months' => $this->amortization_months,
            'borrower_retirement_date' => $this->borrower_retirement_date?->toDateString(),
            'day_count_convention' => $this->day_count_convention->value,
            'ancillary_fees_per_installment' => bcadd((string) $this->ancillary_fees_per_installment, '0', 2),
            'upfront_costs' => bcadd((string) $this->upfront_costs, '0', 2),
            'early_settlement_penalty_percent' => (string) $this->early_settlement_penalty_percent,
            'taeg_isc_percent' => $this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent,
            'tegm_usury_threshold_percent' => $this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent,
            'usury_exceeded' => $this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null
                && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0,
            'status' => $this->status->value,
            'renegotiated_from_id' => $this->renegotiated_from_id,
            'settled_at' => $this->settled_at?->toDateString(),
            'schedule_generated_at' => $this->schedule_generated_at?->toIso8601String(),
            'notes' => $this->notes,
        ];
    }
}
