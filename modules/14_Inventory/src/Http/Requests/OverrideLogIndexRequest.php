<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\Inventory\Enums\OverrideReasonCode;
use Modules\Inventory\Http\Requests\Concerns\ValidatesTenantRecords;

final class OverrideLogIndexRequest extends FormRequest
{
    use ValidatesTenantRecords;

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
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'stock_item_id' => ['nullable', 'uuid', $this->tenantExists('stock_items')],
            'override_reason_code' => ['nullable', Rule::enum(OverrideReasonCode::class)],
            'violation_type' => ['nullable', Rule::in(['shelf_life', 'fefo_sequence'])],
            'authorized_by_user_id' => ['nullable', 'uuid'],
            'sales_order_id' => ['nullable', 'uuid'],
            'pick_list_id' => ['nullable', 'uuid'],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:200'],
        ];
    }
}
