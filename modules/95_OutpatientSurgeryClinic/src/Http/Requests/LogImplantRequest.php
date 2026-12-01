<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Implanted device scanned from its UDI barcode.
 */
final class LogImplantRequest extends FormRequest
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
            'udi_barcode' => ['required', 'string', 'max:200'],
            'quantity' => ['nullable', 'integer', 'min:1', 'max:50'],
            'device_name' => ['nullable', 'string', 'max:200'],
            'manufacturer' => ['nullable', 'string', 'max:160'],
        ];
    }
}
