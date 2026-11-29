<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\NotaryVertical\Http\Requests\Concerns\NotaryRules;

/**
 * Interest accrued on the dedicated account (POST ledger/interest) or remitted to the State, Fondo PMI (POST ledger/interest/remit).
 */
final class InterestRequest extends FormRequest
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
            'value_date' => ['required', 'date'],
            'escrow_deposit_id' => ['nullable', 'uuid', $this->inTenant('notary_escrow_deposits')],
            'bank_reference' => ['nullable', 'string', 'max:80'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
