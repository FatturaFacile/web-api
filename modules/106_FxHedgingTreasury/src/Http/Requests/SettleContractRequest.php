<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Settle a forward (an allocation, or directly at maturity) at the locked-in rate.
 */
final class SettleContractRequest extends FormRequest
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
            'settlement_date' => ['required', 'date'],
            'allocation_id' => ['nullable', 'uuid'],
            'amount' => ['nullable', 'numeric', 'gt:0'],
            'spot_rate' => ['nullable', 'numeric', 'gt:0'],
            'post_to_ledger' => ['nullable', 'boolean'],
        ];
    }
}
