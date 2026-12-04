<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Quick creation of a walk-in B2B or B2C customer at the counter (P.IVA, Codice Fiscale, SDI/PEC for Italy; UID/MWST and address for Switzerland).
 */
final class QuickCustomerRequest extends FormRequest
{
    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'company_name' => ['nullable', 'string', 'max:160', 'required_without_all:first_name,last_name'],
            'first_name' => ['nullable', 'string', 'max:80'],
            'last_name' => ['nullable', 'string', 'max:80'],
            'vat_number' => ['nullable', 'string', 'max:30'],
            'fiscal_code' => ['nullable', 'string', 'max:20'],
            'sdi_code' => ['nullable', 'string', 'max:7'],
            'pec' => ['nullable', 'email', 'max:160'],
            'uid_number' => ['nullable', 'string', 'max:30'],
            'email' => ['nullable', 'email', 'max:160'],
            'country' => ['nullable', 'string', 'size:2'],
            'address' => ['nullable', 'array'],
            'address.street' => ['nullable', 'string', 'max:160'],
            'address.house_number' => ['nullable', 'string', 'max:20'],
            'address.postal_code' => ['nullable', 'string', 'max:20'],
            'address.city' => ['nullable', 'string', 'max:120'],
            'address.state_canton' => ['nullable', 'string', 'max:60'],
            'address.country' => ['nullable', 'string', 'size:2'],
        ];
    }
}
