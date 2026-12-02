<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;
use Modules\DebtAndLeasing\Domain\Enums\LeasingAccountingMethod;
use Modules\DebtAndLeasing\Http\Requests\Concerns\DebtRules;

/**
 * Create or change a lease contract.
 */
final class SaveLeasingRequest extends FormRequest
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
            'lessor_company_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'linked_asset_id' => ['nullable', 'uuid', $this->inTenant('eam_fixed_assets')],
            'lease_liability_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'interest_expense_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'lease_cost_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'prepaid_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'asset_acquisition_account_id' => ['nullable', 'uuid', $this->inTenant('chart_of_accounts')],
            'payment_bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'contract_number' => [$required, 'string', 'max:80', Rule::unique('leasing_contracts', 'contract_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'description' => ['nullable', 'string', 'max:255'],
            'currency' => [$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/'],
            'asset_value' => [$required, 'numeric', 'gt:0', 'max:999999999999'],
            'initial_down_payment_maxicanone' => ['nullable', 'numeric', 'min:0', 'lt:asset_value'],
            'monthly_installments_count' => [$required, 'integer', 'min:1', 'max:600'],
            'periodic_installment_amount' => [$required, 'numeric', 'gt:0', 'max:999999999999'],
            'final_redemption_buyout_amount' => ['nullable', 'numeric', 'min:0', 'max:999999999999'],
            'installment_frequency' => ['nullable', Rule::enum(InstallmentFrequency::class)],
            'start_date' => [$required, 'date_format:Y-m-d'],
            'useful_life_months' => ['nullable', 'integer', 'min:1', 'max:600'],
            'accounting_method' => [$required, Rule::enum(LeasingAccountingMethod::class)],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
