<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\NotaryVertical\Http\Requests\Concerns\NotaryRules;

/**
 * Electronic F24 / MUI debit of the Revenue Agency matched against the tax advances of a dossier.
 */
final class MuiDebitRequest extends FormRequest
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
            'mui_submission_id' => ['required', 'uuid', $this->inTenant('notary_mui_submissions')],
            'amount' => ['required', 'numeric', 'gt:0', 'max:1000000000'],
            'value_date' => ['required', 'date'],
            'bank_reference' => ['nullable', 'string', 'max:80'],
        ];
    }
}
