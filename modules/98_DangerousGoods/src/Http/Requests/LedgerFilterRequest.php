<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DangerousGoods\Domain\Enums\DeliveryStatus;
use Modules\DangerousGoods\Domain\Enums\SdsTrigger;

/**
 * Filters of the evidentiary ledger of the safety data sheet dispatches (list and export).
 */
final class LedgerFilterRequest extends FormRequest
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
            'customer_id' => ['nullable', 'uuid'],
            'product_id' => ['nullable', 'uuid'],
            'status' => ['nullable', Rule::enum(DeliveryStatus::class)],
            'trigger' => ['nullable', Rule::enum(SdsTrigger::class)],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'format' => ['nullable', Rule::in(['csv', 'pdf'])],
            'per_page' => ['nullable', 'integer', 'between:1,100'],
            'page' => ['nullable', 'integer', 'min:1'],
        ];
    }
}
