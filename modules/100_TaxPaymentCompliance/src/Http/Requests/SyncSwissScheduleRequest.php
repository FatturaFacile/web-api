<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissAuthorityLevel;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissVatMethod;

/** Build or update the installment plan of a Swiss tax authority. */
final class SyncSwissScheduleRequest extends FormRequest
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
            'ytd_profit' => ['nullable', 'numeric'],
            'ytd_capital' => ['nullable', 'numeric', 'min:0'],
            'estimated_amount' => ['nullable', 'numeric', 'min:0'],
            'as_of' => ['nullable', 'date'],
        ];
    }
}
