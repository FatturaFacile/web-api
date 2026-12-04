<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator as Paginator;
use Modules\IndustrialEam\Application\Contracts\SpareStockGateway;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\TriggerType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Domain\Services\PreventiveDueCalculator;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamPreventivePlan;

/**
 * Preventive maintenance plans: the trigger (calendar days, running hours, production strokes or IoT threshold) with its interval, the checklist, the spare
 * parts kit and the LOTO procedure. The first due values are computed from the counters of the asset when the plan is saved.
 */
final class PlanService
{
    public function __construct(
        private readonly PreventiveDueCalculator $calculator,
        private readonly SpareStockGateway $stock,
        private readonly CatalogService $catalog,
        private readonly EamDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EamPreventivePlan>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = EamPreventivePlan::query()
            ->with('asset:id,asset_code,name,running_hours_counter,cycles_stroke_counter,iot_metrics_json')
            ->when(isset($filters['asset_id']), static fn (Builder $inner) => $inner->where('asset_id', $filters['asset_id']))
            ->when(isset($filters['trigger_type']), static fn (Builder $inner) => $inner->where('trigger_type', $filters['trigger_type']))
            ->when(isset($filters['is_active']), static fn (Builder $inner) => $inner->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->orderBy('plan_code');

        if (filter_var($filters['overdue'] ?? false, FILTER_VALIDATE_BOOLEAN)) {
            // "Overdue" depends on the counters of the asset, so the filter runs on the loaded plans and the page is cut by hand.
            $overdue = $query->get()->filter(fn (EamPreventivePlan $plan): bool => $this->isOverdue($plan))->values();
            $current = max(1, (int) request()->query('page', 1));
            $page = new Paginator($overdue->slice(($current - 1) * $perPage, $perPage)->values(), $overdue->count(), $perPage, $current);
        } else {
            $page = $query->paginate($perPage);
        }

        foreach ($page->getCollection() as $plan) {
            $this->decorate($plan);
        }

        return $page;
    }

    public function find(string $id): EamPreventivePlan
    {
        $plan = EamPreventivePlan::query()->with('asset:id,asset_code,name,running_hours_counter,cycles_stroke_counter,iot_metrics_json')->findOrFail($id);
        $this->decorate($plan);

        return $plan;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): EamPreventivePlan
    {
        $asset = EamAsset::query()->findOrFail($data['asset_id']);
        $this->assertTrigger($data);

        $plan = new EamPreventivePlan([
            'asset_id' => $asset->id,
            'plan_code' => $data['plan_code'],
            'title' => $data['title'],
            'description' => $data['description'] ?? null,
            'trigger_type' => $data['trigger_type'],
            'calendar_interval_days' => $data['calendar_interval_days'] ?? null,
            'hours_interval' => $data['hours_interval'] ?? null,
            'strokes_interval' => $data['strokes_interval'] ?? null,
            'iot_metric_key' => $data['iot_metric_key'] ?? null,
            'iot_threshold_value' => $data['iot_threshold_value'] ?? null,
            'checklist_tasks_json' => $this->tasks($data['checklist_tasks'] ?? []),
            'required_spare_parts_kit_json' => $this->kit($data['required_spare_parts_kit'] ?? []),
            'estimated_downtime_minutes' => $data['estimated_downtime_minutes'] ?? 0,
            'requires_loto' => $data['requires_loto'] ?? false,
            'safety_lockout_procedure_loto' => $data['safety_lockout_procedure_loto'] ?? null,
            'is_active' => $data['is_active'] ?? true,
            'created_by' => $userId,
        ]);
        $this->schedule($plan, $asset);
        $plan->save();

        return $this->find((string) $plan->id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): EamPreventivePlan
    {
        $plan = EamPreventivePlan::query()->findOrFail($id);
        $merged = array_merge($plan->only(['trigger_type', 'calendar_interval_days', 'hours_interval', 'strokes_interval', 'iot_metric_key', 'iot_threshold_value']), $data);
        $merged['trigger_type'] = $merged['trigger_type'] instanceof TriggerType ? $merged['trigger_type']->value : $merged['trigger_type'];
        $this->assertTrigger($merged);

        $fillable = [
            'plan_code', 'title', 'description', 'trigger_type', 'calendar_interval_days', 'hours_interval', 'strokes_interval', 'iot_metric_key', 'iot_threshold_value',
            'estimated_downtime_minutes', 'requires_loto', 'safety_lockout_procedure_loto', 'is_active',
        ];
        $plan->fill(array_intersect_key($data, array_flip($fillable)) + ['updated_by' => $userId]);

        if (array_key_exists('checklist_tasks', $data)) {
            $plan->checklist_tasks_json = $this->tasks((array) $data['checklist_tasks']);
        }

        if (array_key_exists('required_spare_parts_kit', $data)) {
            $plan->required_spare_parts_kit_json = $this->kit((array) $data['required_spare_parts_kit']);
        }

        if ($plan->isDirty(['trigger_type', 'calendar_interval_days', 'hours_interval', 'strokes_interval'])) {
            $this->schedule($plan, EamAsset::query()->findOrFail($plan->asset_id));
        }

        $plan->save();

        return $this->find($id);
    }

    public function delete(string $id): void
    {
        $plan = EamPreventivePlan::query()->findOrFail($id);
        $open = array_map(static fn (WorkOrderStatus $status): string => $status->value, array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => $status->isOpen()));

        if ($plan->workOrders()->whereIn('status', $open)->exists()) {
            throw EamRuleViolation::because('plan_has_open_work_orders');
        }

        $plan->delete();
    }

    /**
     * Past due against the counters of the asset (the plan has an open order or not).
     */
    public function isOverdue(EamPreventivePlan $plan): bool
    {
        $asset = $plan->asset;

        if (! $plan->is_active || ! $asset instanceof EamAsset) {
            return false;
        }

        return $this->calculator->isDue(
            $plan->trigger_type,
            $plan->next_due_date !== null ? CarbonImmutable::parse($plan->next_due_date)->toDateTimeImmutable() : null,
            $plan->next_due_hours,
            $plan->next_due_strokes,
            CarbonImmutable::now()->toDateTimeImmutable(),
            $asset->running_hours_counter,
            $asset->cycles_stroke_counter,
            isset($plan->iot_metric_key, $asset->iot_metrics_json[$plan->iot_metric_key]) ? (float) $asset->iot_metrics_json[$plan->iot_metric_key] : null,
            $plan->iot_threshold_value,
        );
    }

    /**
     * Resolves the LOTO steps of a plan or work order: the explicit steps, else the steps of the template, else the template of the jurisdiction of the asset.
     *
     * @param  array{template_code?: string|null, steps?: list<array{step: int, text: string}>, notes?: string|null}|null  $procedure
     * @return array{template_code: string|null, steps: list<array{step: int, text: string}>, notes: string|null}
     */
    public function resolveLotoProcedure(?array $procedure, EamAsset $asset): array
    {
        $locale = $this->dictionary->locale();
        $steps = $procedure['steps'] ?? [];
        $code = $procedure['template_code'] ?? null;

        if ($steps === []) {
            $code ??= $asset->jurisdiction === Jurisdiction::ChSuva ? 'LOTO_CH_SUVA' : 'LOTO_IT_DLGS81';
            $steps = $this->catalog->templateSteps($code, $locale);
        }

        return ['template_code' => $code, 'steps' => $steps, 'notes' => $procedure['notes'] ?? null];
    }

    private function decorate(EamPreventivePlan $plan): void
    {
        $kit = $plan->required_spare_parts_kit_json ?? [];
        $items = $this->stock->describe(array_map(static fn (array $line): string => (string) $line['warehouse_item_id'], $kit));

        $plan->setAttribute('kit_view', array_map(static fn (array $line): array => [
            'warehouse_item_id' => (string) $line['warehouse_item_id'],
            'quantity' => (float) $line['quantity'],
            'name' => $items[(string) $line['warehouse_item_id']]['name'] ?? null,
            'sku' => $items[(string) $line['warehouse_item_id']]['sku'] ?? null,
        ], $kit));
        $plan->setAttribute('overdue', $this->isOverdue($plan));
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertTrigger(array $data): void
    {
        $trigger = TriggerType::from((string) $data['trigger_type']);

        $missing = match ($trigger) {
            TriggerType::CalendarDays => empty($data['calendar_interval_days']),
            TriggerType::RunningHoursInterval => empty($data['hours_interval']),
            TriggerType::ProductionStrokesInterval => empty($data['strokes_interval']),
            TriggerType::IotThreshold => empty($data['iot_metric_key']) || ! isset($data['iot_threshold_value']),
        };

        if ($missing) {
            throw EamRuleViolation::because('trigger_parameters_missing', ['trigger' => $trigger->value]);
        }
    }

    private function schedule(EamPreventivePlan $plan, EamAsset $asset): void
    {
        $due = $this->calculator->nextDue(
            $plan->trigger_type,
            CarbonImmutable::now()->toDateTimeImmutable(),
            $asset->running_hours_counter,
            $asset->cycles_stroke_counter,
            $plan->calendar_interval_days,
            $plan->hours_interval,
            $plan->strokes_interval,
        );

        $plan->setAttribute('next_due_date', $due['next_due_date']);
        $plan->next_due_hours = $due['next_due_hours'];
        $plan->next_due_strokes = $due['next_due_strokes'];
    }

    /**
     * @param  array<array-key, mixed>  $tasks
     * @return list<array{step: int, description: string, mandatory: bool}>
     */
    private function tasks(array $tasks): array
    {
        $list = [];

        foreach (array_values($tasks) as $index => $task) {
            $list[] = ['step' => (int) ($task['step'] ?? $index + 1), 'description' => (string) $task['description'], 'mandatory' => (bool) ($task['mandatory'] ?? true)];
        }

        return $list;
    }

    /**
     * @param  array<array-key, mixed>  $kit
     * @return list<array{warehouse_item_id: string, quantity: float}>
     */
    private function kit(array $kit): array
    {
        return array_values(array_map(static fn (array $line): array => ['warehouse_item_id' => (string) $line['warehouse_item_id'], 'quantity' => (float) $line['quantity']], $kit));
    }
}
