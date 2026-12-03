<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\Cmms\Domain\Enums\TriggerType;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Domain\Exceptions\CmmsRuleViolation;
use Modules\Cmms\Domain\Services\PlanScheduler;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsMaintenancePlan;
use Modules\Cmms\Models\CmmsMeterReading;
use Modules\Cmms\Models\CmmsPlanPart;
use Modules\Cmms\Models\CmmsPlanTask;
use Modules\Cmms\Models\CmmsWorkOrder;

/**
 * Preventive maintenance plans: calendar (every N days / weeks / months / years), usage (every N meter units) or hybrid (whichever comes first) triggers with
 * the checklist and the spare parts of the job. The plan keeps an anchor (date and meter reading of the last completion, or of its start) from which the next
 * due date and due reading are derived.
 */
final class PlanService
{
    public function __construct(private readonly PlanScheduler $scheduler) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CmmsMaintenancePlan>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return CmmsMaintenancePlan::query()
            ->with(['asset:id,code,name'])
            ->when(isset($filters['asset_id']), static fn (Builder $query) => $query->where('asset_id', $filters['asset_id']))
            ->when(isset($filters['trigger_type']), static fn (Builder $query) => $query->where('trigger_type', $filters['trigger_type']))
            ->when(isset($filters['is_active']), static fn (Builder $query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(isset($filters['search']) && $filters['search'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(code) LIKE ?', [$term])->orWhereRaw('LOWER(name) LIKE ?', [$term]));
            })
            ->orderBy('code')
            ->paginate($perPage);
    }

    public function find(string $id): CmmsMaintenancePlan
    {
        return CmmsMaintenancePlan::query()->with(['asset:id,code,name', 'tasks', 'parts.product:id,sku,name'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CmmsMaintenancePlan
    {
        $this->assertTrigger($data);

        return DB::transaction(function () use ($data, $userId): CmmsMaintenancePlan {
            $asset = CmmsAsset::query()->findOrFail($data['asset_id']);
            $tasks = $data['tasks'] ?? [];
            $parts = $data['parts'] ?? [];
            $start = isset($data['start_date']) ? CarbonImmutable::parse((string) $data['start_date']) : CarbonImmutable::today();
            unset($data['tasks'], $data['parts'], $data['start_date']);

            $plan = CmmsMaintenancePlan::query()->create($data + [
                'anchor_date' => $start->toDateString(),
                'anchor_reading' => $asset->current_reading,
                'created_by' => $userId,
            ]);

            $this->syncChildren($plan, $tasks, $parts);
            $this->recompute($plan);

            return $this->find((string) $plan->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): CmmsMaintenancePlan
    {
        return DB::transaction(function () use ($id, $data): CmmsMaintenancePlan {
            $plan = CmmsMaintenancePlan::query()->findOrFail($id);
            $tasks = array_key_exists('tasks', $data) ? ($data['tasks'] ?? []) : null;
            $parts = array_key_exists('parts', $data) ? ($data['parts'] ?? []) : null;
            $restart = isset($data['start_date']) ? CarbonImmutable::parse((string) $data['start_date']) : null;
            unset($data['tasks'], $data['parts'], $data['start_date'], $data['asset_id']);

            $merged = $data + $plan->only(['trigger_type', 'time_interval', 'time_unit', 'usage_interval']);
            $merged['trigger_type'] = $merged['trigger_type'] instanceof TriggerType ? $merged['trigger_type']->value : $merged['trigger_type'];
            $merged['time_unit'] = is_object($merged['time_unit']) ? $merged['time_unit']->value : $merged['time_unit'];
            $this->assertTrigger($merged);

            if ($restart !== null) {
                $data['anchor_date'] = $restart->toDateString();
                $data['anchor_reading'] = CmmsAsset::query()->whereKey($plan->asset_id)->value('current_reading');
            }

            $plan->update($data);
            $this->syncChildren($plan, $tasks, $parts);
            $this->recompute($plan->refresh());

            return $this->find($id);
        });
    }

    public function delete(string $id): void
    {
        $plan = CmmsMaintenancePlan::query()->findOrFail($id);

        if (CmmsWorkOrder::query()->where('plan_id', $plan->id)->whereIn('status', WorkOrderStatus::openValues())->exists()) {
            throw CmmsRuleViolation::because('PLAN_HAS_OPEN_WORK_ORDER');
        }

        $plan->delete();
    }

    /** Next due date / reading from the anchor of the plan. */
    public function recompute(CmmsMaintenancePlan $plan): void
    {
        $date = null;
        $reading = null;

        if ($plan->trigger_type !== TriggerType::Usage && $plan->time_interval !== null && $plan->time_unit !== null) {
            $anchor = $plan->anchor_date !== null ? CarbonImmutable::parse($plan->anchor_date) : CarbonImmutable::today();
            $date = $this->scheduler->nextDueDate($anchor, (int) $plan->time_interval, $plan->time_unit)->toDateString();
        }

        if ($plan->trigger_type !== TriggerType::Time && $plan->usage_interval !== null) {
            $reading = $this->scheduler->nextDueReading((float) ($plan->anchor_reading ?? 0), (float) $plan->usage_interval);
        }

        $plan->forceFill(['next_due_date' => $date, 'next_due_reading' => $reading])->save();
    }

    /** A preventive work order of the plan was completed: the next cycle starts from the completion. */
    public function registerCompletion(CmmsMaintenancePlan $plan, CarbonImmutable $completedAt): void
    {
        $reading = (float) CmmsAsset::query()->whereKey($plan->asset_id)->value('current_reading');

        $plan->forceFill([
            'last_completed_at' => $completedAt,
            'last_completed_reading' => $reading,
            'anchor_date' => $completedAt->toDateString(),
            'anchor_reading' => $reading,
        ])->save();

        $this->recompute($plan->refresh());
    }

    /**
     * The schedule between two dates: what is due and what was already turned into a work order. A usage plan appears at its projected date when the asset has
     * a usage rate, and at today when it is due already.
     *
     * @return list<array<string, mixed>>
     */
    public function calendar(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $today = CarbonImmutable::today();
        $plans = CmmsMaintenancePlan::query()->with('asset:id,code,name,current_reading')->where('is_active', true)->get();
        $open = CmmsWorkOrder::query()->whereIn('plan_id', $plans->pluck('id'))->whereIn('status', WorkOrderStatus::openValues())->get()->keyBy('plan_id');
        $items = [];

        foreach ($plans as $plan) {
            $workOrder = $open->get($plan->id);
            $due = $plan->next_due_date !== null ? CarbonImmutable::parse($plan->next_due_date) : null;
            $reading = (float) ($plan->asset->current_reading ?? 0);
            $evaluation = $this->scheduler->evaluate($plan->trigger_type, $due, $plan->next_due_reading !== null ? (float) $plan->next_due_reading : null, $reading, $today, (int) $plan->advance_notice_days, (int) $plan->tolerance_days);

            if ($plan->trigger_type !== TriggerType::Time && $plan->next_due_reading !== null && ($due === null || $evaluation['reason'] === 'usage')) {
                $projected = $evaluation['due'] ? $today : $this->projectUsageDate($plan, $reading, $today);
                $due = $due === null || ($projected !== null && $projected->lessThan($due)) ? $projected : $due;
            }

            if ($due === null) {
                continue;
            }

            $state = $workOrder !== null ? 'generated' : ($evaluation['overdue'] ? 'overdue' : ($evaluation['due'] ? 'due' : 'upcoming'));
            $shown = $workOrder?->due_date !== null ? CarbonImmutable::parse($workOrder->due_date) : $due;

            if ($shown->lessThan($from->startOfDay()) && ! in_array($state, ['overdue', 'due', 'generated'], true)) {
                continue;
            }

            if ($shown->greaterThan($to->endOfDay())) {
                continue;
            }

            $items[] = [
                'plan_id' => (string) $plan->id,
                'plan_code' => $plan->code,
                'plan_name' => $plan->name,
                'asset_id' => (string) $plan->asset_id,
                'asset_code' => $plan->asset?->code,
                'asset_name' => $plan->asset?->name,
                'due_date' => $shown->toDateString(),
                'trigger_type' => $plan->trigger_type->value,
                'priority' => $plan->priority->value,
                'work_order_id' => $workOrder !== null ? (string) $workOrder->id : null,
                'state' => $state,
            ];
        }

        usort($items, static fn (array $a, array $b): int => strcmp((string) $a['due_date'], (string) $b['due_date']));

        return $items;
    }

    private function projectUsageDate(CmmsMaintenancePlan $plan, float $reading, CarbonImmutable $today): ?CarbonImmutable
    {
        $window = $today->subDays(30);
        $consumed = (float) CmmsMeterReading::query()->where('asset_id', $plan->asset_id)->where('recorded_at', '>=', $window)->sum('delta');

        if ($consumed <= 0) {
            return null;
        }

        $perDay = $consumed / 30;
        $days = (int) ceil(max(0.0, (float) $plan->next_due_reading - $reading) / $perDay);

        return $today->addDays($days);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertTrigger(array $data): void
    {
        $trigger = TriggerType::from((string) $data['trigger_type']);
        $hasTime = ! empty($data['time_interval']) && ! empty($data['time_unit']);
        $hasUsage = ! empty($data['usage_interval']) && (float) $data['usage_interval'] > 0;

        if (($trigger !== TriggerType::Usage && ! $hasTime) || ($trigger !== TriggerType::Time && ! $hasUsage)) {
            throw CmmsRuleViolation::because('PLAN_TRIGGER_INCOMPLETE', ['trigger' => $trigger->value]);
        }
    }

    /**
     * @param  list<array<string, mixed>>|null  $tasks
     * @param  list<array<string, mixed>>|null  $parts
     */
    private function syncChildren(CmmsMaintenancePlan $plan, ?array $tasks, ?array $parts): void
    {
        if ($tasks !== null) {
            CmmsPlanTask::query()->where('plan_id', $plan->id)->forceDelete();

            foreach ($tasks as $index => $task) {
                $plan->tasks()->create([
                    'sequence' => $index + 1,
                    'title' => $task['title'],
                    'description' => $task['description'] ?? null,
                    'task_type' => $task['task_type'] ?? 'boolean',
                    'unit' => $task['unit'] ?? null,
                    'min_value' => $task['min_value'] ?? null,
                    'max_value' => $task['max_value'] ?? null,
                    'is_required' => $task['is_required'] ?? true,
                ]);
            }
        }

        if ($parts !== null) {
            CmmsPlanPart::query()->where('plan_id', $plan->id)->forceDelete();

            foreach ($parts as $part) {
                $plan->parts()->create(['product_id' => $part['product_id'], 'quantity' => $part['quantity'] ?? 1]);
            }
        }
    }
}
