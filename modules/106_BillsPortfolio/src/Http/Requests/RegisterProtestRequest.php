<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BillsPortfolio\Domain\Enums\DossierKind;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * Recall, unpaid return or protest of an effect (also its preview): the causal, the bank and protest fees and the default interest.
 */
final class RegisterProtestRequest extends FormRequest
{
    use PortfolioRules;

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
            'kind' => ['required', Rule::enum(DossierKind::class)],
            'event_date' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:today'],
            'reason_code' => ['nullable', 'string', 'max:30'],
            'reason' => ['nullable', 'string', 'max:1000'],
            'notary_name' => ['nullable', 'string', 'max:140'],
            'bank_fees_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'protest_fees_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'default_interest_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
