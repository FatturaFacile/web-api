<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\DockEquipment;
use Modules\DockScheduling\Models\LoadingDock;

final class AvailabilityRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('viewAny', LoadingDock::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'date' => ['required', 'date_format:Y-m-d'],
            'loading_dock_id' => ['nullable', 'uuid'],
            'warehouse_id' => ['nullable', 'uuid'],
            'pallet_count' => ['nullable', 'integer', 'min:0', 'max:100000'],
            'parcel_count' => ['nullable', 'integer', 'min:0', 'max:1000000'],
            'requires_cold_chain' => ['nullable', 'boolean'],
            'equipment' => ['nullable', 'array'],
            'equipment.*' => ['string', Rule::in(DockEquipment::values())],
            'exclude_appointment_id' => ['nullable', 'uuid'],
        ];
    }
}
