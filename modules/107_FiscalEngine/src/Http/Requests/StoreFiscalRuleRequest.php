<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FiscalEngine\Models\FiscalRule;

final class StoreFiscalRuleRequest extends FormRequest
{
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
            'country' => ['required', 'string', 'size:2', 'alpha'],
            'rule_type' => ['required', Rule::in(FiscalRule::Types)],
            'code' => ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-]+$/'],
            'value_decimal' => ['required_without:value', 'nullable', 'numeric', 'between:-9999999999,9999999999'],
            'value' => ['required_without:value_decimal', 'nullable', 'array'],
            'valid_from' => ['required', 'date_format:Y-m-d'],
            'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'],
            'is_active' => ['sometimes', 'boolean'],
            'legal_reference' => ['nullable', 'string', 'max:190'],
            'notes' => ['nullable', 'string', 'max:255'],
        ];
    }
}
