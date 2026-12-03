<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Models\CmmsWorkOrder;

/**
 * @mixin CmmsWorkOrder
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
            'number' => $this->number,
            'type' => $this->type->value,
            'status' => $this->status->value,
            'priority' => $this->priority->value,
            'asset_id' => $this->asset_id,
            'asset' => $this->whenLoaded('asset', fn (): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null),
            'plan_id' => $this->plan_id,
            'title' => $this->title,
            'description' => $this->description,
            'failure_mode' => $this->failure_mode,
            'symptom' => $this->symptom,
            'root_cause' => $this->root_cause,
            'resolution_notes' => $this->resolution_notes,
            'waiting_reason' => $this->waiting_reason,
            'failed_at' => $this->failed_at?->toIso8601String(),
            'scheduled_for' => $this->scheduled_for?->toIso8601String(),
            'due_date' => $this->due_date?->toDateString(),
            'started_at' => $this->started_at?->toIso8601String(),
            'completed_at' => $this->completed_at?->toIso8601String(),
            'restored_at' => $this->restored_at?->toIso8601String(),
            'closed_at' => $this->closed_at?->toIso8601String(),
            'downtime_minutes' => $this->downtime_minutes,
            'labor_minutes' => $this->labor_minutes,
            'labor_cost' => $this->labor_cost,
            'parts_cost' => $this->parts_cost,
            'total_cost' => $this->total_cost,
            'assigned_to_user_id' => $this->assigned_to_user_id,
            'technician_id' => $this->technician_id,
            'requested_by' => $this->requested_by,
            'allowed_transitions' => array_map(static fn (WorkOrderStatus $status): string => $status->value, $this->status->next()),
            'tasks' => $this->whenLoaded('tasks', fn (): array => $this->tasks->map(static fn ($task): array => [
                'id' => $task->id,
                'sequence' => $task->sequence,
                'title' => $task->title,
                'description' => $task->description,
                'task_type' => $task->task_type->value,
                'unit' => $task->unit,
                'min_value' => $task->min_value,
                'max_value' => $task->max_value,
                'is_required' => $task->is_required,
                'result_boolean' => $task->result_boolean,
                'result_value' => $task->result_value,
                'result_text' => $task->result_text,
                'is_ok' => $task->is_ok,
                'notes' => $task->notes,
                'completed_at' => $task->completed_at?->toIso8601String(),
            ])->values()->all()),
            'time_logs' => $this->whenLoaded('timeLogs', fn (): array => $this->timeLogs->map(static fn ($log): array => [
                'id' => $log->id,
                'user_id' => $log->user_id,
                'started_at' => $log->started_at->toIso8601String(),
                'ended_at' => $log->ended_at?->toIso8601String(),
                'minutes' => $log->minutes,
                'notes' => $log->notes,
            ])->values()->all()),
            'parts' => $this->whenLoaded('parts', fn (): array => $this->parts->map(static fn ($part): array => [
                'id' => $part->id,
                'product_id' => $part->product_id,
                'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null,
                'warehouse_id' => $part->warehouse_id,
                'quantity_planned' => $part->quantity_planned,
                'quantity_consumed' => $part->quantity_consumed,
                'unit_cost' => $part->unit_cost,
                'consumed_at' => $part->consumed_at?->toIso8601String(),
            ])->values()->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
