<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class UpdateFiscalRuleRequest extends FormRequest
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
            'value_decimal' => ['sometimes', 'nullable', 'numeric', 'between:-9999999999,9999999999'],
            'value' => ['sometimes', 'nullable', 'array'],
            'valid_from' => ['sometimes', 'date_format:Y-m-d'],
            'valid_to' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'],
            'is_active' => ['sometimes', 'boolean'],
            'legal_reference' => ['sometimes', 'nullable', 'string', 'max:190'],
            'notes' => ['sometimes', 'nullable', 'string', 'max:255'],
        ];
    }
}
