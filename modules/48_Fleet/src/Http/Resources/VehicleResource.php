<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Services\LeaseCapService;

/**
 * A company vehicle with its current driver when the assignment is loaded.
 *
 * @mixin FleetVehicle
 */
final class VehicleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'license_plate' => $this->license_plate,
            'vin' => $this->vin,
            'make' => $this->make,
            'model' => $this->model,
            'model_year' => $this->model_year,
            'vehicle_type' => $this->vehicle_type,
            'fuel_type' => $this->fuel_type,
            'status' => $this->status,
            'initial_odometer_km' => $this->initial_odometer_km,
            'odometer_km' => $this->odometer_km,
            'ownership' => $this->ownership,
            'acquired_on' => $this->acquired_on?->toDateString(),
            'contract_ends_on' => $this->contract_ends_on?->toDateString(),
            'purchase_value' => $this->purchase_value,
            'currency' => $this->currency,
            'asset_id' => $this->asset_id,
            'notes' => $this->notes,
            'current_odometer_km' => $this->odometer_km,
            'legal_entity_id' => $this->legal_entity_id,
            'fiscal_jurisdiction' => $this->fiscal_jurisdiction,
            'registration_date' => $this->registration_date?->toDateString(),
            'assignment_date' => $this->assignment_date?->toDateString(),
            'powertrain_type' => $this->powertrain_type,
            'co2_emissions_g_per_km' => $this->co2_emissions_g_per_km,
            'aci_annual_tariff_per_km' => $this->aci_annual_tariff_per_km,
            'acquisition_type' => $this->acquisition_type,
            'purchase_or_catalog_price_gross' => $this->purchase_or_catalog_price_gross,
            'purchase_price_net_vat' => $this->purchase_price_net_vat,
            'contract_start_date' => $this->contract_start_date?->toDateString(),
            'contract_start_odometer_km' => $this->contract_start_odometer_km,
            'contract_mileage_limit_km' => $this->contract_mileage_limit_km,
            'usage_classification' => $this->usage_classification,
            'employee_monthly_withholding_gross' => $this->employee_monthly_withholding_gross,
            'cost_center_id' => $this->cost_center_id,
            'assigned_employee_id' => $this->whenLoaded('openAssignment', fn (): ?string => $this->openAssignment?->employee_id),
            'lease_cap' => $this->when($this->contract_mileage_limit_km !== null, fn (): ?array => app(LeaseCapService::class)->projection($this->resource)),
            'current_assignment' => $this->whenLoaded('openAssignment', fn (): ?AssignmentResource => $this->openAssignment !== null ? new AssignmentResource($this->openAssignment) : null),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
