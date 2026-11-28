<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SolarOm\Models\WorkOrder;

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
            'plant_id' => $this->plant_id,
            'code' => $this->code,
            'work_order_type' => $this->work_order_type,
            'priority' => $this->priority,
            'status' => $this->status,
            'title' => $this->title,
            'description' => $this->description,
            'defect_id' => $this->defect_id,
            'module_id' => $this->module_id,
            'string_id' => $this->string_id,
            'due_date' => $this->due_date?->toDateString(),
            'assigned_to' => $this->assigned_to,
            'completed_at' => $this->completed_at?->toIso8601String(),
        ];
    }
}
