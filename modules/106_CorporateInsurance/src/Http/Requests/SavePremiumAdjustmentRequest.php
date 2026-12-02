<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * Create the draft of a year-end premium adjustment (the server extracts the certified data itself) or change its overrides and notes.
 */
final class SavePremiumAdjustmentRequest extends FormRequest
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
        return [
            'policy_id' => [$this->isCreate() ? 'required' : 'prohibited', 'uuid', $this->inTenant('corporate_policies')],
            'fiscal_year' => [$this->isCreate() ? 'required' : 'prohibited', 'integer', 'min:2000', 'max:2100'],
            'manual_overrides' => ['nullable', 'array', 'max:20'],
            'manual_overrides.*' => ['nullable', 'numeric', 'min:0'],
            'override_notes' => ['nullable', 'string', 'max:2000'],
            'provisional_premium_paid' => ['nullable', 'numeric', 'min:0'],
            're_extract' => ['nullable', 'boolean'],
        ];
    }
}
