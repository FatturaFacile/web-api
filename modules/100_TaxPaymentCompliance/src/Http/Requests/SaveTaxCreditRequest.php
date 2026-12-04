<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/** Create or change a tax credit of the drawer. */
final class SaveTaxCreditRequest extends FormRequest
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
            'tax_code' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'max:12'],
            'credit_type' => [$this->isMethod('POST') ? 'required' : 'sometimes', Rule::in(['vat_annual', 'vat_quarterly', 'income_advance', 'research_development', 'tax_bonus', 'other'])],
            'credit_year' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'integer', 'between:2000,2100'],
            'description' => ['nullable', 'string', 'max:160'],
            'original_amount' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'numeric', 'gt:0', 'max:999999999999.99'],
            'available_from' => ['nullable', 'date'],
            'expires_on' => ['nullable', 'date', 'after_or_equal:available_from'],
        ];
    }
}
