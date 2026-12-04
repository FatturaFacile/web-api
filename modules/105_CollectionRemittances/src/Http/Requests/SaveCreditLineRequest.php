<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollectionRemittances\Domain\Enums\CreditFacilityType;
use Modules\CollectionRemittances\Http\Requests\Concerns\CollectionRules;

/**
 * Create or change a bank credit line (castelletto).
 */
final class SaveCreditLineRequest extends FormRequest
{
    use CollectionRules;

    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'company_bank_account_id' => [$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', $this->inTenant('bank_accounts')],
            'facility_type' => [$this->isMethod('POST') ? 'required' : 'prohibited', Rule::enum(CreditFacilityType::class)],
            'granted_limit_amount' => [$required, 'numeric', 'min:0', 'max:9999999999'],
            'interest_rate_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'commission_fee_amount' => ['nullable', 'numeric', 'min:0'],
            'advance_percentage' => ['nullable', 'numeric', 'min:1', 'max:100'],
            'currency' => [$required, Rule::in(['EUR', 'CHF'])],
            'valid_from' => ['nullable', 'date_format:Y-m-d'],
            'valid_to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from'],
            'is_active' => ['nullable', 'boolean'],
        ];
    }
}
