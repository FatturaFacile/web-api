<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * @mixin WorkOrder
 */
final class WorkOrderResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'order_number' => $this->order_number,
            'vehicle_id' => $this->vehicle_id,
            'license_plate' => $this->whenLoaded('vehicle', fn (): ?string => $this->vehicle?->license_plate),
            'customer_id' => $this->customer_id,
            'customer_name' => $this->whenLoaded('customer', fn (): string => $this->customer === null ? '' : trim((string) ($this->customer->company_name ?: $this->customer->first_name.' '.$this->customer->last_name))),
            'bay_id' => $this->bay_id,
            'service_kind' => $this->service_kind->value,
            'scheduled_start' => $this->scheduled_start?->toIso8601String(),
            'scheduled_end' => $this->scheduled_end?->toIso8601String(),
            'intake_mileage_km' => $this->intake_mileage_km,
            'fuel_level_percentage' => $this->fuel_level_percentage,
            'walkaround_damage' => $this->walkaround_damage_json ?? [],
            'courtesy_car_vehicle_id' => $this->courtesy_car_vehicle_id,
            'technician_time_logs' => $this->technician_time_logs_json ?? [],
            'linked_tire_deposit_id' => $this->linked_tire_deposit_id,
            'status' => $this->status->value,
            'allowed_transitions' => array_map(static fn ($status): string => $status->value, $this->status->allowedTransitions()),
            'country_code' => $this->country_code,
            'currency' => $this->currency,
            'invoice_id' => $this->invoice_id,
            'invoice_number' => $this->invoice_number,
            'invoiced_at' => $this->invoiced_at?->toIso8601String(),
            'notes' => $this->notes,
            'labor_lines' => $this->whenLoaded('laborLines', fn (): array => $this->laborLines->map(static fn ($line): array => [
                'id' => $line->id, 'labor_guide_code' => $line->labor_guide_code, 'description' => $line->description, 'hours' => (float) $line->hours,
                'hourly_rate' => (float) $line->hourly_rate, 'vat_rate' => (float) $line->vat_rate, 'technician_user_id' => $line->technician_user_id,
            ])->all()),
            'part_lines' => $this->whenLoaded('partLines', fn (): array => $this->partLines->map(static fn ($line): array => [
                'id' => $line->id, 'product_id' => $line->product_id, 'sku' => $line->sku, 'description' => $line->description, 'quantity' => (float) $line->quantity,
                'unit_price' => (float) $line->unit_price, 'vat_rate' => (float) $line->vat_rate, 'is_tire' => $line->is_tire, 'is_new_tire' => $line->is_new_tire,
                'tire_weight_kg' => $line->tire_weight_kg === null ? null : (float) $line->tire_weight_kg, 'tire_category' => $line->tire_category?->value,
                'batch_lot' => $line->batch_lot, 'stock_reserved' => $line->stock_reservation_ref !== null, 'stock_issued' => $line->stock_movement_ref !== null,
            ])->all()),
        ];
    }
}
