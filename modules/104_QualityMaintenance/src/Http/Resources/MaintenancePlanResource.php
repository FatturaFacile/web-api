<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\QualityMaintenance\Services\Views\MaintenancePlanView;

/**
 * @mixin MaintenancePlanView
 */
final class MaintenancePlanResource extends QmcResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $plan = $this->plan;
        $extension = $this->extension;
        $today = now()->startOfDay();
        $timeDue = in_array($plan->trigger_type, ['time', 'time_or_meter'], true) && $plan->next_due_date !== null && $plan->next_due_date->copy()->subDays((int) $plan->lead_time_days)->startOfDay()->lte($today);
        $meterDue = in_array($plan->trigger_type, ['meter', 'time_or_meter'], true) && $plan->next_due_meter !== null && $this->currentMeter !== null && (float) $this->currentMeter >= (float) $plan->next_due_meter;

        return [
            'id' => $plan->id,
            'plan_code' => $plan->plan_code,
            'name' => $plan->name,
            'asset_id' => $plan->asset_id,
            'asset_code' => $this->asset?->asset_number,
            'asset_name' => $this->asset?->name,
            'maintenance_type' => $plan->maintenance_type,
            'strategy' => $extension->strategy ?? ($plan->maintenance_type === 'predictive' ? 'predictive' : 'preventive'),
            'trigger_type' => $plan->trigger_type,
            'recurrence_unit' => $extension->recurrence_unit ?? 'custom',
            'recurrence_interval' => $extension->recurrence_interval ?? max(1, (int) $plan->frequency_days),
            'frequency_days' => $plan->frequency_days,
            'lead_time_days' => (int) $plan->lead_time_days,
            'meter_code' => $plan->meter_code,
            'meter_interval_units' => $this->dec($plan->meter_interval_units),
            'last_meter_reading' => $this->dec($plan->last_meter_reading),
            'next_due_meter' => $this->dec($plan->next_due_meter),
            'current_meter' => $this->dec($this->currentMeter),
            'last_executed_date' => $this->day($plan->last_executed_date),
            'next_due_date' => $this->day($plan->next_due_date),
            'days_to_due' => $plan->next_due_date === null ? null : (int) $today->diffInDays($plan->next_due_date->copy()->startOfDay(), false),
            'is_due' => $timeDue || $meterDue,
            'due_reason' => $timeDue ? 'time' : ($meterDue ? 'meter' : null),
            'has_open_work_order' => $this->hasOpenWorkOrder,
            'estimated_duration_hours' => $this->dec($plan->estimated_duration_hours),
            'estimated_cost' => $this->dec($plan->estimated_cost),
            'is_active' => $plan->is_active,
            'checklist' => collect($plan->checklist ?? [])->sortBy('sort')->values()->all(),
            'safety_instructions' => $extension?->safety_instructions,
            'loto_required' => (bool) $extension?->loto_required,
            'required_skills' => $extension->required_skills ?? [],
        ];
    }
}
