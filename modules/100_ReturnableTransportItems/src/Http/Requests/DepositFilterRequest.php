<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\DepositEntryType;

/**
 * Filters of the deposit ledger and of the deposit balances.
 */
final class DepositFilterRequest extends FormRequest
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
            'counterparty_type' => ['sometimes', Rule::in(CounterpartyType::values())],
            'counterparty_id' => ['sometimes', 'uuid'],
            'entry_type' => ['sometimes', Rule::in(DepositEntryType::values())],
            'rti_container_type_id' => ['sometimes', 'uuid'],
            'from' => ['sometimes', 'date'],
            'to' => ['sometimes', 'date', 'after_or_equal:from'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:100'],
            'page' => ['sometimes', 'integer', 'min:1'],
        ];
    }
}
