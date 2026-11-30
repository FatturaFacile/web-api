<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PrivateSecurityVigilance\Http\Requests\Concerns\PrivateSecurityRules;

/**
 * Billing period of the vigilance contracts (preview and generation).
 */
final class BillingPeriodRequest extends FormRequest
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
            'year' => ['required', 'integer', 'between:2000,2100'],
            'month' => ['required', 'integer', 'between:1,12'],
            'customer_id' => ['nullable', 'uuid', $this->contactInTenant()],
            'contract_id' => ['nullable', 'uuid', $this->inTenant('psv_vigilance_contracts')],
        ];
    }
}
