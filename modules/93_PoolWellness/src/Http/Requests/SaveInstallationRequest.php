<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\PoolWellness\Domain\Enums\CirculationType;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\FilterMedia;
use Modules\PoolWellness\Domain\Enums\InstallationType;
use Modules\PoolWellness\Domain\Enums\LiningType;
use Modules\PoolWellness\Domain\Enums\SpaFeature;
use Modules\PoolWellness\Domain\Enums\StandardProfile;
use Modules\PoolWellness\Http\Requests\Concerns\PoolRules;

/**
 * Create or replace an installation of the technical registry.
 */
final class SaveInstallationRequest extends FormRequest
{
    use PoolRules;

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
            'code' => ['nullable', 'string', 'max:40', Rule::unique('pool_installations', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))],
            'name' => ['required', 'string', 'max:160'],
            'installation_type' => ['required', Rule::enum(InstallationType::class)],
            'customer_id' => ['nullable', 'uuid', $this->inTenant('contacts')],
            'address_line' => ['nullable', 'string', 'max:200'],
            'postal_code' => ['nullable', 'string', 'max:12'],
            'municipality' => ['nullable', 'string', 'max:120'],
            'province_or_canton' => ['nullable', 'string', 'max:60'],
            'country' => ['required', Rule::in(['IT', 'CH'])],
            'zone' => ['nullable', 'string', 'max:80'],
            'latitude' => ['nullable', 'numeric', 'between:-90,90'],
            'longitude' => ['nullable', 'numeric', 'between:-180,180'],
            'default_technician_id' => ['nullable', 'uuid'],
            'crew_label' => ['nullable', 'string', 'max:60'],
            'volume_cubic_meters' => ['required', 'numeric', 'gt:0', 'max:9999999'],
            'surface_square_meters' => ['nullable', 'numeric', 'gt:0', 'max:9999999'],
            'min_depth_m' => ['nullable', 'numeric', 'min:0', 'max:99'],
            'max_depth_m' => ['nullable', 'numeric', 'min:0', 'max:99', 'gte:min_depth_m'],
            'target_water_temperature_celsius' => ['nullable', 'numeric', 'between:0,60'],
            'lining_type' => ['nullable', Rule::enum(LiningType::class)],
            'circulation_type' => ['nullable', Rule::enum(CirculationType::class)],
            'spa_features' => ['nullable', 'array'],
            'spa_features.*' => [Rule::enum(SpaFeature::class)],
            'filter_diameter_mm' => ['nullable', 'integer', 'between:1,5000'],
            'filter_media' => ['nullable', Rule::enum(FilterMedia::class)],
            'filter_media_replacement_due' => ['nullable', 'date'],
            'pump_flow_rate_m3h' => ['nullable', 'numeric', 'gt:0', 'max:99999'],
            'disinfection_system' => ['nullable', Rule::enum(DisinfectionSystem::class)],
            'has_heat_pump' => ['nullable', 'boolean'],
            'has_winter_cover' => ['nullable', 'boolean'],
            'has_dosing_control_unit' => ['nullable', 'boolean'],
            'dosing_controller_metadata' => ['nullable', 'array'],
            'dosing_controller_metadata.controller_model' => ['nullable', 'string', 'max:120'],
            'dosing_controller_metadata.redox_probe' => ['nullable', 'string', 'max:120'],
            'dosing_controller_metadata.ph_probe' => ['nullable', 'string', 'max:120'],
            'dosing_controller_metadata.amperometric_probe' => ['nullable', 'string', 'max:120'],
            'dosing_controller_metadata.telemetry_endpoint' => ['nullable', 'string', 'max:255'],
            'standard_profile' => ['required', Rule::enum(StandardProfile::class)],
            'is_active' => ['nullable', 'boolean'],
            'notes' => ['nullable', 'string', 'max:4000'],
        ];
    }
}
