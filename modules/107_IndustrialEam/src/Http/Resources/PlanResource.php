<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialEam\Models\EamPreventivePlan;

/**
 * @mixin EamPreventivePlan
 */
final class PlanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $loto = $this->safety_lockout_procedure_loto ?? [];

        return [
            'id' => (string) $this->id,
            'asset_id' => (string) $this->asset_id,
            'asset_code' => $this->asset?->asset_code,
            'asset_name' => $this->asset?->name,
            'plan_code' => $this->plan_code,
            'title' => $this->title,
            'description' => $this->description,
            'trigger_type' => $this->trigger_type->value,
            'calendar_interval_days' => $this->calendar_interval_days,
            'hours_interval' => $this->hours_interval,
            'strokes_interval' => $this->strokes_interval,
            'iot_metric_key' => $this->iot_metric_key,
            'iot_threshold_value' => $this->iot_threshold_value,
            'last_triggered_at' => $this->last_triggered_at?->toIso8601String(),
            'last_triggered_hours' => $this->last_triggered_hours,
            'last_triggered_strokes' => $this->last_triggered_strokes,
            'next_due_date' => $this->next_due_date?->toDateString(),
            'next_due_hours' => $this->next_due_hours,
            'next_due_strokes' => $this->next_due_strokes,
            'checklist_tasks' => $this->checklist_tasks_json ?? [],
            'required_spare_parts_kit' => $this->getAttribute('kit_view') ?? [],
            'estimated_downtime_minutes' => $this->estimated_downtime_minutes,
            'requires_loto' => $this->requires_loto,
            'safety_lockout_procedure_loto' => [
                'template_code' => $loto['template_code'] ?? null,
                'steps' => $loto['steps'] ?? [],
                'notes' => $loto['notes'] ?? null,
            ],
            'is_active' => $this->is_active,
            'is_overdue' => (bool) ($this->getAttribute('overdue') ?? false),
        ];
    }
}
