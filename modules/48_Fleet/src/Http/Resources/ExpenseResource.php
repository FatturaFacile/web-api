<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Models\FleetExpenseLog;

/**
 * An expense of a vehicle with its VAT and direct tax split and its carbon footprint booking.
 *
 * @mixin FleetExpenseLog
 */
final class ExpenseResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'vehicle_id' => $this->vehicle_id,
            'vehicle' => $this->whenLoaded('vehicle', fn (): array => ['id' => $this->vehicle->id, 'license_plate' => $this->vehicle->license_plate, 'make' => $this->vehicle->make, 'model' => $this->vehicle->model]),
            'transaction_date' => $this->transaction_date->toDateString(),
            'expense_category' => $this->expense_category,
            'fuel_type' => $this->fuel_type,
            'fuel_liters_or_kwh' => $this->fuel_liters_or_kwh,
            'odometer_km' => $this->odometer_km,
            'distance_km' => $this->distance_km,
            'net_amount' => $this->net_amount,
            'vat_amount' => $this->vat_amount,
            'gross_amount' => $this->gross_amount,
            'currency' => $this->currency,
            'fiscal_jurisdiction' => $this->fiscal_jurisdiction,
            'usage_classification' => $this->usage_classification,
            'deductible_vat_percent' => $this->deductible_vat_percent,
            'deductible_vat_amount' => FleetDecimal::round(FleetDecimal::sub((string) $this->vat_amount, (string) $this->non_deductible_vat_amount)),
            'non_deductible_vat_amount' => $this->non_deductible_vat_amount,
            'deductible_cost_percent' => $this->deductible_cost_percent,
            'deductible_cost_amount' => $this->deductible_cost_amount,
            'vendor_invoice_id' => $this->vendor_invoice_id,
            'vendor' => $this->vendor,
            'external_reference' => $this->external_reference,
            'source' => $this->source,
            'import_batch_id' => $this->import_batch_id,
            'esg_status' => $this->esg_status,
            'esg_activity_id' => $this->esg_activity_id,
            'esg_co2e_kg' => $this->esg_co2e_kg,
            'notes' => $this->notes,
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
