<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\WorkshopTireShop\Models\Vehicle;

/**
 * @mixin Vehicle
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
            'customer_id' => $this->customer_id,
            'customer_name' => $this->whenLoaded('customer', fn (): string => $this->customer === null ? '' : trim((string) ($this->customer->company_name ?: $this->customer->first_name.' '.$this->customer->last_name))),
            'license_plate' => $this->license_plate,
            'vin_number' => $this->vin_number,
            'swiss_type_approval_code' => $this->swiss_type_approval_code,
            'country_code' => $this->country_code->value,
            'vehicle_class' => $this->vehicle_class->value,
            'make' => $this->make,
            'model' => $this->model,
            'version' => $this->version,
            'engine_code' => $this->engine_code,
            'fuel_type' => $this->fuel_type,
            'kw_power' => $this->kw_power,
            'first_registration_date' => $this->first_registration_date?->toDateString(),
            'current_mileage_km' => $this->current_mileage_km,
            'next_inspection_due_date' => $this->next_inspection_due_date?->toDateString(),
            'next_inspection_rule' => $this->next_inspection_rule,
            'approved_tire_sizes' => $this->approved_tire_sizes_json ?? [],
            'digital_service_book_notes' => $this->digital_service_book_notes,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
