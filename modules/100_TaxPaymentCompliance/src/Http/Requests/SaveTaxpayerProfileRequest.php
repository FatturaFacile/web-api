<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\TaxPaymentCompliance\Domain\Enums\SwissVatMethod;

/** Change the fiscal identity of the company. */
final class SaveTaxpayerProfileRequest extends FormRequest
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
            'country' => ['sometimes', Rule::in(['IT', 'CH'])],
            'fiscal_code' => ['nullable', 'string', 'max:16'],
            'vat_number' => ['nullable', 'string', 'max:20'],
            'taxpayer_name' => ['nullable', 'string', 'max:100'],
            'canton_code' => ['nullable', 'string', 'size:2'],
            'swiss_vat_method' => ['sometimes', Rule::in(SwissVatMethod::values())],
            'swiss_uid' => ['nullable', 'string', 'max:20'],
            'overdue_tax_rolls_amount' => ['sometimes', 'numeric', 'min:0', 'max:999999999999.99'],
            'debtor_iban' => ['nullable', 'string', 'max:34'],
            'inps_matricola' => ['nullable', 'string', 'max:20'],
            'inps_office_code' => ['nullable', 'string', 'max:6'],
            'inail_office_code' => ['nullable', 'string', 'max:10'],
            'inail_position' => ['nullable', 'string', 'max:12'],
        ];
    }
}
