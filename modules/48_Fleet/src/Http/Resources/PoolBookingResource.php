<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Fleet\Models\FleetPoolBooking;

/**
 * A booking of a pool vehicle.
 *
 * @mixin FleetPoolBooking
 */
final class PoolBookingResource extends JsonResource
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
            'employee_id' => $this->employee_id,
            'employee' => $this->whenLoaded('employee', fn (): ?array => $this->employee !== null ? ['id' => $this->employee->id, 'full_name' => $this->employee->full_name] : null),
            'start_datetime' => $this->start_datetime->toIso8601String(),
            'end_datetime' => $this->end_datetime->toIso8601String(),
            'start_odometer_km' => $this->start_odometer_km,
            'end_odometer_km' => $this->end_odometer_km,
            'distance_km' => $this->start_odometer_km !== null && $this->end_odometer_km !== null ? $this->end_odometer_km - $this->start_odometer_km : null,
            'purpose' => $this->purpose,
            'damage_check_notes' => $this->damage_check_notes,
            'status' => $this->status,
            'started_at' => $this->started_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
