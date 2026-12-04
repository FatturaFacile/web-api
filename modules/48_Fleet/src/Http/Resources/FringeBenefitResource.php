<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Fleet\Models\FleetFringeBenefitResult;

/**
 * The fringe benefit of a vehicle assignment for a month and what payroll did with it.
 *
 * @mixin FleetFringeBenefitResult
 */
final class FringeBenefitResource extends JsonResource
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
            'assignment_id' => $this->assignment_id,
            'employee_id' => $this->employee_id,
            'employee' => $this->whenLoaded('employee', fn (): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null),
            'legal_entity_id' => $this->legal_entity_id,
            'period' => $this->period,
            'jurisdiction' => $this->jurisdiction,
            'currency' => $this->currency,
            'regime' => $this->regime,
            'assigned_days' => $this->assigned_days,
            'days_in_month' => $this->days_in_month,
            'base_amount' => $this->base_amount,
            'percentage' => $this->percentage,
            'gross_benefit' => $this->gross_benefit,
            'employee_withholding' => $this->employee_withholding,
            'net_benefit' => $this->net_benefit,
            'vat_private_share' => $this->vat_private_share,
            'details' => $this->details,
            'payroll_status' => $this->payroll_status,
            'payroll_message' => $this->payroll_message,
            'payroll_synced_at' => $this->payroll_synced_at?->toIso8601String(),
            'swiss_vat_adjustment_id' => $this->swiss_vat_adjustment_id,
            'calculated_at' => $this->calculated_at->toIso8601String(),
        ];
    }
}
