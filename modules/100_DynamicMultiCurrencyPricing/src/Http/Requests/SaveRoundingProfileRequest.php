<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DynamicMultiCurrencyPricing\Http\Requests\Concerns\FxPricingRules;

/**
 * Create or replace a rounding profile of the company.
 */
final class SaveRoundingProfileRequest extends FormRequest
{
    use FxPricingRules;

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
            'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('rounding_profiles', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($this->route('id'))],
            'name' => ['required', 'string', 'max:160'],
            'currency_code' => ['required', 'string', Rule::in([...$this->currencies(), '*'])],
            'is_default' => ['nullable', 'boolean'],
            'is_active' => ['nullable', 'boolean'],
        ] + $this->roundingDefinitionRules();
    }
}
