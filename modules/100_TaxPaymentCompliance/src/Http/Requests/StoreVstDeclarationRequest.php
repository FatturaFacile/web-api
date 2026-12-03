<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TaxPaymentCompliance\Models\VstDeclaration;

/**
 * Declaration of a benefit subject to the Verrechnungssteuer (ESTV form 103 or 102).
 */
final class StoreVstDeclarationRequest extends FormRequest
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
            'form_code' => ['required', Rule::in(VstDeclaration::Forms)],
            'tax_year' => ['sometimes', 'integer', 'between:1990,2100'],
            'benefit_type' => ['sometimes', Rule::in(['dividend', 'liquidation_surplus', 'hidden_distribution', 'interest', 'other'])],
            'beneficiary_name' => ['nullable', 'string', 'max:190'],
            'beneficiary_country' => ['nullable', 'string', 'size:2', 'alpha'],
            'resolution_date' => ['nullable', 'date_format:Y-m-d'],
            'due_date' => ['required', 'date_format:Y-m-d'],
            'gross_amount' => ['required', 'numeric', 'gt:0', 'max:999999999999'],
            'form_data' => ['nullable', 'array'],
            'notes' => ['nullable', 'string', 'max:255'],
        ];
    }
}
