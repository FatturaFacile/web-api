<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class StoreTaxRuleMatrixRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            'rule_code' => ['required', 'string', 'max:60'],
            'seller_country' => ['required', 'string', 'size:2'],
            'buyer_country' => ['nullable', 'string', 'size:2'],
            'buyer_country_group' => ['nullable', 'string', 'in:DOMESTIC,EU,EXTRA_EU,CH'],
            'buyer_type' => ['required', 'string', 'in:B2B,B2C,PA,ANY'],
            'vat_validation_status' => ['required', 'string', 'in:VALID,INVALID,NOT_APPLICABLE,ANY'],
            'product_category' => ['required', 'string', 'in:GOODS,DIGITAL_SERVICES,PHYSICAL_SERVICES,TRIANGULATION,ANY'],
            'regime' => ['required', 'string', 'max:40'],
            'rate_type' => ['required', 'string', 'max:30'],
            'uncl5305_category_code' => ['required', 'string', 'in:S,Z,E,AE,K,G,O'],
            'natura_iva_code' => ['nullable', 'string', 'max:10'],
            'vatex_code' => ['nullable', 'string', 'max:30'],
            'exemption_reason_key' => ['nullable', 'string', 'max:150'],
            'legal_notice_key' => ['nullable', 'string', 'max:150'],
            'threshold_amount' => ['nullable', 'numeric', 'min:0'],
            'threshold_currency' => ['nullable', 'string', 'size:3'],
            'priority' => ['required', 'integer', 'min:1', 'max:1000'],
            'valid_from' => ['required', 'date'],
            'valid_to' => ['nullable', 'date', 'after_or_equal:valid_from'],
        ];
    }
}
