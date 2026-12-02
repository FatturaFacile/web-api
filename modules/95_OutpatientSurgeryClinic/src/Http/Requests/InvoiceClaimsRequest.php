<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Billing contact of every insurer claim, by claim sequence.
 */
final class InvoiceClaimsRequest extends FormRequest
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
            'payer_contacts' => ['nullable', 'array'],
            'payer_contacts.*' => ['uuid'],
        ];
    }
}
