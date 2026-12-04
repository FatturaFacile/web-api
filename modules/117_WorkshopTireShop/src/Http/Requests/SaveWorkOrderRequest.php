<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\TireCategory;
use Modules\WorkshopTireShop\Http\Requests\Concerns\WorkshopTireShopRules;

/**
 * Create or change a work order: vehicle, schedule on a bay, intake (mileage, fuel level, walk-around damage), courtesy car, technician time logs, labour
 * lines and part lines. A change sends only the fields it changes; lines are replaced when sent.
 */
final class SaveWorkOrderRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';

        return [
            'vehicle_id' => [$required, 'uuid', $this->inTenant('wts_vehicles')],
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'bay_id' => ['nullable', 'uuid', $this->inTenant('workshop_bays', false)],
            'service_kind' => ['nullable', Rule::enum(BayType::class)],
            'scheduled_start' => ['nullable', 'date', 'required_with:scheduled_end'],
            'scheduled_end' => ['nullable', 'date', 'required_with:scheduled_start', 'after:scheduled_start'],
            'intake_mileage_km' => ['nullable', 'integer', 'min:0', 'max:5000000'],
            'fuel_level_percentage' => ['nullable', 'integer', 'min:0', 'max:100'],
            'walkaround_damage' => ['nullable', 'array', 'max:60'],
            'walkaround_damage.*.zone' => ['required', 'string', 'max:40'],
            'walkaround_damage.*.x' => ['required', 'numeric', 'min:0', 'max:100'],
            'walkaround_damage.*.y' => ['required', 'numeric', 'min:0', 'max:100'],
            'walkaround_damage.*.type' => ['required', 'string', 'max:40'],
            'walkaround_damage.*.photo_urls' => ['nullable', 'array', 'max:10'],
            'walkaround_damage.*.photo_urls.*' => ['string', 'max:500'],
            'courtesy_car_vehicle_id' => ['nullable', 'uuid', $this->inTenant('wts_vehicles')],
            'technician_time_logs' => ['nullable', 'array', 'max:200'],
            'technician_time_logs.*.technician_user_id' => ['nullable', 'uuid'],
            'technician_time_logs.*.started_at' => ['required', 'date'],
            'technician_time_logs.*.ended_at' => ['nullable', 'date', 'after_or_equal:technician_time_logs.*.started_at'],
            'linked_tire_deposit_id' => ['nullable', 'uuid', $this->inTenant('wts_tire_deposits')],
            'notes' => ['nullable', 'string', 'max:5000'],
            'labor_lines' => ['sometimes', 'array', 'max:100'],
            'labor_lines.*.labor_guide_code' => ['nullable', 'string', 'max:40'],
            'labor_lines.*.description' => ['required', 'string', 'max:255'],
            'labor_lines.*.hours' => ['required', 'numeric', 'min:0', 'max:1000'],
            'labor_lines.*.hourly_rate' => ['required', 'numeric', 'min:0', 'max:100000'],
            'labor_lines.*.vat_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'labor_lines.*.technician_user_id' => ['nullable', 'uuid'],
            'part_lines' => ['sometimes', 'array', 'max:200'],
            'part_lines.*.product_id' => ['nullable', 'uuid', $this->inTenant('products', false)],
            'part_lines.*.sku' => ['nullable', 'string', 'max:100'],
            'part_lines.*.description' => ['required', 'string', 'max:255'],
            'part_lines.*.quantity' => ['required', 'numeric', 'gt:0', 'max:100000'],
            'part_lines.*.unit_price' => ['required', 'numeric', 'min:0', 'max:1000000'],
            'part_lines.*.vat_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'part_lines.*.is_tire' => ['nullable', 'boolean'],
            'part_lines.*.is_new_tire' => ['nullable', 'boolean'],
            'part_lines.*.tire_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:500', 'required_if:part_lines.*.is_tire,true,1'],
            'part_lines.*.tire_category' => ['nullable', Rule::enum(TireCategory::class), 'required_if:part_lines.*.is_tire,true,1'],
            'part_lines.*.batch_lot' => ['nullable', 'string', 'max:60'],
        ];
    }
}
