<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * One-click extraction of the certified data of a fiscal year for a policy (step 2 of the adjustment wizard), with the overrides typed so far.
 */
final class ExtractCertifiedDataRequest extends FormRequest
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
            'policy_id' => ['required', 'uuid', $this->inTenant('corporate_policies')],
            'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'manual_overrides' => ['nullable', 'array', 'max:20'],
            'manual_overrides.*' => ['nullable', 'numeric', 'min:0'],
            'provisional_premium_paid' => ['nullable', 'numeric', 'min:0'],
        ];
    }
}
