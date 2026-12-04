<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PosTerminal\Domain\Enums\CashMovementType;

/**
 * Cash in, cash out or safe drop of the drawer (idempotent per client uuid).
 */
final class RecordCashMovementRequest extends FormRequest
{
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
            'client_offline_uuid' => ['required', 'uuid'],
            'type' => ['required', Rule::in(CashMovementType::values())],
            'amount' => ['required', 'numeric', 'gt:0', 'max:9999999'],
            'reason' => ['nullable', 'string', 'max:255'],
            'reference' => ['nullable', 'string', 'max:120'],
            'occurred_at' => ['nullable', 'date'],
        ];
    }
}
