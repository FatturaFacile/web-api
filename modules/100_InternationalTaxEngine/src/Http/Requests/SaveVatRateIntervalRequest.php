<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\InternationalTaxEngine\Application\Services\TaxEngineDictionary;

/**
 * A new or changed validity interval of the rate of a VAT code.
 */
final class SaveVatRateIntervalRequest extends FormRequest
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
            'valid_from_date' => ['required', 'date_format:Y-m-d'],
            'valid_to_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from_date'],
            'percentage_rate' => ['required', 'numeric', 'min:0', 'max:100'],
            'estv_form_code_ch' => ['nullable', 'string', Rule::in(TaxEngineDictionary::ESTV_CODES)],
            'sdi_natura_code_it' => ['nullable', 'string', Rule::in(TaxEngineDictionary::NATURA_CODES)],
            'close_previous' => ['nullable', 'boolean'],
        ];
    }
}
