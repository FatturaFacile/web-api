<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\SolarOm\Domain\Enums\Country;
use Modules\SolarOm\Domain\Enums\PlantType;
use Modules\SolarOm\Domain\Enums\TrackerType;

final class SavePlantRequest extends SolarOmRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $creating = $this->isMethod('POST');
        $required = $creating ? 'required' : 'sometimes';
        $code = Rule::unique('solar_plant_twins', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at');

        if (! $creating) {
            $code->ignore((string) $this->route('id'));
        }

        return [
            'code' => [$required, 'string', 'max:40', $code],
            'name' => [$required, 'string', 'max:200'],
            'country' => [$required, Rule::enum(Country::class)],
            'plant_type' => ['sometimes', Rule::enum(PlantType::class)],
            'municipality' => ['nullable', 'string', 'max:120'],
            'province_canton' => ['nullable', 'string', 'max:4'],
            'nominal_power_kwp' => [$required, 'numeric', 'min:0', 'max:9999999'],
            'nominal_power_kw' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'bess_capacity_kwh' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'bess_power_kw' => ['nullable', 'numeric', 'min:0', 'max:9999999'],
            'latitude' => ['nullable', 'numeric', 'between:-90,90', 'required_with:longitude'],
            'longitude' => ['nullable', 'numeric', 'between:-180,180', 'required_with:latitude'],
            'polygon_geojson' => ['nullable', 'string', 'max:20000'],
            'tilt_deg' => ['nullable', 'numeric', 'between:0,90'],
            'azimuth_deg' => ['nullable', 'numeric', 'between:0,360'],
            'tracker_type' => ['sometimes', Rule::enum(TrackerType::class)],
            'commissioning_date' => ['nullable', 'date'],
            'design_pr_percent' => ['sometimes', 'numeric', 'between:40,100'],
            'guaranteed_availability_percent' => ['sometimes', 'numeric', 'between:50,100'],
            'irradiance_threshold_wm2' => ['sometimes', 'integer', 'between:0,500'],
            'energy_tariff' => ['sometimes', 'numeric', 'min:0', 'max:10'],
            'currency' => ['sometimes', Rule::in(['EUR', 'CHF'])],
            'sla_penalty_multiplier' => ['sometimes', 'numeric', 'between:0,100'],
            'sla_bonus_multiplier' => ['sometimes', 'numeric', 'between:0,100'],
            'sla_bonus_threshold_percent' => ['nullable', 'numeric', 'between:50,100'],
            'liquidated_damages_formula' => ['nullable', 'string', 'max:2000'],
            'washing_cost_per_kwp' => ['sometimes', 'numeric', 'min:0', 'max:1000'],
            'om_monthly_fee' => ['sometimes', 'numeric', 'min:0', 'max:99999999'],
            'adm_officina_elettrica' => ['sometimes', 'boolean'],
            'customer_contact_id' => ['nullable', 'uuid', $this->existsInTenant('contacts')],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }
}
