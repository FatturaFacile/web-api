<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CorporateInsurance\Http\Requests\Concerns\InsuranceRules;

/**
 * Record the bank receipt of an indemnity and post it to the ledger.
 */
final class SettleIndemnityRequest extends FormRequest
{
    use InsuranceRules;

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
            'amount' => ['required', 'numeric', 'gt:0', 'max:1000000000'],
            'received_date' => ['nullable', 'date', 'before_or_equal:today'],
            'bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'document_reference' => ['nullable', 'string', 'max:80'],
        ];
    }
}
