<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * An amendment of a mandate: debtor account, name, reference or notice period.
 */
final class AmendSddMandateRequest extends FormRequest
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
            'mandate_reference' => ['nullable', 'string', 'max:35', 'regex:/^[A-Za-z0-9+?\/\-:().,\' ]+$/'],
            'debtor_name' => ['nullable', 'string', 'max:70'],
            'debtor_iban' => ['nullable', 'string', 'max:42'],
            'debtor_bic' => ['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z2-9][A-Na-np-z0-9]([A-Za-z0-9]{3})?$/'],
            'notice_days' => ['nullable', 'integer', 'between:1,60'],
        ];
    }
}
