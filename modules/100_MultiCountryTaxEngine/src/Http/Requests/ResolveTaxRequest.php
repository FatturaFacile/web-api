<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class ResolveTaxRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            'seller_country' => ['required', 'string', 'size:2'],
            'buyer_country' => ['required', 'string', 'size:2'],
            'buyer_type' => ['required', 'string', 'in:B2B,B2C,PA'],
            'product_category' => ['required', 'string', 'in:GOODS,DIGITAL_SERVICES,PHYSICAL_SERVICES,TRIANGULATION'],
            'supply_date' => ['required', 'date'],
            'net_amount' => ['required', 'numeric', 'min:0'],
            'rate_type' => ['sometimes', 'string', 'max:30'],
            'buyer_vat_number' => ['nullable', 'string', 'max:40'],
            'eu_distance_sales_ytd_eur' => ['sometimes', 'numeric', 'min:0'],
            'ch_mail_order_sales_ytd_chf' => ['sometimes', 'numeric', 'min:0'],
            'oss_registered' => ['sometimes', 'boolean'],
            'ioss_registered' => ['sometimes', 'boolean'],
        ];
    }
}
