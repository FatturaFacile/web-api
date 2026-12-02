<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Http\Resources;

use Illuminate\Http\Request;
use Modules\AssetManagement\Models\WorkOrderPart;
use Modules\QualityMaintenance\Models\WorkOrderTask;
use Modules\QualityMaintenance\Services\Views\WorkOrderView;

/**
 * @mixin WorkOrderView
 */
final class WorkOrderResource extends QmcResource
{
    private const array TypeToKind = [
        'preventive' => 'preventive', 'predictive' => 'predictive', 'condition_based' => 'predictive', 'corrective' => 'corrective', 'emergency' => 'breakdown', 'calibration' => 'calibration', 'upgrade' => 'preventive',
    ];

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $workOrder = $this->workOrder;
        $detail = $this->detail;
        $open = in_array($workOrder->status, ['scheduled', 'pending_approval', 'in_progress'], true);

        return [
            'id' => $workOrder->id,
            'work_order_number' => $workOrder->work_order_number,
            'kind' => $detail->kind ?? (self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'),
            'status' => $this->effectiveStatus,
            'base_status' => $workOrder->status,
            'maintenance_type' => $workOrder->maintenance_type,
            'priority' => $workOrder->priority,
            'title' => $detail?->title,
            'asset_id' => $workOrder->asset_id,
            'asset' => $this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name],
            'plan_id' => $workOrder->plan_id,
            'scheduled_date' => $this->day($workOrder->scheduled_date),
            'is_overdue' => $open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast(),
            'started_at' => $this->stamp($workOrder->started_at),
            'completed_at' => $this->stamp($workOrder->completed_at),
            'assigned_technician_id' => $workOrder->assigned_technician_id,
            'technicians' => $this->technicians,
            'problem_description' => $workOrder->problem_description,
            'resolution_notes' => $workOrder->resolution_notes,
            'failure_code' => $detail?->failure_code,
            'symptom' => $detail?->symptom,
            'cause' => $detail?->cause,
            'remedy' => $detail?->remedy,
            'ncr_id' => $detail?->ncr_id,
            'condition_rule_id' => $detail?->condition_rule_id,
            'stops_asset' => (bool) $detail?->stops_asset,
            'waiting_parts_since' => $this->stamp($detail?->waiting_parts_since),
            'verified_by' => $detail?->verified_by,
            'verified_at' => $this->stamp($detail?->verified_at),
            'is_locked' => (bool) $workOrder->is_locked,
            'downtime_hours' => $this->dec($workOrder->downtime_hours),
            'manual_downtime_minutes' => (int) ($detail->manual_downtime_minutes ?? 0),
            'estimated_cost' => $this->dec($workOrder->estimated_cost),
            'labor_cost' => $this->dec($workOrder->labor_cost),
            'parts_cost' => $this->dec($workOrder->parts_cost),
            'external_service_cost' => $this->dec($workOrder->external_service_cost),
            'total_cost' => $this->dec($workOrder->total_cost),
            'tasks_total' => $this->tasks->count(),
            'tasks_done' => $this->tasks->where('is_done', true)->count(),
            'required_tasks_pending' => $this->tasks->where('is_required', true)->where('is_done', false)->count(),
            'tasks' => $this->when($this->full, fn (): array => $this->tasks->map(fn (WorkOrderTask $task): array => [
                'id' => $task->id,
                'title' => $task->title,
                'is_required' => $task->is_required,
                'is_done' => $task->is_done,
                'done_by' => $task->done_by,
                'done_at' => $this->stamp($task->done_at),
                'notes' => $task->notes,
                'sort_order' => $task->sort_order,
            ])->values()->all()),
            'parts' => $this->when($this->full, fn (): array => $this->parts->map(fn (WorkOrderPart $part): array => [
                'id' => $part->id,
                'product_id' => $part->product_id,
                'product_name' => $part->getAttribute('product_name'),
                'warehouse_id' => $part->warehouse_id,
                'quantity' => $this->dec($part->quantity),
                'unit_cost' => $this->dec($part->unit_cost),
                'total_cost' => $this->dec($part->total_cost),
                'consumed_at' => $this->stamp($part->consumed_at),
            ])->values()->all()),
        ];
    }
}
