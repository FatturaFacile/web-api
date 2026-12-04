<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Http\Resources;

use App\Support\Adr\AdrAssessment;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DockScheduling\Models\DockAppointment;

/**
 * @mixin DockAppointment
 */
final class DockAppointmentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $movement = $this->relationLoaded('yardMovement') ? $this->yardMovement : null;

        return [
            'id' => $this->id,
            'booking_reference' => $this->booking_reference,
            'loading_dock_id' => $this->loading_dock_id,
            'dock' => $this->dock === null ? null : ['id' => $this->dock->id, 'code' => $this->dock->code, 'name' => $this->dock->name],
            'warehouse_id' => $this->warehouse_id,
            'direction' => $this->direction,
            'appointment_date' => $this->appointment_date?->toDateString(),
            'scheduled_start_at' => $this->scheduled_start_at?->toIso8601String(),
            'scheduled_end_at' => $this->scheduled_end_at?->toIso8601String(),
            'calculated_duration_minutes' => (int) $this->calculated_duration_minutes,
            'reference_type' => $this->reference_type,
            'reference_id' => $this->reference_id,
            'reference_number' => $this->reference_number,
            'pallet_count' => (int) $this->pallet_count,
            'parcel_count' => (int) $this->parcel_count,
            'cargo_notes' => $this->cargo_notes,
            'requires_cold_chain' => (bool) $this->requires_cold_chain,
            'special_equipment_needed' => array_values((array) ($this->special_equipment_needed ?? [])),
            'adr_items' => (array) ($this->adr_items ?? []),
            'adr' => [...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()],
            'carrier_company_name' => $this->carrier_company_name,
            'tractor_plate' => $this->tractor_plate,
            'trailer_plate' => $this->trailer_plate,
            'driver_name' => $this->driver_name,
            'driver_phone' => $this->driver_phone,
            'driver_email' => $this->driver_email,
            'driver_language' => $this->driver_language,
            'status' => $this->status,
            'token_expires_at' => $this->token_expires_at?->toIso8601String(),
            'qr_access_code' => $this->qr_access_code,
            'yard' => $movement === null ? null : [
                'assigned_waiting_bay' => $movement->assigned_waiting_bay,
                'assigned_dock_id' => $movement->assigned_dock_id,
                'gate_check_in_at' => $movement->gate_check_in_at?->toIso8601String(),
                'called_to_dock_at' => $movement->called_to_dock_at?->toIso8601String(),
                'dock_arrived_at' => $movement->dock_arrived_at?->toIso8601String(),
                'gate_exit_at' => $movement->gate_exit_at?->toIso8601String(),
            ],
        ];
    }
}
