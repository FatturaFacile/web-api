<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * Post the pending months of the competence plans up to a date (monthly or year-end closing batch), for one policy or all of them.
 */
final class PostDeferralsRequest extends FormRequest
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
            'as_of' => ['nullable', 'date'],
            'policy_id' => ['nullable', 'uuid', $this->inTenant('corporate_policies')],
            'fiscal_year' => ['nullable', 'integer', 'min:2000', 'max:2100'],
        ];
    }
}
