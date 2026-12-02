<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Create or change the ADR equipment of a vehicle.
 */
final class SaveVehicleProfileRequest extends FormRequest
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
        $required = $this->isMethod('POST') ? 'required' : 'sometimes';
        $tenantId = app(TenantContext::class)->getTenantId();
        $ignore = $this->route('id');

        return [
            'fleet_vehicle_id' => ['nullable', 'uuid'],
            'license_plate' => [$required, 'string', 'max:20', Rule::unique('adr_vehicle_profiles', 'license_plate')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ignore)],
            'has_orange_plates' => ['sometimes', 'boolean'],
            'has_adr_equipment_kit' => ['sometimes', 'boolean'],
            'adr_vehicle_certificate_expiry' => ['nullable', 'date'],
            'tunnel_permit_category' => ['nullable', 'string', Rule::in(['A', 'B', 'C', 'D', 'E'])],
        ];
    }
}
