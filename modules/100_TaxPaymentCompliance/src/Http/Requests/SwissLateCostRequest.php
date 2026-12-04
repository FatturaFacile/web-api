<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissAuthorityLevel;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissVatMethod;

/** Default interest of a late payment of a Swiss tax installment. */
final class SwissLateCostRequest extends FormRequest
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
            'tax_year' => ['required', 'integer', 'between:2000,2100'],
            'authority_level' => ['required', Rule::in(SwissAuthorityLevel::values())],
            'canton_code' => ['nullable', 'string', 'size:2'],
            'vat_method' => ['nullable', Rule::in(SwissVatMethod::values())],
            'amount' => ['required', 'numeric', 'gt:0', 'max:999999999999.99'],
            'due_date' => ['required', 'date'],
            'payment_date' => ['required', 'date', 'after:due_date'],
        ];
    }
}
