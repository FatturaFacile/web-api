<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\NotaryVertical\Http\Requests\Concerns\NotaryRules;

/**
 * Incoming client payment split between tax advances, price escrow (dedicated account) and professional fees (ordinary account).
 * The split must add up to the amount cent for cent: the ledger checks it.
 */
final class PaymentRequest extends FormRequest
{
    use NotaryRules;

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
            'dossier_id' => ['required', 'uuid', $this->inTenant('notary_deed_dossiers')],
            'amount' => ['required', 'numeric', 'gt:0', 'max:1000000000'],
            'tax_advance' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'price_escrow' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'fees' => ['nullable', 'numeric', 'min:0', 'max:1000000000'],
            'value_date' => ['required', 'date'],
            'bank_reference' => ['nullable', 'string', 'max:80'],
            'counterparty' => ['nullable', 'string', 'max:160'],
            'escrow_beneficiary' => ['nullable', 'string', 'max:160'],
            'escrow_beneficiary_iban' => ['nullable', 'string', 'max:34'],
        ];
    }
}
