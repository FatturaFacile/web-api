<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Support\ContactLabel;

/**
 * @mixin BankGuaranteeSurety
 */
final class GuaranteeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'guarantee_number' => $this->guarantee_number,
            'guarantee_purpose' => $this->guarantee_purpose->value,
            'description' => $this->description,
            'issuer_bank_or_insurance_id' => $this->issuer_bank_or_insurance_id,
            'issuer_name' => ContactLabel::of($this->issuer),
            'beneficiary_partner_id' => $this->beneficiary_partner_id,
            'beneficiary_name' => ContactLabel::of($this->beneficiary),
            'credit_facility_line_id' => $this->credit_facility_line_id,
            'facility_code' => $this->facility?->code,
            'commission_expense_account_id' => $this->commission_expense_account_id,
            'currency' => $this->currency,
            'guaranteed_amount' => bcadd((string) $this->guaranteed_amount, '0', 2),
            'commission_rate_percent' => (string) $this->commission_rate_percent,
            'commission_billing_frequency' => $this->commission_billing_frequency->value,
            'minimum_commission_amount' => bcadd((string) $this->minimum_commission_amount, '0', 2),
            'issue_date' => $this->issue_date->toDateString(),
            'expiry_date' => $this->expiry_date->toDateString(),
            'project_completion_expected_date' => $this->project_completion_expected_date?->toDateString(),
            'auto_renewal_flag' => $this->auto_renewal_flag,
            'auto_renewal_notice_days' => $this->auto_renewal_notice_days,
            'renewal_notice_deadline' => $this->auto_renewal_flag && $this->auto_renewal_notice_days > 0
                ? $this->expiry_date->copy()->subDays($this->auto_renewal_notice_days)->toDateString()
                : null,
            'released_returned_at' => $this->released_returned_at?->toDateString(),
            'called_at' => $this->called_at?->toDateString(),
            'called_amount' => $this->called_amount === null ? null : bcadd((string) $this->called_amount, '0', 2),
            'status' => $this->status->value,
            'notes' => $this->notes,
        ];
    }
}
