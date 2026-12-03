<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DebtAndLeasing\Http\Requests\Concerns\DebtRules;

/**
 * Create or change a guarantee facility (castelletto fideiussorio).
 */
final class SaveFacilityRequest extends FormRequest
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
            'issuer_bank_id' => [$required, 'uuid', $this->inTenant('contacts')],
            'code' => [$required, 'string', 'max:40', Rule::unique('guarantee_facility_lines', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'description' => ['nullable', 'string', 'max:255'],
            'currency' => [$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/'],
            'ceiling_amount' => [$required, 'numeric', 'gt:0', 'max:999999999999'],
            'valid_from' => ['nullable', 'date_format:Y-m-d'],
            'valid_until' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
