<?php

declare(strict_types=1);

namespace Modules\Cmms\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Cmms\Models\CmmsMaintenancePlan;

/**
 * @mixin CmmsMaintenancePlan
 */
final class PlanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'description' => $this->description,
            'asset_id' => $this->asset_id,
            'asset' => $this->whenLoaded('asset', fn (): array => ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name]),
            'trigger_type' => $this->trigger_type->value,
            'time_interval' => $this->time_interval,
            'time_unit' => $this->time_unit?->value,
            'usage_interval' => $this->usage_interval,
            'advance_notice_days' => $this->advance_notice_days,
            'tolerance_days' => $this->tolerance_days,
            'estimated_duration_minutes' => $this->estimated_duration_minutes,
            'required_skills' => $this->required_skills ?? [],
            'safety_instructions' => $this->safety_instructions,
            'loto_procedure' => $this->loto_procedure,
            'priority' => $this->priority->value,
            'is_active' => $this->is_active,
            'next_due_date' => $this->next_due_date?->toDateString(),
            'next_due_reading' => $this->next_due_reading,
            'last_completed_at' => $this->last_completed_at?->toIso8601String(),
            'last_completed_reading' => $this->last_completed_reading,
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
            ])->values()->all()),
            'parts' => $this->whenLoaded('parts', fn (): array => $this->parts->map(static fn ($part): array => [
                'id' => $part->id,
                'product_id' => $part->product_id,
                'quantity' => $part->quantity,
                'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null,
            ])->values()->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
