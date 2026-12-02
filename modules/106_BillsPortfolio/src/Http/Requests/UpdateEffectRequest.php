<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * Details of an effect still in the vault that do not change the accounting.
 */
final class UpdateEffectRequest extends FormRequest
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
            'payment_place' => ['sometimes', 'nullable', 'string', 'max:120'],
            'domicile_bank_name' => ['sometimes', 'nullable', 'string', 'max:120'],
            'abi' => ['sometimes', 'nullable', 'digits:5'],
            'cab' => ['sometimes', 'nullable', 'digits:5'],
            'iban' => ['sometimes', 'nullable', 'string', 'max:34'],
            'swiss_iid' => ['sometimes', 'nullable', 'regex:/^\d{3,5}$/'],
            'bic' => ['sometimes', 'nullable', 'regex:/^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/'],
            'drawer_name' => ['sometimes', 'nullable', 'string', 'max:140'],
            'drawee_name' => ['sometimes', 'nullable', 'string', 'max:140'],
            'payee_name' => ['sometimes', 'nullable', 'string', 'max:140'],
            'stamp_duty_declared' => ['sometimes', 'nullable', 'numeric', 'min:0', 'max:9999999'],
            'value_days' => ['sometimes', 'integer', 'min:0', 'max:30'],
            'bank_account_id' => ['sometimes', 'nullable', 'uuid', $this->inTenant('bank_accounts')],
            'notes' => ['sometimes', 'nullable', 'string', 'max:2000'],
        ];
    }
}
