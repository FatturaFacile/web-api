<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\IndustrialEam\Models\EamWorkOrder;
use Modules\IndustrialEam\Models\EamWorkOrderPart;

/**
 * @mixin EamWorkOrder
 */
final class WorkOrderResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'work_order_number' => $this->work_order_number,
            'asset_id' => (string) $this->asset_id,
            'asset' => $this->asset === null ? null : [
                'id' => (string) $this->asset->id,
                'asset_code' => $this->asset->asset_code,
                'name' => $this->asset->name,
                'status' => $this->asset->status->value,
                'criticality_class' => $this->asset->criticality_class->value,
                'work_center_id' => $this->asset->work_center_id,
            ],
            'plan_id' => $this->plan_id,
            'plan_title' => $this->plan_id !== null ? $this->plan->title : null,
            'plan_tasks' => $this->plan_id !== null ? ($this->plan->checklist_tasks_json ?? []) : [],
            'maintenance_type' => $this->maintenance_type->value,
            'priority' => $this->priority->value,
            'status' => $this->status->value,
            'failure_code_iso14224' => $this->failure_code_iso14224,
            'failure_description' => $this->failure_description,
            'root_cause_analysis' => $this->root_cause_analysis,
            'resolution_notes' => $this->resolution_notes,
            'reported_by_operator_id' => $this->reported_by_operator_id,
            'assigned_technician_id' => $this->assigned_technician_id,
            'assigned_technician_name' => $this->getAttribute('assigned_technician_name'),
            'external_vendor_id' => $this->external_vendor_id,
            'external_vendor_name' => $this->getAttribute('external_vendor_name'),
            'external_vendor_cost' => $this->external_vendor_cost,
            'internal_labor_hours' => $this->internal_labor_hours,
            'internal_labor_cost' => $this->internal_labor_cost,
            'spare_parts_total_cost' => $this->spare_parts_total_cost,
            'total_cost' => $this->totalCost(),
            'machine_stopped_at' => $this->machine_stopped_at?->toIso8601String(),
            'machine_restarted_at' => $this->machine_restarted_at?->toIso8601String(),
            'actual_downtime_minutes' => $this->actual_downtime_minutes,
            'running_downtime_minutes' => (int) ($this->getAttribute('running_downtime_minutes') ?? 0),
            'requires_loto' => $this->requires_loto,
            'loto_steps' => $this->loto_instructions_json['steps'] ?? [],
            'loto_template_code' => $this->loto_instructions_json['template_code'] ?? null,
            'safety_permit_signed' => $this->safety_permit_signed,
            'loto_checklist_completed' => $this->loto_checklist_completed_json,
            'operator_signature_hash' => $this->operator_signature_hash,
            'technician_signature_hash' => $this->technician_signature_hash,
            'reported_via' => $this->reported_via,
            'scheduled_for' => $this->scheduled_for?->toIso8601String(),
            'started_at' => $this->started_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'verified_at' => $this->verified_at?->toIso8601String(),
            'spare_parts' => $this->parts->map(static fn (EamWorkOrderPart $part): array => [
                'id' => (string) $part->id,
                'warehouse_item_id' => (string) $part->warehouse_item_id,
                'warehouse_id' => $part->warehouse_id,
                'name' => $part->getAttribute('name'),
                'sku' => $part->getAttribute('sku'),
                'reserved_qty' => $part->reserved_qty,
                'consumed_qty' => $part->consumed_qty,
                'unit_cost' => $part->unit_cost,
            ])->values()->all(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
