<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\WorkshopTireShop\Models\ServiceHistoryEntry;

/**
 * @mixin ServiceHistoryEntry
 */
final class ServiceHistoryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'vehicle_id' => $this->vehicle_id,
            'entry_date' => $this->entry_date->toDateString(),
            'mileage_km' => $this->mileage_km,
            'entry_type' => $this->entry_type->value,
            'work_order_id' => $this->work_order_id,
            'parts' => $this->parts_json ?? [],
            'batch_lots' => $this->batch_lots_json ?? [],
            'technician_notes' => $this->technician_notes,
            'next_deadlines' => $this->next_deadlines_json ?? [],
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
