<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Online registry lookup: by UID or company name (Zefix, `uid` / `name`) or by VAT number (VIES, `country_code` /
 * `vat_number`). When a supplier id is given, a successful answer is stored on its master data.
 */
final class LookupRequest extends FormRequest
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
            'uid' => ['nullable', 'string', 'max:30', 'required_without:name'],
            'name' => ['nullable', 'string', 'min:3', 'max:150', 'required_without:uid'],
            'country_code' => ['sometimes', 'string', 'size:2'],
            'vat_number' => ['sometimes', 'string', 'max:30'],
            'supplier_id' => ['nullable', 'uuid'],
        ];
    }
}
