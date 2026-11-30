<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Identifiers of the structure for the regulatory flows.
 */
final class BillingProfileRequest extends FormRequest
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
            'zsr_number' => ['nullable', 'string', 'max:20'],
            'gln' => ['nullable', 'string', 'max:20'],
            'canton' => ['nullable', 'string', 'size:2'],
            'structure_code' => ['nullable', 'string', 'max:20'],
        ];
    }
}
