<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Live check of one fiscal or banking identifier of the master data form.
 */
final class ValidateIdentifierRequest extends FormRequest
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
            'type' => ['required', Rule::in(['uid', 'iban', 'partita_iva', 'codice_fiscale', 'sdi_code'])],
            'value' => ['required', 'string', 'max:60'],
        ];
    }
}
