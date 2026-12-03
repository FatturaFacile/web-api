<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PrivateSecurityVigilance\Domain\Enums\BillingCycle;
use Modules\PrivateSecurityVigilance\Domain\Enums\ContractStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceCategory;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Create or change a vigilance contract.
 */
final class SaveContractRequest extends FormRequest
{
    use PrivateSecurityRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'contract_code' => [$this->requiredOnCreate(), 'string', 'max:40', $this->uniqueInTenant('psv_vigilance_contracts', 'contract_code')],
            'customer_id' => [$this->requiredOnCreate(), 'uuid', $this->contactInTenant()],
            'site_id' => ['nullable', 'uuid', $this->inTenant('psv_sites')],
            'service_category' => [$this->requiredOnCreate(), Rule::enum(ServiceCategory::class)],
            'start_date' => [$this->requiredOnCreate(), 'date'],
            'end_date' => ['nullable', 'date', 'after_or_equal:start_date'],
            'billing_cycle' => ['sometimes', Rule::enum(BillingCycle::class)],
            'recurring_fee_amount' => ['sometimes', 'numeric', 'min:0', 'max:99999999'],
            'currency' => ['sometimes', 'in:EUR,CHF'],
            'vat_rate' => ['sometimes', 'numeric', 'between:0,100'],
            'included_free_callouts_per_period' => ['sometimes', 'integer', 'between:0,1000'],
            'extra_callout_unit_price' => ['sometimes', 'numeric', 'min:0', 'max:99999999'],
            'false_alarm_surcharge_amount' => ['sometimes', 'numeric', 'min:0', 'max:99999999'],
            'sla_target_minutes' => ['sometimes', 'integer', 'between:1,1440'],
            'status' => ['sometimes', Rule::enum(ContractStatus::class)],
        ];
    }
}
