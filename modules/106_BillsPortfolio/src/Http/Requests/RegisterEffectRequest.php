<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BillsPortfolio\Domain\Enums\EffectType;
use Modules\BillsPortfolio\Http\Requests\Concerns\PortfolioRules;

/**
 * Registers an instrument in the vault: the instrument and its domiciliation, the parties, the stamp duty declared, and the invoice installments (or the
 * supplier open items for a payable bill) it settles.
 */
final class RegisterEffectRequest extends FormRequest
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
        $payable = $this->input('effect_type') === EffectType::CAMBIALE_PASSIVA->value;

        return [
            'effect_type' => ['required', Rule::enum(EffectType::class)],
            'effect_number' => ['required', 'string', 'max:40'],
            'issue_date' => ['required', 'date_format:Y-m-d'],
            'due_date' => ['required', 'date_format:Y-m-d', 'after_or_equal:issue_date'],
            'received_on' => ['nullable', 'date_format:Y-m-d', 'before_or_equal:today'],
            'amount' => ['required', 'numeric', 'gt:0', 'max:9999999999'],
            'currency' => ['nullable', Rule::in(['EUR', 'CHF'])],
            'payment_place' => ['nullable', 'string', 'max:120'],
            'domicile_bank_name' => ['nullable', 'string', 'max:120'],
            'abi' => ['nullable', 'digits:5'],
            'cab' => ['nullable', 'digits:5'],
            'iban' => ['nullable', 'string', 'max:34'],
            'swiss_iid' => ['nullable', 'regex:/^\d{3,5}$/'],
            'bic' => ['nullable', 'regex:/^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/'],
            'customer_id' => [$payable ? 'prohibited' : 'required', 'uuid', $this->inTenant('contacts')],
            'supplier_id' => [$payable ? 'required' : 'prohibited', 'uuid', $this->inTenant('contacts')],
            'drawer_name' => ['nullable', 'string', 'max:140'],
            'drawee_name' => ['nullable', 'string', 'max:140'],
            'payee_name' => ['nullable', 'string', 'max:140'],
            'stamp_duty_declared' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'value_days' => ['nullable', 'integer', 'min:0', 'max:30'],
            'bank_account_id' => ['nullable', 'uuid', $this->inTenant('bank_accounts')],
            'notes' => ['nullable', 'string', 'max:2000'],
            'allocations' => ['nullable', 'array', 'max:100'],
            'allocations.*.invoice_installment_id' => [$payable ? 'prohibited' : 'required', 'uuid', $this->inTenant('invoice_installments')],
            'allocations.*.ap_open_item_id' => [$payable ? 'required' : 'prohibited', 'uuid', $this->inTenant('ap_open_items')],
            'allocations.*.amount' => ['required', 'numeric', 'gt:0'],
        ];
    }
}
