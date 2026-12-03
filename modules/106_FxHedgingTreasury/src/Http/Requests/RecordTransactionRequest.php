<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\FxHedgingTreasury\Domain\Enums\SecurityTransactionType;

/**
 * Record a securities ledger movement.
 */
final class RecordTransactionRequest extends FormRequest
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
            'transaction_type' => ['required', Rule::enum(SecurityTransactionType::class)],
            'trade_date' => ['required', 'date'],
            'quantity' => ['nullable', 'numeric', 'gt:0', 'required_if:transaction_type,buy,sell'],
            'price' => ['nullable', 'numeric', 'min:0', 'required_if:transaction_type,buy,sell,year_end_valuation'],
            'amount' => ['nullable', 'numeric', 'gt:0', 'required_if:transaction_type,coupon_receipt'],
            'fees' => ['nullable', 'numeric', 'min:0'],
            'accrued_interest' => ['nullable', 'numeric', 'min:0'],
            'withholding_tax' => ['nullable', 'numeric', 'min:0'],
            'notes' => ['nullable', 'string', 'max:255'],
        ];
    }
}
