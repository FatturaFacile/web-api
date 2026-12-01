<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A tax credit available for compensation in the F24 (one row per tributo code and reference year).
 */
final class F24TaxCreditRequest extends FormRequest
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
            'tax_code' => ['required', 'string', 'max:12'],
            'reference_year' => ['required', 'string', 'regex:/^(19|20)\d{2}$/'],
            'available_amount' => ['required', 'numeric', 'min:0'],
            'origin' => ['nullable', 'string', 'max:120'],
        ];
    }
}
