<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * Total or partial renewal of an effect (also its preview): the new maturity, the deferral interest and the payment on account.
 */
final class RenewEffectRequest extends FormRequest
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
            'new_due_date' => ['required', 'date_format:Y-m-d', 'after:today'],
            'new_effect_number' => ['nullable', 'string', 'max:40'],
            'interest_rate_percentage' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'deferral_days' => ['nullable', 'integer', 'min:0', 'max:1825'],
            'partial_payment_amount' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'stamp_duty_declared' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'renewed_at' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:today'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
