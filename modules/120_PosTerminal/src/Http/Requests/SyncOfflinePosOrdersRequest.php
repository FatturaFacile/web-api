<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PosTerminal\Domain\Enums\CashMovementType;
use Modules\PosTerminal\Http\Requests\Concerns\PosOrderRules;

/**
 * Batch of orders and cash movements queued while the till was offline.
 */
final class SyncOfflinePosOrdersRequest extends FormRequest
{
    use PosOrderRules;

    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'orders' => ['nullable', 'array', 'max:200'],
            'cash_movements' => ['nullable', 'array', 'max:500'],
            'cash_movements.*.client_offline_uuid' => ['required', 'uuid'],
            'cash_movements.*.pos_session_id' => ['required', 'uuid'],
            'cash_movements.*.type' => ['required', Rule::in(CashMovementType::values())],
            'cash_movements.*.amount' => ['required', 'numeric', 'gt:0'],
            'cash_movements.*.reason' => ['nullable', 'string', 'max:255'],
            'cash_movements.*.reference' => ['nullable', 'string', 'max:120'],
            'cash_movements.*.occurred_at' => ['nullable', 'date'],
        ] + $this->orderRules('orders.*.');
    }
}
