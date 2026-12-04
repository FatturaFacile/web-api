<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;
use Modules\DebtAndLeasing\Support\ContactLabel;

/**
 * @mixin LeasingContractSchedule
 */
final class LeasingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_number' => $this->contract_number,
            'description' => $this->description,
            'lessor_company_id' => $this->lessor_company_id,
            'lessor_name' => ContactLabel::of($this->lessor),
            'linked_asset_id' => $this->linked_asset_id,
            'lease_liability_account_id' => $this->lease_liability_account_id,
            'interest_expense_account_id' => $this->interest_expense_account_id,
            'lease_cost_account_id' => $this->lease_cost_account_id,
            'prepaid_account_id' => $this->prepaid_account_id,
            'asset_acquisition_account_id' => $this->asset_acquisition_account_id,
            'payment_bank_account_id' => $this->payment_bank_account_id,
            'currency' => $this->currency,
            'asset_value' => bcadd((string) $this->asset_value, '0', 2),
            'initial_down_payment_maxicanone' => bcadd((string) $this->initial_down_payment_maxicanone, '0', 2),
            'monthly_installments_count' => $this->monthly_installments_count,
            'periodic_installment_amount' => bcadd((string) $this->periodic_installment_amount, '0', 2),
            'final_redemption_buyout_amount' => bcadd((string) $this->final_redemption_buyout_amount, '0', 2),
            'installment_frequency' => $this->installment_frequency->value,
            'implicit_interest_rate_tir' => $this->implicit_interest_rate_tir === null ? null : (string) $this->implicit_interest_rate_tir,
            'start_date' => $this->start_date->toDateString(),
            'end_date' => $this->end_date->toDateString(),
            'total_contract_days' => $this->total_contract_days,
            'useful_life_months' => $this->useful_life_months,
            'accounting_method' => $this->accounting_method->value,
            'status' => $this->status->value,
            'schedule_generated_at' => $this->schedule_generated_at?->toIso8601String(),
            'notes' => $this->notes,
        ];
    }
}
