<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Http\Requests\Concerns\RtiRules;

/** Filters and paging of the list endpoints. */
final class ListFilterRequest extends FormRequest
{
    use RtiRules;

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
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
            'search' => ['nullable', 'string', 'max:120'],
            'status' => ['nullable', 'string', 'max:40'],
            'category' => ['nullable', 'string', 'max:40'],
            'tracking_mode' => ['nullable', 'string', 'max:40'],
            'movement_type' => ['nullable', 'string', 'max:40'],
            'billing_type' => ['nullable', 'string', 'max:40'],
            'rti_container_type_id' => ['nullable', 'uuid'],
            'rti_serialized_unit_id' => ['nullable', 'uuid'],
            'counterparty_type' => ['nullable', Rule::in(CounterpartyType::values())],
            'counterparty_id' => ['nullable', 'uuid'],
            'holder_type' => ['nullable', 'string', 'max:20'],
            'holder_id' => ['nullable', 'uuid'],
            'warehouse_id' => ['nullable', 'uuid'],
            'is_active' => ['nullable', 'boolean'],
            'open_only' => ['nullable', 'boolean'],
            'overdue_only' => ['nullable', 'boolean'],
            'include_empty' => ['nullable', 'boolean'],
            'inspection_expired' => ['nullable', 'boolean'],
            'inspection_due_before' => ['nullable', 'date'],
            'sanitation_due' => ['nullable', 'boolean'],
            'due_within_days' => ['nullable', 'integer', 'min:1', 'max:365'],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date'],
            'on' => ['nullable', 'date'],
            'as_of' => ['nullable', 'date'],
            'format' => ['nullable', 'in:json,pdf'],
        ];
    }
}
