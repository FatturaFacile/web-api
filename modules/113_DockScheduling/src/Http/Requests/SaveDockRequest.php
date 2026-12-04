<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\DockEquipment;
use Modules\DockScheduling\Domain\Enums\DockType;
use Modules\DockScheduling\Models\LoadingDock;

final class SaveDockRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('manage', LoadingDock::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $weekday = ['nullable', 'array'];

        return [
            'warehouse_id' => [$required, 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())],
            'code' => [$required, 'string', 'max:30'],
            'name' => [$required, 'string', 'max:120'],
            'dock_type' => [$required, Rule::in(DockType::values())],
            'hourly_capacity_pallets' => ['sometimes', 'integer', 'min:1', 'max:1000'],
            'max_vehicle_length_m' => ['nullable', 'numeric', 'min:1', 'max:40'],
            'required_equipment' => ['sometimes', 'array'],
            'required_equipment.*' => ['string', Rule::in(DockEquipment::values()), 'distinct'],
            'operating_hours' => ['sometimes', 'array'],
            'operating_hours.weekly' => ['required_with:operating_hours', 'array'],
            'operating_hours.weekly.*' => $weekday,
            'operating_hours.weekly.*.open' => ['required_with:operating_hours.weekly.*', 'date_format:H:i'],
            'operating_hours.weekly.*.close' => ['required_with:operating_hours.weekly.*', 'date_format:H:i'],
            'operating_hours.weekly.*.breaks' => ['nullable', 'array', 'max:6'],
            'operating_hours.weekly.*.breaks.*.start' => ['required', 'date_format:H:i'],
            'operating_hours.weekly.*.breaks.*.end' => ['required', 'date_format:H:i'],
            'operating_hours.buffer_minutes' => ['nullable', 'integer', 'min:0', 'max:120'],
            'slot_calculation_rules' => ['sometimes', 'array'],
            'slot_calculation_rules.base_minutes' => ['nullable', 'numeric', 'min:0', 'max:600'],
            'slot_calculation_rules.minutes_per_pallet' => ['nullable', 'numeric', 'min:0', 'max:60'],
            'slot_calculation_rules.minutes_per_parcel' => ['nullable', 'numeric', 'min:0', 'max:60'],
            'slot_calculation_rules.min_slot_minutes' => ['nullable', 'integer', 'min:5', 'max:600'],
            'slot_calculation_rules.max_slot_minutes' => ['nullable', 'integer', 'min:5', 'max:1440'],
            'slot_calculation_rules.grid_minutes' => ['nullable', 'integer', Rule::in([5, 10, 15, 20, 30, 60])],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
