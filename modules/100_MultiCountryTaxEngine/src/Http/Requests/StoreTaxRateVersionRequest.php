<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class StoreTaxRateVersionRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            'jurisdiction_id' => ['required', 'uuid', 'exists:tax_jurisdictions,id'],
            'rate_type' => ['required', 'string', 'max:30'],
            'rate_percentage' => ['required', 'numeric', 'min:0', 'max:100'],
            'uncl5305_category_code' => ['required', 'string', 'in:S,Z,E,AE,K,G,O'],
            'natura_iva_code' => ['nullable', 'string', 'max:10'],
            'vatex_code' => ['nullable', 'string', 'max:30'],
            'valid_from' => ['required', 'date'],
            'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'],
            'description_key' => ['required', 'string', 'max:150'],
            'legal_reference' => ['nullable', 'string', 'max:255'],
        ];
    }
}
