<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SoftwareMspOperations\Domain\Enums\MultiplierMode;
use Modules\SoftwareMspOperations\Domain\Enums\RolloverPolicy;
use Modules\SoftwareMspOperations\Http\Requests\Concerns\MspRules;

/**
 * Create or change a prepaid-hours (Monte Ore) contract.
 */
final class SaveContractRequest extends FormRequest
{
    use MspRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->required();

        return [
            'customer_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'name' => [$required, 'string', 'max:200'],
            'contract_number' => ['nullable', 'string', 'max:40', Rule::unique('msp_contracts', 'contract_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'starts_on' => [$required, 'date'],
            'ends_on' => ['nullable', 'date', 'after_or_equal:starts_on'],
            'purchased_hours' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'numeric', 'min:0', 'max:100000'],
            'min_hours_threshold' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'increment_minutes' => ['nullable', 'integer', 'min:1', 'max:240'],
            'grace_minutes' => ['nullable', 'integer', 'min:0', 'max:120'],
            'multiplier_mode' => ['nullable', Rule::enum(MultiplierMode::class)],
            'band_multipliers' => ['nullable', 'array'],
            'band_multipliers.*' => ['numeric', 'min:0', 'max:10'],
            'priority_multipliers' => ['nullable', 'array'],
            'priority_multipliers.*' => ['numeric', 'min:0', 'max:10'],
            'business_hours' => ['nullable', 'array'],
            'business_hours.days' => ['required_with:business_hours', 'array', 'min:1'],
            'business_hours.days.*' => ['integer', 'between:1,7'],
            'business_hours.start' => ['required_with:business_hours', 'date_format:H:i'],
            'business_hours.end' => ['required_with:business_hours', 'date_format:H:i', 'after:business_hours.start'],
            'timezone' => ['nullable', 'timezone:all'],
            'holiday_country' => ['nullable', 'string', 'size:2', Rule::in(['IT', 'CH'])],
            'holiday_region' => ['nullable', 'string', 'max:8'],
            'sla_policy_matrix_id' => ['nullable', 'uuid', $this->inTenant('sla_policy_matrices')],
            'rollover_policy' => ['nullable', Rule::enum(RolloverPolicy::class)],
            'rollover_cap_hours' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'auto_renewal_proposal' => ['nullable', 'boolean'],
            'renewal_pack_hours' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'renewal_hourly_rate' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'renewal_tax_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'monthly_fee' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'hourly_rate' => ['nullable', 'numeric', 'min:0', 'max:100000'],
            'currency' => ['nullable', 'string', Rule::in(['EUR', 'CHF'])],
            'service_contract_id' => ['nullable', 'uuid', $this->inTenant('esm_service_contracts')],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
