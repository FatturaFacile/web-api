<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use App\Models\Product;
use App\Models\User;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\DTOs\CompleteMaintenanceWorkOrderDTO;
use Modules\AssetManagement\DTOs\CreateMaintenanceWorkOrderDTO;
use Modules\AssetManagement\Models\AssetMeterReading;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Models\WorkOrderPart;
use Modules\AssetManagement\Services\MaintenanceManagementService;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;
use Modules\QualityMaintenance\Models\PlanExtension;
use Modules\QualityMaintenance\Models\WorkOrderDetail;
use Modules\QualityMaintenance\Models\WorkOrderTask;
use Modules\QualityMaintenance\Models\WorkOrderTechnician;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;
use Modules\QualityMaintenance\Services\Views\WorkOrderView;

/**
 * Maintenance work orders for technicians. The base work order of the asset module (costs, parts, downtime, plan advance, asset status) is always driven
 * through MaintenanceManagementService; qmc_work_order_details adds kind, failure analysis, tasks, technicians and the extended status.
 *
 * Kind -> base maintenance_type: preventive -> preventive, predictive -> predictive, corrective -> corrective, breakdown -> emergency, calibration ->
 * calibration, safety_compliance -> preventive (the column is a free string, the asset module only special-cases corrective and emergency).
 *
 * Extended status (effective status of the work order): the base status stays authoritative.
 *  scheduled / pending_approval -> "draft" when the detail says draft, else "scheduled"; in_progress -> "waiting_parts" when the detail says so, else
 *  "in_progress"; completed -> "verified" once verified, else "completed"; cancelled -> "cancelled".
 *
 * Downtime: the base service measures it from the start of a work order that stops the asset (corrective and breakdown kinds, or stops_asset). A manual log
 * (POST downtime) adds measured production minutes; at completion the downtime recorded is the greater of the elapsed time and the manual log, unless the
 * request gives downtime_hours explicitly.
 */
