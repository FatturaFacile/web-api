<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Fleet\Fiscal\Enums\AcquisitionType;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\PowertrainType;
use Modules\Fleet\Fiscal\Enums\UsageClassification;
use Modules\Fleet\Models\FleetVehicle;

/**
 * A company vehicle.
 */
final class VehicleRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return $this->forMethod([
            'license_plate' => ['required', 'string', 'max:20'],
            'vin' => ['nullable', 'string', 'max:32'],
            'make' => ['required', 'string', 'max:80'],
            'model' => ['required', 'string', 'max:80'],
            'model_year' => ['nullable', 'integer', 'min:1950', 'max:2100'],
            'vehicle_type' => ['sometimes', Rule::in(FleetVehicle::Types)],
            'fuel_type' => ['sometimes', Rule::in(FleetVehicle::FuelTypes)],
            'status' => ['sometimes', Rule::in(FleetVehicle::Statuses)],
            'odometer_km' => ['sometimes', 'integer', 'min:0', 'max:9999999'],
            'ownership' => ['sometimes', Rule::in(FleetVehicle::Ownerships)],
            'acquired_on' => ['nullable', 'date_format:Y-m-d'],
            'contract_ends_on' => array_filter(['nullable', 'date_format:Y-m-d', $this->filled('acquired_on') ? 'after_or_equal:acquired_on' : null]),
            'purchase_value' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'currency' => ['sometimes', 'string', 'size:3'],
            'asset_id' => ['nullable', 'uuid'],
            'legal_entity_id' => ['nullable', 'uuid'],
            'fiscal_jurisdiction' => ['sometimes', Rule::in(FiscalJurisdiction::values())],
            'registration_date' => ['nullable', 'date_format:Y-m-d'],
            'powertrain_type' => ['sometimes', Rule::in(PowertrainType::values())],
            'co2_emissions_g_per_km' => ['nullable', 'integer', 'min:0', 'max:1000'],
            'aci_annual_tariff_per_km' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'acquisition_type' => ['sometimes', Rule::in(AcquisitionType::values())],
            'purchase_or_catalog_price_gross' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'purchase_price_net_vat' => ['nullable', 'numeric', 'min:0', 'max:9999999999'],
            'contract_start_date' => ['nullable', 'date_format:Y-m-d'],
            'contract_start_odometer_km' => ['nullable', 'integer', 'min:0', 'max:9999999'],
            'contract_mileage_limit_km' => ['nullable', 'integer', 'min:0', 'max:9999999'],
            'cost_center_id' => ['nullable', 'uuid'],
            'usage_classification' => ['sometimes', Rule::in(UsageClassification::values())],
            'employee_monthly_withholding_gross' => ['sometimes', 'numeric', 'min:0', 'max:9999999999'],
            'notes' => ['nullable', 'string', 'max:2000'],
        ]);
    }
}
