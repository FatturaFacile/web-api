<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Treasury\Models\SddMandate;

/**
 * A new SEPA Direct Debit mandate signed by a customer.
 */
final class StoreSddMandateRequest extends FormRequest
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
            'customer_id' => ['required', 'uuid'],
            'bank_account_id' => ['nullable', 'uuid'],
            'mandate_reference' => ['required', 'string', 'max:35', 'regex:/^[A-Za-z0-9+?\/\-:().,\' ]+$/'],
            'scheme' => ['required', 'string', Rule::in(SddMandate::SCHEMES)],
            'sequence_mode' => ['nullable', 'string', Rule::in([SddMandate::RECURRENT, SddMandate::ONE_OFF])],
            'signature_date' => ['required', 'date', 'before_or_equal:today'],
            'valid_until' => ['nullable', 'date', 'after:signature_date'],
            'debtor_name' => ['required', 'string', 'max:70'],
            'debtor_iban' => ['required', 'string', 'max:42'],
            'debtor_bic' => ['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z2-9][A-Na-np-z0-9]([A-Za-z0-9]{3})?$/'],
            'creditor_identifier' => ['nullable', 'string', 'max:35'],
            'notice_days' => ['nullable', 'integer', 'between:1,60'],
        ];
    }
}
