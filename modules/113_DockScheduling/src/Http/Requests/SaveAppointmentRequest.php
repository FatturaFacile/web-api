<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\DockScheduling\Domain\Enums\DockDirection;
use Modules\DockScheduling\Domain\Enums\DockEquipment;
use Modules\DockScheduling\Domain\Enums\DriverLanguage;
use Modules\DockScheduling\Domain\Enums\ReferenceType;
use Modules\DockScheduling\Models\DockAppointment;

final class SaveAppointmentRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('operate', DockAppointment::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $create = $this->isMethod('POST');
        $tenantId = (string) app(TenantContext::class)->getTenantId();

        return [
            'loading_dock_id' => ['nullable', 'uuid', Rule::exists('loading_docks', 'id')->where('tenant_id', $tenantId)],
            'warehouse_id' => ['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)],
            'direction' => ['nullable', Rule::in(DockDirection::values())],
            'scheduled_start_at' => ['nullable', 'date'],
            'reference_type' => [$create ? 'required' : 'sometimes', Rule::in(ReferenceType::values())],
            'reference_id' => ['nullable', 'uuid'],
            'reference_number' => ['nullable', 'string', 'max:80'],
            'pallet_count' => [$create ? 'required' : 'sometimes', 'integer', 'min:0', 'max:100000'],
            'parcel_count' => ['nullable', 'integer', 'min:0', 'max:1000000'],
            'cargo_notes' => ['nullable', 'string', 'max:2000'],
            'requires_cold_chain' => ['nullable', 'boolean'],
            'special_equipment_needed' => ['nullable', 'array'],
            'special_equipment_needed.*' => ['string', Rule::in(DockEquipment::values()), 'distinct'],
            'carrier_company_name' => ['nullable', 'string', 'max:160'],
            'tractor_plate' => ['nullable', 'string', 'max:20'],
            'trailer_plate' => ['nullable', 'string', 'max:20'],
            'driver_name' => ['nullable', 'string', 'max:120'],
            'driver_phone' => ['nullable', 'string', 'max:40'],
            'driver_email' => ['nullable', 'email', 'max:160'],
            'driver_language' => ['nullable', Rule::in(DriverLanguage::values())],
            'send_link' => ['nullable', 'boolean'],
        ];
    }
}
