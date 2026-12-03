<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DebtAndLeasing\Domain\Enums\CommissionBillingFrequency;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteePurpose;
use Modules\DebtAndLeasing\Http\Requests\Concerns\DebtRules;

/**
 * Create or change a bank guarantee.
 */
final class SaveGuaranteeRequest extends FormRequest
{
    use DebtRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->requiredWhenCreating();

        return [
            'issuer_bank_or_insurance_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'beneficiary_partner_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'credit_facility_line_id' => ['nullable', 'uuid', $this->inTenant('guarantee_facility_lines')],
            'commission_expense_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'guarantee_number' => [$required, 'string', 'max:80', Rule::unique('bank_guarantees_sureties', 'guarantee_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'guarantee_purpose' => [$required, Rule::enum(GuaranteePurpose::class)],
            'description' => ['nullable', 'string', 'max:255'],
            'currency' => [$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/'],
            'guaranteed_amount' => [$required, 'numeric', 'gt:0', 'max:999999999999'],
            'commission_rate_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'commission_billing_frequency' => ['nullable', Rule::enum(CommissionBillingFrequency::class)],
            'minimum_commission_amount' => ['nullable', 'numeric', 'min:0', 'max:999999999'],
            'issue_date' => [$required, 'date_format:Y-m-d'],
            'expiry_date' => [$required, 'date_format:Y-m-d', 'after:issue_date'],
            'project_completion_expected_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:issue_date'],
            'auto_renewal_flag' => ['nullable', 'boolean'],
            'auto_renewal_notice_days' => ['nullable', 'integer', 'min:0', 'max:365'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