final readonly class WorkOrderService
{
    use ScopedToTenant;

    public const array KindToType = [
        'preventive' => 'preventive', 'predictive' => 'predictive', 'corrective' => 'corrective', 'breakdown' => 'emergency', 'calibration' => 'calibration', 'safety_compliance' => 'preventive',
    ];

    private const array TypeToKind = [
        'preventive' => 'preventive', 'predictive' => 'predictive', 'condition_based' => 'predictive', 'corrective' => 'corrective', 'emergency' => 'breakdown', 'calibration' => 'calibration', 'upgrade' => 'preventive',
    ];

    private const array StoppingKinds = ['corrective', 'breakdown'];

    public function __construct(
        private MaintenanceManagementService $maintenance,
        private PlantStatusService $plantStatus,
        private QmcDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $page = $this->query($filters)->paginate($perPage);
        $views = $this->views($page->getCollection());

        return $page->setCollection($views);
    }

    /**
     * Board view: the work orders (at most 500) grouped by effective status.
     *
     * @param  array<string, mixed>  $filters
     * @return array<string, Collection<int, WorkOrderView>>
     */
    public function board(array $filters): array
    {
        $views = $this->views($this->query($filters)->limit(500)->get());
        $grouped = array_fill_keys(WorkOrderDetail::ExtendedStatuses, new Collection);

        foreach ($views as $view) {
            $grouped[$view->effectiveStatus] = $grouped[$view->effectiveStatus]->push($view);
        }

        return $grouped;
    }

    public function show(string $id): WorkOrderView
    {
        return $this->viewOf(MaintenanceWorkOrder::query()->findOrFail($id), true);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $actorId): WorkOrderView
    {
        $tenantId = $this->tenantId();

        return DB::transaction(function () use ($data, $actorId, $tenantId): WorkOrderView {
            $asset = FixedAsset::query()->findOrFail($data['asset_id']);
            $kind = (string) $data['kind'];
            $plan = isset($data['plan_id']) ? MaintenancePlan::query()->findOrFail($data['plan_id']) : null;

            $workOrder = $this->maintenance->createWorkOrder(new CreateMaintenanceWorkOrderDTO(
                tenantId: $tenantId,
                assetId: (string) $asset->id,
                maintenanceType: self::KindToType[$kind],
                priority: $data['priority'] ?? ($kind === 'breakdown' ? 'critical' : 'medium'),
                scheduledDate: $data['scheduled_date'] ?? null,
                planId: $plan?->id,
                assignedTechnicianId: $data['assigned_technician_id'] ?? null,
                problemDescription: $data['problem_description'] ?? $data['symptom'] ?? $data['title'] ?? null,
                estimatedCost: $data['estimated_cost'] ?? 0,
            ), $actorId);

            $this->registerDetail($workOrder, $kind, [
                'title' => $data['title'] ?? $plan?->name,
                'extended_status' => ! empty($data['draft']) ? 'draft' : 'scheduled',
                'failure_code' => $data['failure_code'] ?? null,
                'symptom' => $data['symptom'] ?? null,
                'ncr_id' => $data['ncr_id'] ?? null,
                'condition_rule_id' => $data['condition_rule_id'] ?? null,
                'stops_asset' => (bool) ($data['stops_asset'] ?? in_array($kind, self::StoppingKinds, true)),
            ], $data['tasks'] ?? [], $plan, array_values(array_unique(array_filter([...($data['technician_ids'] ?? []), $data['assigned_technician_id'] ?? null]))));

            $this->plantStatus->refresh((string) $asset->id);

            return $this->viewOf($workOrder, true);
        });
    }

    /**
     * Opens the work order of a maintenance plan (preventive, predictive or calibration) with the tasks of its checklist.
     */
    public function generateFromPlan(MaintenancePlan $plan, ?string $scheduledDate, ?string $actorId): MaintenanceWorkOrder
    {
        return DB::transaction(function () use ($plan, $scheduledDate, $actorId): MaintenanceWorkOrder {
            $workOrder = $this->maintenance->generateWorkOrderFromPlan($plan, $scheduledDate, $actorId);
            $extension = PlanExtension::query()->where('plan_id', $plan->id)->first();
            $kind = match (true) {
                $plan->maintenance_type === 'calibration' => 'calibration',
                $extension?->strategy === 'predictive', $plan->maintenance_type === 'predictive' => 'predictive',
                default => 'preventive',
            };

            $this->registerDetail($workOrder, $kind, [
                'title' => $plan->name,
                'extended_status' => 'scheduled',
                'stops_asset' => (bool) $extension?->loto_required,
            ], [], $plan, []);

            return $workOrder;
        });
    }

    /**
     * Opens the predictive work order of a critical condition reading (priority high).
     */
    public function createFromCondition(ConditionRule $rule, ConditionReading $reading, ?string $actorId): MaintenanceWorkOrder
    {
        return DB::transaction(function () use ($rule, $reading, $actorId): MaintenanceWorkOrder {
            $plan = $rule->plan_id !== null ? MaintenancePlan::query()->find($rule->plan_id) : null;
            $description = $rule->name.': '.$rule->parameter_code.' = '.(float) $reading->value.' '.$rule->unit.' ('.$rule->direction.' '.(float) $rule->critical_threshold.')';

            $workOrder = $this->maintenance->createWorkOrder(new CreateMaintenanceWorkOrderDTO(
                tenantId: $this->tenantId(),
                assetId: (string) $rule->asset_id,
                maintenanceType: 'predictive',
                priority: 'high',
                scheduledDate: now()->toDateString(),
                planId: $plan?->id,
                problemDescription: trim($description),
                estimatedCost: $plan->estimated_cost ?? 0,
            ), $actorId);

            $this->registerDetail($workOrder, 'predictive', [
                'title' => $rule->name,
                'extended_status' => 'scheduled',
                'symptom' => trim($description),
                'condition_rule_id' => $rule->id,
            ], [], $plan, []);

            return $workOrder;
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateDetails(string $id, array $data): WorkOrderView
    {
        return DB::transaction(function () use ($id, $data): WorkOrderView {
            $workOrder = $this->lock($id);
            $this->assertOpen($workOrder);
            $detail = $this->detailOf($workOrder);

            $detail->fill(array_intersect_key($data, array_flip(['title', 'failure_code', 'symptom', 'cause', 'remedy', 'ncr_id', 'condition_rule_id', 'stops_asset'])))->save();

            $base = array_intersect_key($data, array_flip(['priority', 'scheduled_date', 'problem_description', 'assigned_technician_id', 'estimated_cost']));

            if ($base !== [] && ! $workOrder->is_locked) {
                $workOrder->update($base);
            }

            if (array_key_exists('technician_ids', $data)) {
                $this->syncTechnicians($workOrder, array_values(array_unique(array_filter([...($data['technician_ids'] ?? []), $workOrder->assigned_technician_id]))));
            }

            return $this->viewOf($workOrder->refresh(), true);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function start(string $id, array $data, ?string $actorId): WorkOrderView
    {
        return DB::transaction(function () use ($id, $data, $actorId): WorkOrderView {
            $workOrder = $this->lock($id);
            $detail = $this->detailOf($workOrder);
            $stops = (bool) ($data['stops_asset'] ?? $detail->stops_asset);

            $started = $this->maintenance->startWorkOrder($workOrder, $stops, $actorId);
            $detail->update(['extended_status' => 'in_progress', 'stops_asset' => $stops, 'waiting_parts_since' => null]);
            $this->plantStatus->refresh((string) $started->asset_id);

            return $this->viewOf($started, true);
        });
    }

    public function toggleTask(string $id, string $taskId, ?string $notes, ?string $actorId): WorkOrderView
    {
        return DB::transaction(function () use ($id, $taskId, $notes, $actorId): WorkOrderView {
            $workOrder = $this->lock($id);
            $this->assertOpen($workOrder);

            $task = WorkOrderTask::query()->where('work_order_id', $workOrder->id)->lockForUpdate()->findOrFail($taskId);
            $done = ! $task->is_done;
            $task->update([
                'is_done' => $done,
                'done_by' => $done ? $this->uuidOrNull($actorId) : null,
                'done_at' => $done ? now() : null,
                'notes' => $notes ?? $task->notes,
            ]);

            return $this->viewOf($workOrder, true);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function consumePart(string $id, array $data, ?string $actorId): WorkOrderView
    {
        return DB::transaction(function () use ($id, $data, $actorId): WorkOrderView {
            $workOrder = $this->lock($id);
            $this->maintenance->consumePart($workOrder, (string) $data['product_id'], $data['quantity'], $data['warehouse_id'] ?? null, $actorId);

            $detail = $this->detailOf($workOrder);

            if ($detail->extended_status === 'waiting_parts') {
                $detail->update(['extended_status' => 'in_progress', 'waiting_parts_since' => null]);
            }

            return $this->viewOf($workOrder->refresh(), true);
        });
    }

    /**
     * Adds minutes of measured downtime to the work order.
     */
    public function logDowntime(string $id, int $minutes): WorkOrderView
    {
        return DB::transaction(function () use ($id, $minutes): WorkOrderView {
            $workOrder = $this->lock($id);
            $this->assertOpen($workOrder);
            $detail = $this->detailOf($workOrder);
            $detail->update(['manual_downtime_minutes' => $detail->manual_downtime_minutes + $minutes]);

            return $this->viewOf($workOrder, true);
        });
    }

    public function waitForParts(string $id): WorkOrderView
    {
        return DB::transaction(function () use ($id): WorkOrderView {
            $workOrder = $this->lock($id);

            if ($workOrder->status !== 'in_progress') {
                throw $this->dictionary->invalid('status', 'wo_wait_needs_in_progress', ['status' => $workOrder->status]);
            }

            $this->detailOf($workOrder)->update(['extended_status' => 'waiting_parts', 'waiting_parts_since' => now()]);

            return $this->viewOf($workOrder, true);
        });
    }

    /**
     * Completes the work order: every required task must be done. The base service records downtime and costs, puts the asset back in service and moves
     * the plan to its next due date and meter; the plant profile goes back to operational (unless another work order keeps it stopped).
     *
     * @param  array<string, mixed>  $data
     */
    public function complete(string $id, array $data, ?string $actorId): WorkOrderView
    {
        return DB::transaction(function () use ($id, $data, $actorId): WorkOrderView {
            $workOrder = $this->lock($id);
            $this->assertOpen($workOrder);
            $detail = $this->detailOf($workOrder);

            $pending = WorkOrderTask::query()->where('work_order_id', $workOrder->id)->where('is_required', true)->where('is_done', false)->orderBy('sort_order')->pluck('title');

            if ($pending->isNotEmpty()) {
                throw $this->dictionary->invalid('tasks', 'wo_required_tasks_pending', ['count' => $pending->count(), 'titles' => $pending->implode(', ')]);
            }

            $meter = $data['meter_reading'] ?? null;
            $plan = $workOrder->plan_id !== null ? MaintenancePlan::query()->find($workOrder->plan_id) : null;

            if ($meter !== null && $plan?->meter_code !== null) {
                $latest = AssetMeterReading::query()->where('asset_id', $workOrder->asset_id)->where('meter_code', $plan->meter_code)->max('reading_value');

                if ($latest === null || (float) $meter > (float) $latest) {
                    $asset = FixedAsset::query()->findOrFail($workOrder->asset_id);
                    $this->maintenance->recordMeterReading($asset, (string) $plan->meter_code, $meter, null, null, $actorId);
                }
            }

            $elapsed = $workOrder->downtime_started_at !== null ? $workOrder->downtime_started_at->diffInMinutes(now(), true) : 0;
            $downtimeHours = $data['downtime_hours'] ?? round(max($elapsed, $detail->manual_downtime_minutes) / 60, 2);

            $completed = $this->maintenance->completeWorkOrder(new CompleteMaintenanceWorkOrderDTO(
                workOrderId: (string) $workOrder->id,
                downtimeHours: $downtimeHours,
                laborCost: $data['labor_cost'] ?? 0,
                partsCost: $data['parts_cost'] ?? 0,
                externalServiceCost: $data['external_service_cost'] ?? 0,
                capitalizeAsUpgrade: (bool) ($data['capitalize_as_upgrade'] ?? false),
                conditionAfterMaintenance: (string) ($data['condition_after_maintenance'] ?? 'good'),
                resolutionNotes: $data['resolution_notes'] ?? $data['remedy'] ?? null,
                partsConsumed: [],
                meterReading: $meter,
            ), $actorId);

            $detail->update(array_filter([
                'extended_status' => 'completed',
                'cause' => $data['cause'] ?? null,
                'remedy' => $data['remedy'] ?? null,
                'failure_code' => $data['failure_code'] ?? null,
                'waiting_parts_since' => null,
            ], static fn (mixed $value): bool => $value !== null) + ['waiting_parts_since' => null]);

            $this->plantStatus->refresh((string) $completed->asset_id);

            return $this->viewOf($completed, true);
        });
    }

    public function verify(string $id, ?string $actorId): WorkOrderView
    {
        return DB::transaction(function () use ($id, $actorId): WorkOrderView {
            $workOrder = $this->lock($id);
            $detail = $this->detailOf($workOrder);

            if ($workOrder->status !== 'completed' || $detail->extended_status === 'verified') {
                throw $this->dictionary->invalid('status', 'wo_verify_needs_completed', ['status' => $this->effectiveStatus($workOrder, $detail)]);
            }

            $detail->update(['extended_status' => 'verified', 'verified_by' => $this->uuidOrNull($actorId), 'verified_at' => now()]);

            return $this->viewOf($workOrder, true);
        });
    }

    public function cancel(string $id, ?string $reason, ?string $actorId): WorkOrderView
    {
        return DB::transaction(function () use ($id, $reason, $actorId): WorkOrderView {
            $workOrder = $this->lock($id);
            $cancelled = $this->maintenance->cancelWorkOrder($workOrder, $reason, $actorId);
            $this->detailOf($cancelled)->update(['extended_status' => 'cancelled', 'waiting_parts_since' => null]);
            $this->plantStatus->refresh((string) $cancelled->asset_id);

            return $this->viewOf($cancelled, true);
        });
    }

    public function effectiveStatus(MaintenanceWorkOrder $workOrder, ?WorkOrderDetail $detail): string
    {
        return match ($workOrder->status) {
            'cancelled' => 'cancelled',
            'completed' => $detail?->extended_status === 'verified' ? 'verified' : 'completed',
            'in_progress' => $detail?->extended_status === 'waiting_parts' ? 'waiting_parts' : 'in_progress',
            default => $detail?->extended_status === 'draft' ? 'draft' : 'scheduled',
        };
    }

    public function viewOf(MaintenanceWorkOrder $workOrder, bool $full = false): WorkOrderView
    {
        return $this->views(new Collection([$workOrder]), $full)->first();
    }

    /**
     * @param  Collection<int, MaintenanceWorkOrder>  $workOrders
     * @return Collection<int, WorkOrderView>
     */
    private function views(Collection $workOrders, bool $full = false): Collection
    {
        $ids = $workOrders->pluck('id');
        $details = WorkOrderDetail::query()->whereIn('work_order_id', $ids)->get()->keyBy('work_order_id');
        $assets = FixedAsset::query()->whereIn('id', $workOrders->pluck('asset_id')->unique())->get(['id', 'asset_number', 'name'])->keyBy('id');
        $tasks = WorkOrderTask::query()->whereIn('work_order_id', $ids)->orderBy('sort_order')->get()->groupBy('work_order_id');
        $technicians = WorkOrderTechnician::query()->whereIn('work_order_id', $ids)->get()->groupBy('work_order_id');
        $names = User::query()->whereIn('id', $technicians->flatten()->pluck('user_id')->unique())->pluck('name', 'id');
        $parts = $full ? WorkOrderPart::query()->whereIn('work_order_id', $ids)->orderBy('consumed_at')->get()->groupBy('work_order_id') : new Collection;
        $products = $full ? Product::query()->whereIn('id', $parts->flatten()->pluck('product_id')->unique())->pluck('name', 'id') : new Collection;

        return $workOrders->map(function (MaintenanceWorkOrder $workOrder) use ($details, $assets, $tasks, $technicians, $names, $parts, $products, $full): WorkOrderView {
            /** @var WorkOrderDetail|null $detail */
            $detail = $details->get($workOrder->id);
            $workOrderParts = ($parts->get($workOrder->id) ?? new Collection)->each(static fn (WorkOrderPart $part) => $part->setAttribute('product_name', $products->get($part->product_id)));

            return new WorkOrderView(
                $workOrder,
                $detail,
                $this->effectiveStatus($workOrder, $detail),
                $assets->get($workOrder->asset_id),
                $tasks->get($workOrder->id) ?? new Collection,
                $workOrderParts,
                ($technicians->get($workOrder->id) ?? new Collection)->map(static fn (WorkOrderTechnician $row): array => ['user_id' => (string) $row->user_id, 'name' => $names->get($row->user_id)])->values()->all(),
                $full,
            );
        })->values();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<MaintenanceWorkOrder>
     */
    private function query(array $filters): Builder
    {
        $table = (new MaintenanceWorkOrder)->getTable();
        $query = MaintenanceWorkOrder::query()
            ->leftJoin('qmc_work_order_details as qd', static fn ($join) => $join->on('qd.work_order_id', '=', $table.'.id')->whereNull('qd.deleted_at'))
            ->select($table.'.*');

        foreach (['priority', 'asset_id'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($table.'.'.$column, $filters[$column]);
            }
        }

        if (! empty($filters['kind'])) {
            $kind = (string) $filters['kind'];
            $types = array_keys(array_filter(self::TypeToKind, static fn (string $mapped): bool => $mapped === $kind));
            $query->where(static fn ($inner) => $inner->where('qd.kind', $kind)->orWhere(static fn ($legacy) => $legacy->whereNull('qd.id')->whereIn($table.'.maintenance_type', $types)));
        }

        if (! empty($filters['status'])) {
            $this->applyStatus($query, $table, (string) $filters['status']);
        }

        if (! empty($filters['assignee_id'])) {
            $assignee = (string) $filters['assignee_id'];
            $query->where(static fn ($inner) => $inner->where($table.'.assigned_technician_id', $assignee)
                ->orWhereIn($table.'.id', WorkOrderTechnician::query()->select('work_order_id')->where('user_id', $assignee)));
        }

        if (! empty($filters['from'])) {
            $query->whereDate($table.'.scheduled_date', '>=', $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate($table.'.scheduled_date', '<=', $filters['to']);
        }

        if (! empty($filters['overdue'])) {
            $query->whereIn($table.'.status', MaintenanceManagementService::OpenStatuses)->whereDate($table.'.scheduled_date', '<', now()->toDateString());
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER('.$table.'.work_order_number) LIKE ?', [$term])
                ->orWhereRaw('LOWER(qd.title) LIKE ?', [$term])
                ->orWhereRaw('LOWER('.$table.'.problem_description) LIKE ?', [$term]));
        }

        return $query->orderBy($table.'.scheduled_date')->orderByDesc($table.'.created_at');
    }

    /**
     * @param  Builder<MaintenanceWorkOrder>  $query
     */
    private function applyStatus(Builder $query, string $table, string $status): void
    {
        $base = $table.'.status';

        match ($status) {
            'cancelled' => $query->where($base, 'cancelled'),
            'completed' => $query->where($base, 'completed')->where(static fn ($inner) => $inner->whereNull('qd.extended_status')->orWhere('qd.extended_status', '!=', 'verified')),
            'verified' => $query->where($base, 'completed')->where('qd.extended_status', 'verified'),
            'in_progress' => $query->where($base, 'in_progress')->where(static fn ($inner) => $inner->whereNull('qd.extended_status')->orWhere('qd.extended_status', '!=', 'waiting_parts')),
            'waiting_parts' => $query->where($base, 'in_progress')->where('qd.extended_status', 'waiting_parts'),
            'draft' => $query->whereIn($base, ['scheduled', 'pending_approval'])->where('qd.extended_status', 'draft'),
            default => $query->whereIn($base, ['scheduled', 'pending_approval'])->where(static fn ($inner) => $inner->whereNull('qd.extended_status')->orWhere('qd.extended_status', '!=', 'draft')),
        };
    }

    /**
     * Creates the detail row of a work order of the asset module with its tasks (explicit ones, then the checklist of the plan) and technicians.
     *
     * @param  array<string, mixed>  $attributes
     * @param  list<array<string, mixed>>  $tasks
     * @param  list<string>  $technicianIds
     */
    private function registerDetail(MaintenanceWorkOrder $workOrder, string $kind, array $attributes, array $tasks, ?MaintenancePlan $plan, array $technicianIds): WorkOrderDetail
    {
        $detail = WorkOrderDetail::create(['tenant_id' => $this->tenantId(), 'work_order_id' => $workOrder->id, 'kind' => $kind] + $attributes);

        $items = [];

        foreach ($plan->checklist ?? [] as $index => $item) {
            $items[] = ['title' => (string) $item['title'], 'is_required' => (bool) ($item['required'] ?? true), 'sort_order' => (int) ($item['sort'] ?? $index)];
        }

        usort($items, static fn (array $a, array $b): int => $a['sort_order'] <=> $b['sort_order']);
        $offset = count($items);

        foreach ($tasks as $index => $task) {
            $items[] = ['title' => (string) $task['title'], 'is_required' => (bool) ($task['is_required'] ?? true), 'sort_order' => $offset + $index, 'notes' => $task['notes'] ?? null];
        }

        foreach ($items as $position => $item) {
            WorkOrderTask::create(['tenant_id' => $this->tenantId(), 'work_order_id' => $workOrder->id, 'title' => $item['title'], 'is_required' => $item['is_required'], 'sort_order' => $position, 'notes' => $item['notes'] ?? null]);
        }

        $this->syncTechnicians($workOrder, $technicianIds);

        return $detail;
    }

    /**
     * @param  list<string>  $userIds
     */
    private function syncTechnicians(MaintenanceWorkOrder $workOrder, array $userIds): void
    {
        WorkOrderTechnician::query()->where('work_order_id', $workOrder->id)->whereNotIn('user_id', $userIds)->forceDelete();
        $present = WorkOrderTechnician::query()->where('work_order_id', $workOrder->id)->pluck('user_id')->all();

        foreach ($userIds as $userId) {
            if (! in_array($userId, $present, true)) {
                WorkOrderTechnician::create(['tenant_id' => $this->tenantId(), 'work_order_id' => $workOrder->id, 'user_id' => $userId]);
            }
        }
    }

    private function detailOf(MaintenanceWorkOrder $workOrder): WorkOrderDetail
    {
        return WorkOrderDetail::query()->where('work_order_id', $workOrder->id)->first() ?? WorkOrderDetail::create([
            'tenant_id' => $this->tenantId(),
            'work_order_id' => $workOrder->id,
            'kind' => self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive',
            'extended_status' => 'scheduled',
            'stops_asset' => in_array($workOrder->maintenance_type, ['corrective', 'emergency'], true),
        ]);
    }

    private function lock(string $id): MaintenanceWorkOrder
    {
        return MaintenanceWorkOrder::query()->whereKey($id)->lockForUpdate()->firstOrFail();
    }

    private function assertOpen(MaintenanceWorkOrder $workOrder): void
    {
        if (in_array($workOrder->status, ['completed', 'cancelled'], true)) {
            throw $this->dictionary->invalid('status', 'wo_closed', ['status' => $workOrder->status]);
        }
    }
}
