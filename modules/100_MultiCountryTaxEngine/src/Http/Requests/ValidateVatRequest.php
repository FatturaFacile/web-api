<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class ValidateVatRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /** @return array<string, mixed> */
    public function rules(): array
    {
        return [
            'country_code' => ['required', 'string', 'size:2'],
            'vat_number' => ['required', 'string', 'max:40'],
        ];
    }
}
