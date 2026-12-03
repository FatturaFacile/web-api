<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialEam\Models\EamInspectionSchedule;

/**
 * @mixin EamInspectionSchedule
 */
final class ScheduleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'asset_id' => (string) $this->asset_id,
            'asset_code' => $this->asset?->asset_code,
            'asset_name' => $this->asset?->name,
            'jurisdiction' => $this->jurisdiction->value,
            'inspection_type' => $this->inspection_type,
            'regulation_reference' => $this->regulation_reference,
            'inspecting_body' => $this->inspecting_body,
            'interval_months' => $this->interval_months,
            'last_inspected_on' => $this->last_inspected_on?->toDateString(),
            'next_due_on' => $this->next_due_on?->toDateString(),
            'days_to_due' => $this->getAttribute('days_to_due'),
            'status' => $this->getAttribute('due_status') ?? 'ok',
            'findings' => $this->getAttribute('findings') ?? [],
            'is_active' => $this->is_active,
        ];
    }
}
