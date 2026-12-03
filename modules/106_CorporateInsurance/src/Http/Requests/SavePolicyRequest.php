<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentBasis;
use Modules\CorporateInsurance\Domain\Enums\Jurisdiction;
use Modules\CorporateInsurance\Domain\Enums\PaymentFrequency;
use Modules\CorporateInsurance\Domain\Enums\PolicyCategory;
use Modules\CorporateInsurance\Domain\Enums\PolicyStatus;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * Create a corporate policy or change it: parties, term, financial and fiscal terms, cover terms and the year-end adjustment parameters.
 */
final class SavePolicyRequest extends FormRequest
{
    use InsuranceRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isCreate() ? 'required' : 'sometimes';

        return [
            'policy_number' => [$required, 'string', 'max:80', $this->uniqueInTenant('corporate_policies', 'policy_number', (string) $this->route('id'))],
            'category' => [$required, Rule::enum(PolicyCategory::class)],
            'status' => ['nullable', Rule::enum(PolicyStatus::class)],
            'insurer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'insurer_name' => [$required, 'string', 'max:160'],
            'broker_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'broker_name' => ['nullable', 'string', 'max:160'],
            'broker_email' => ['nullable', 'email', 'max:160'],
            'broker_phone' => ['nullable', 'string', 'max:40'],
            'effective_date' => [$required, 'date'],
            'expiration_date' => [$required, 'date', 'after:effective_date'],
            'tacit_renewal' => ['nullable', 'boolean'],
            'cancellation_notice_days' => ['nullable', 'integer', 'min:0', 'max:365'],
            'alert_thresholds' => ['nullable', 'array', 'max:6'],
            'alert_thresholds.*' => ['integer', 'min:1', 'max:365'],
            'provisional_premium' => [$required, 'numeric', 'min:0', 'max:100000000'],
            'payment_frequency' => ['nullable', Rule::enum(PaymentFrequency::class)],
            'currency' => [$required, 'string', Rule::in(['CHF', 'EUR'])],
            'fiscal_jurisdiction' => [$required, Rule::enum(Jurisdiction::class)],
            'tax_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'ceiling_amount' => ['nullable', 'numeric', 'min:0'],
            'sub_limits' => ['nullable', 'array', 'max:50'],
            'sub_limits.*.label' => ['required_with:sub_limits', 'string', 'max:160'],
            'sub_limits.*.amount' => ['required_with:sub_limits', 'numeric', 'min:0'],
            'deductible_fixed' => ['nullable', 'numeric', 'min:0'],
            'uncovered_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'uncovered_min' => ['nullable', 'numeric', 'min:0'],
            'uncovered_max' => ['nullable', 'numeric', 'min:0', Rule::when($this->filled('uncovered_min'), 'gte:uncovered_min')],
            'is_adjustable' => ['nullable', 'boolean'],
            'adjustment_basis' => ['nullable', 'required_if:is_adjustable,true', Rule::enum(AdjustmentBasis::class)],
            'adjustment_rate_per_mille' => ['nullable', 'required_if:is_adjustable,true', 'numeric', 'min:0', 'max:1000'],
            'adjustment_rate_overrides' => ['nullable', 'array', 'max:20'],
            'adjustment_rate_overrides.*' => ['numeric', 'min:0', 'max:1000'],
            'minimum_guaranteed_premium' => ['nullable', 'numeric', 'min:0'],
            'notes' => ['nullable', 'string', 'max:4000'],
        ];
    }
}
