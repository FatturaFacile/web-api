<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\ServiceEntryType;
use Modules\WorkshopTireShop\Http\Requests\Concerns\WorkshopTireShopRules;

/**
 * An entry of the digital service book of a vehicle.
 */
final class SaveServiceHistoryRequest extends FormRequest
{
    use WorkshopTireShopRules;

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
            'entry_date' => ['nullable', 'date'],
            'mileage_km' => ['nullable', 'integer', 'min:0', 'max:5000000'],
            'entry_type' => ['nullable', Rule::enum(ServiceEntryType::class)],
            'work_order_id' => ['nullable', 'uuid', $this->inTenant('wts_work_orders')],
            'parts' => ['nullable', 'array', 'max:100'],
            'parts.*.description' => ['required', 'string', 'max:255'],
            'parts.*.sku' => ['nullable', 'string', 'max:100'],
            'parts.*.quantity' => ['nullable', 'numeric', 'min:0'],
            'batch_lots' => ['nullable', 'array', 'max:100'],
            'batch_lots.*.description' => ['required', 'string', 'max:255'],
            'batch_lots.*.batch_lot' => ['required', 'string', 'max:60'],
            'technician_notes' => ['nullable', 'string', 'max:5000'],
            'next_deadlines' => ['nullable', 'array', 'max:20'],
            'next_deadlines.*.label' => ['required', 'string', 'max:120'],
            'next_deadlines.*.due_date' => ['nullable', 'date'],
            'next_deadlines.*.due_mileage_km' => ['nullable', 'integer', 'min:0'],
        ];
    }
}
