<?php

declare(strict_types=1);

namespace Modules\Cmms\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\Cmms\Application\Contracts\StockGateway;
use Modules\Cmms\Domain\Enums\OperationalStatus;
use Modules\Cmms\Domain\Enums\ReorderTrigger;
use Modules\Cmms\Domain\Enums\TaskType;
use Modules\Cmms\Domain\Enums\WorkOrderPriority;
use Modules\Cmms\Domain\Enums\WorkOrderStatus;
use Modules\Cmms\Domain\Enums\WorkOrderType;
use Modules\Cmms\Domain\Exceptions\CmmsRuleViolation;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsMaintenancePlan;
use Modules\Cmms\Models\CmmsWorkOrder;
use Modules\Cmms\Models\CmmsWorkOrderPart;
use Modules\Cmms\Models\CmmsWorkOrderTask;
use Modules\Cmms\Models\CmmsWorkOrderTimeLog;

/**
 * Work order lifecycle: preventive orders generated from the plans, predictive ones, and corrective ones raised at a breakdown. The failure stamp
 * (failed_at), the start of the repair and the restoration (restored_at) give the downtime behind MTTR / MTBF; time logs and consumed parts give the cost.
 */
final class WorkOrderService
{
    public function __construct(
        private readonly AssetService $assets,
        private readonly PlanService $plans,
        private readonly ReorderService $reorders,
        private readonly StockGateway $stock,
        private readonly NumberGenerator $numbers,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CmmsWorkOrder>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return CmmsWorkOrder::query()
            ->with(['asset:id,code,name'])
            ->when(isset($filters['type']), static fn (Builder $query) => $query->where('type', $filters['type']))
            ->when(isset($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->when(isset($filters['priority']), static fn (Builder $query) => $query->where('priority', $filters['priority']))
            ->when(isset($filters['asset_id']), static fn (Builder $query) => $query->where('asset_id', $filters['asset_id']))
            ->when(isset($filters['plan_id']), static fn (Builder $query) => $query->where('plan_id', $filters['plan_id']))
            ->when(isset($filters['assigned_to_user_id']), static fn (Builder $query) => $query->where('assigned_to_user_id', $filters['assigned_to_user_id']))
            ->when(isset($filters['from']), static fn (Builder $query) => $query->whereDate('created_at', '>=', $filters['from']))
            ->when(isset($filters['to']), static fn (Builder $query) => $query->whereDate('created_at', '<=', $filters['to']))
            ->when(filter_var($filters['overdue'] ?? false, FILTER_VALIDATE_BOOLEAN), static fn (Builder $query) => $query->whereIn('status', WorkOrderStatus::openValues())->whereDate('due_date', '<', now()->toDateString()))
            ->when(isset($filters['search']) && $filters['search'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(number) LIKE ?', [$term])->orWhereRaw('LOWER(title) LIKE ?', [$term]));
            })
            ->orderByRaw("CASE priority WHEN 'emergency' THEN 0 WHEN 'high' THEN 1 WHEN 'normal' THEN 2 ELSE 3 END")
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function find(string $id): CmmsWorkOrder
    {
        return CmmsWorkOrder::query()->with(['asset:id,code,name', 'tasks', 'timeLogs', 'parts.product:id,sku,name'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): CmmsWorkOrder
    {
        $asset = CmmsAsset::query()->findOrFail($data['asset_id']);
        $type = WorkOrderType::from((string) ($data['type'] ?? WorkOrderType::Corrective->value));
        $status = WorkOrderStatus::from((string) ($data['status'] ?? WorkOrderStatus::Open->value));

        if (! in_array($status, [WorkOrderStatus::Draft, WorkOrderStatus::Open], true)) {
            throw CmmsRuleViolation::because('WORK_ORDER_INVALID_INITIAL_STATUS');
        }

        $workOrder = CmmsWorkOrder::query()->create([
            'number' => $this->numbers->next(CmmsWorkOrder::class, 'WO'),
            'type' => $type,
            'status' => $status,
            'priority' => $data['priority'] ?? WorkOrderPriority::Normal->value,
            'asset_id' => $asset->id,
            'title' => $data['title'],
            'description' => $data['description'] ?? null,
            'failure_mode' => $data['failure_mode'] ?? null,
            'symptom' => $data['symptom'] ?? null,
            'failed_at' => $type === WorkOrderType::Corrective ? ($data['failed_at'] ?? now()) : null,
            'scheduled_for' => $data['scheduled_for'] ?? null,
            'due_date' => $data['due_date'] ?? null,
            'assigned_to_user_id' => $data['assigned_to_user_id'] ?? null,
            'technician_id' => $data['technician_id'] ?? null,
            'requested_by' => $userId,
            'created_by' => $userId,
        ]);

        return $this->find((string) $workOrder->id);
    }

    /**
     * "Segnala guasto": a corrective order raised by whoever finds the machine down, with the failure stamp.
     *
     * @param  array<string, mixed>  $data
     */
    public function reportBreakdown(array $data, ?string $userId): CmmsWorkOrder
    {
        return $this->create([
            'type' => WorkOrderType::Corrective->value,
            'status' => WorkOrderStatus::Open->value,
            'priority' => $data['priority'] ?? WorkOrderPriority::High->value,
        ] + $data, $userId);
    }

    /**
     * The preventive order of a plan cycle: checklist and parts are copied from the plan, the safety instructions go into the description. Returns null
     * when the plan already has an open order or the cycle was generated before.
     */
    public function createFromPlan(CmmsMaintenancePlan $plan, string $cycleKey, ?string $userId = null): ?CmmsWorkOrder
    {
        return DB::transaction(function () use ($plan, $cycleKey, $userId): ?CmmsWorkOrder {
            $locked = CmmsMaintenancePlan::query()->lockForUpdate()->with(['tasks', 'parts'])->findOrFail($plan->id);

            $alreadyOpen = CmmsWorkOrder::query()->where('plan_id', $locked->id)->whereIn('status', WorkOrderStatus::openValues())->exists();

            if ($alreadyOpen || CmmsWorkOrder::query()->withTrashed()->where('cycle_key', $cycleKey)->exists()) {
                return null;
            }

            $notes = array_filter([
                $locked->description,
                $locked->safety_instructions !== null ? 'SAFETY: '.$locked->safety_instructions : null,
                $locked->loto_procedure !== null ? 'LOTO: '.$locked->loto_procedure : null,
                $locked->required_skills !== null && $locked->required_skills !== [] ? 'SKILLS: '.implode(', ', $locked->required_skills) : null,
            ]);

            $dueDate = $locked->next_due_date !== null ? CarbonImmutable::parse($locked->next_due_date) : CarbonImmutable::today();

            $workOrder = CmmsWorkOrder::query()->create([
                'number' => $this->numbers->next(CmmsWorkOrder::class, 'WO'),
                'type' => WorkOrderType::Preventive,
                'status' => WorkOrderStatus::Open,
                'priority' => $locked->priority,
                'asset_id' => $locked->asset_id,
                'plan_id' => $locked->id,
                'cycle_key' => $cycleKey,
                'title' => $locked->name,
                'description' => $notes === [] ? null : implode("\n\n", $notes),
                'due_date' => $dueDate->max(CarbonImmutable::today()),
                'created_by' => $userId,
            ]);

            foreach ($locked->tasks as $task) {
                CmmsWorkOrderTask::query()->create([
                    'work_order_id' => $workOrder->id,
                    'sequence' => $task->sequence,
                    'title' => $task->title,
                    'description' => $task->description,
                    'task_type' => $task->task_type,
                    'unit' => $task->unit,
                    'min_value' => $task->min_value,
                    'max_value' => $task->max_value,
                    'is_required' => $task->is_required,
                ]);
            }

            foreach ($locked->parts as $part) {
                CmmsWorkOrderPart::query()->create([
                    'work_order_id' => $workOrder->id,
                    'product_id' => $part->product_id,
                    'quantity_planned' => $part->quantity,
                    'unit_cost' => $this->stock->unitCost((string) $part->product_id),
                ]);
            }

            $locked->forceFill(['last_generated_at' => now()])->save();

            return $this->find((string) $workOrder->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): CmmsWorkOrder
    {
        $workOrder = CmmsWorkOrder::query()->findOrFail($id);
        $this->assertEditable($workOrder);

        unset($data['asset_id'], $data['status'], $data['type']);
        $workOrder->update($data);

        return $this->find($id);
    }

    public function delete(string $id): void
    {
        $workOrder = CmmsWorkOrder::query()->findOrFail($id);

        if ($workOrder->status !== WorkOrderStatus::Draft) {
            throw CmmsRuleViolation::because('WORK_ORDER_NOT_DRAFT');
        }

        $workOrder->delete();
    }

    /**
     * @param  array<string, mixed>  $payload  notes, root_cause, resolution_notes, failure_mode, restored_at
     */
    public function transition(string $id, WorkOrderStatus $to, array $payload, ?string $userId): CmmsWorkOrder
    {
        return DB::transaction(function () use ($id, $to, $payload): CmmsWorkOrder {
            $workOrder = CmmsWorkOrder::query()->lockForUpdate()->findOrFail($id);
            $from = $workOrder->status;

            if (! $from->canMoveTo($to)) {
                throw CmmsRuleViolation::because('WORK_ORDER_INVALID_TRANSITION', ['from' => $from->value, 'to' => $to->value]);
            }

            $now = CarbonImmutable::now();
            $changes = ['status' => $to];

            foreach (['root_cause', 'resolution_notes', 'failure_mode'] as $field) {
                if (! empty($payload[$field])) {
                    $changes[$field] = $payload[$field];
                }
            }

            switch ($to) {
                case WorkOrderStatus::InProgress:
                    $changes['started_at'] = $workOrder->started_at ?? $now;
                    $changes['waiting_reason'] = null;

                    if ($from === WorkOrderStatus::Completed) {
                        $changes += ['completed_at' => null, 'restored_at' => null, 'downtime_minutes' => 0];
                    }

                    break;
                case WorkOrderStatus::WaitingParts:
                    $changes['waiting_reason'] = $payload['notes'] ?? null;

                    break;
                case WorkOrderStatus::Completed:
                    $this->assertChecklistDone($workOrder);
                    $this->stopRunningTimers($workOrder, $now);
                    $changes['started_at'] = $workOrder->started_at ?? $now;
                    $changes['completed_at'] = $now;

                    if ($workOrder->type === WorkOrderType::Corrective) {
                        $restored = isset($payload['restored_at']) ? CarbonImmutable::parse((string) $payload['restored_at']) : $now;
                        $failed = $workOrder->failed_at !== null ? CarbonImmutable::parse($workOrder->failed_at) : $changes['started_at'];

                        if ($restored->lessThan($failed)) {
                            throw CmmsRuleViolation::because('WORK_ORDER_RESTORED_BEFORE_FAILURE');
                        }

                        $changes['restored_at'] = $restored;
                        $changes['downtime_minutes'] = (int) round($failed->diffInSeconds($restored, true) / 60);
                    }

                    break;
                case WorkOrderStatus::Closed:
                    $changes['closed_at'] = $now;

                    break;
                case WorkOrderStatus::Cancelled:
                    $this->stopRunningTimers($workOrder, $now);

                    break;
                default:
                    break;
            }

            $workOrder->forceFill($changes)->save();
            $this->recalculateCosts($workOrder->refresh());
            $this->syncAssetStatus($workOrder, $to);

            if ($to === WorkOrderStatus::Completed && $workOrder->plan_id !== null) {
                $plan = CmmsMaintenancePlan::query()->find($workOrder->plan_id);

                if ($plan !== null) {
                    $this->plans->registerCompletion($plan, $now);
                }
            }

            return $this->find($id);
        });
    }

    /**
     * @param  array<string, mixed>  $data  assigned_to_user_id, technician_id, scheduled_for
     */
    public function assign(string $id, array $data): CmmsWorkOrder
    {
        $workOrder = CmmsWorkOrder::query()->findOrFail($id);
        $this->assertEditable($workOrder);

        $workOrder->forceFill([
            'assigned_to_user_id' => $data['assigned_to_user_id'] ?? $workOrder->assigned_to_user_id,
            'technician_id' => $data['technician_id'] ?? $workOrder->technician_id,
            'scheduled_for' => $data['scheduled_for'] ?? $workOrder->scheduled_for,
        ]);

        if ($workOrder->status === WorkOrderStatus::Open && ($data['scheduled_for'] ?? null) !== null) {
            $workOrder->status = WorkOrderStatus::Scheduled;
        }

        $workOrder->save();

        return $this->find($id);
    }

    /**
     * Result of one checklist step. A measurement is "ok" inside its limits, a check when ticked, a note when it is not empty.
     *
     * @param  array<string, mixed>  $result
     */
    public function recordTaskResult(string $workOrderId, string $taskId, array $result, ?string $userId): CmmsWorkOrderTask
    {
        $workOrder = CmmsWorkOrder::query()->findOrFail($workOrderId);
        $this->assertEditable($workOrder);
        $task = CmmsWorkOrderTask::query()->where('work_order_id', $workOrder->id)->findOrFail($taskId);

        $changes = ['notes' => $result['notes'] ?? null, 'completed_at' => now(), 'completed_by' => $userId];

        switch ($task->task_type) {
            case TaskType::Measurement:
                if (! isset($result['result_value'])) {
                    throw CmmsRuleViolation::because('TASK_RESULT_REQUIRED');
                }

                $value = (float) $result['result_value'];
                $changes['result_value'] = $value;
                $changes['is_ok'] = ($task->min_value === null || $value >= (float) $task->min_value) && ($task->max_value === null || $value <= (float) $task->max_value);

                break;
            case TaskType::Boolean:
                if (! array_key_exists('result_boolean', $result) || $result['result_boolean'] === null) {
                    throw CmmsRuleViolation::because('TASK_RESULT_REQUIRED');
                }

                $changes['result_boolean'] = (bool) $result['result_boolean'];
                $changes['is_ok'] = (bool) $result['result_boolean'];

                break;
            case TaskType::Text:
                if (trim((string) ($result['result_text'] ?? '')) === '') {
                    throw CmmsRuleViolation::because('TASK_RESULT_REQUIRED');
                }

                $changes['result_text'] = (string) $result['result_text'];
                $changes['is_ok'] = true;

                break;
        }

        $task->forceFill($changes)->save();

        return $task->refresh();
    }

    public function startTimer(string $workOrderId, ?string $userId): CmmsWorkOrderTimeLog
    {
        return DB::transaction(function () use ($workOrderId, $userId): CmmsWorkOrderTimeLog {
            $workOrder = CmmsWorkOrder::query()->lockForUpdate()->findOrFail($workOrderId);
            $this->assertEditable($workOrder);

            if (CmmsWorkOrderTimeLog::query()->where('work_order_id', $workOrder->id)->where('user_id', $userId)->whereNull('ended_at')->exists()) {
                throw CmmsRuleViolation::because('TIMER_ALREADY_RUNNING');
            }

            $status = $workOrder->status;

            if ($status === WorkOrderStatus::Draft) {
                $this->transition((string) $workOrder->id, WorkOrderStatus::Open, [], $userId);
                $status = WorkOrderStatus::Open;
            }

            if (in_array($status, [WorkOrderStatus::Open, WorkOrderStatus::Scheduled, WorkOrderStatus::WaitingParts], true)) {
                $this->transition((string) $workOrder->id, WorkOrderStatus::InProgress, [], $userId);
            }

            return CmmsWorkOrderTimeLog::query()->create(['work_order_id' => $workOrder->id, 'user_id' => $userId, 'started_at' => now()]);
        });
    }

    public function stopTimer(string $workOrderId, ?string $userId): CmmsWorkOrderTimeLog
    {
        return DB::transaction(function () use ($workOrderId, $userId): CmmsWorkOrderTimeLog {
            $workOrder = CmmsWorkOrder::query()->lockForUpdate()->findOrFail($workOrderId);
            $log = CmmsWorkOrderTimeLog::query()->where('work_order_id', $workOrder->id)->where('user_id', $userId)->whereNull('ended_at')->latest('started_at')->first()
                ?? throw CmmsRuleViolation::because('TIMER_NOT_RUNNING');

            $this->closeLog($log, CarbonImmutable::now());
            $this->recalculateCosts($workOrder);

            return $log->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data  started_at, ended_at, notes
     */
    public function addTimeLog(string $workOrderId, array $data, ?string $userId): CmmsWorkOrderTimeLog
    {
        $workOrder = CmmsWorkOrder::query()->findOrFail($workOrderId);
        $this->assertEditable($workOrder);
        $start = CarbonImmutable::parse((string) $data['started_at']);
        $end = CarbonImmutable::parse((string) $data['ended_at']);

        if ($end->lessThan($start)) {
            throw CmmsRuleViolation::because('TIME_LOG_INVALID_RANGE');
        }

        $log = CmmsWorkOrderTimeLog::query()->create([
            'work_order_id' => $workOrder->id,
            'user_id' => $userId,
            'started_at' => $start,
            'ended_at' => $end,
            'minutes' => max(1, (int) round($start->diffInSeconds($end, true) / 60)),
            'notes' => $data['notes'] ?? null,
        ]);

        $this->recalculateCosts($workOrder);

        return $log;
    }

    /** Plans a spare part on the work order (adds up when the part and the warehouse are already there). */
    public function addPart(string $workOrderId, string $productId, ?string $warehouseId, float $quantity): CmmsWorkOrderPart
    {
        $workOrder = CmmsWorkOrder::query()->findOrFail($workOrderId);
        $this->assertEditable($workOrder);

        $part = CmmsWorkOrderPart::query()->where('work_order_id', $workOrder->id)->where('product_id', $productId)
            ->when($warehouseId !== null, static fn (Builder $query) => $query->where('warehouse_id', $warehouseId), static fn (Builder $query) => $query->whereNull('warehouse_id'))
            ->first();

        if ($part === null) {
            return CmmsWorkOrderPart::query()->create([
                'work_order_id' => $workOrder->id,
                'product_id' => $productId,
                'warehouse_id' => $warehouseId,
                'quantity_planned' => $quantity,
                'unit_cost' => $this->stock->unitCost($productId),
            ])->load('product:id,sku,name');
        }

        $part->forceFill(['quantity_planned' => (float) $part->quantity_planned + $quantity])->save();

        return $part->load('product:id,sku,name');
    }

    /**
     * Consumes a planned part: the stock is reduced by an outbound movement, the cost goes on the work order and the reorder check runs for the product.
     */
    public function consumePart(string $workOrderId, string $partId, ?float $quantity, ?string $userId): CmmsWorkOrderPart
    {
        $part = DB::transaction(function () use ($workOrderId, $partId, $quantity): CmmsWorkOrderPart {
            $workOrder = CmmsWorkOrder::query()->lockForUpdate()->findOrFail($workOrderId);
            $this->assertEditable($workOrder);
            $part = CmmsWorkOrderPart::query()->where('work_order_id', $workOrder->id)->findOrFail($partId);

            $remaining = max(0.0, (float) $part->quantity_planned - (float) $part->quantity_consumed);
            $take = $quantity ?? $remaining;

            if ($take <= 0) {
                throw CmmsRuleViolation::because('PART_QUANTITY_INVALID');
            }

            $movementId = $this->stock->issue((string) $part->product_id, $take, $part->warehouse_id !== null ? (string) $part->warehouse_id : null, $part, (float) $part->unit_cost, 'CMMS '.$workOrder->number);

            $part->forceFill([
                'quantity_consumed' => round((float) $part->quantity_consumed + $take, 4),
                'quantity_planned' => max((float) $part->quantity_planned, (float) $part->quantity_consumed + $take),
                'stock_movement_id' => $movementId ?? $part->stock_movement_id,
                'consumed_at' => now(),
            ])->save();

            $this->recalculateCosts($workOrder);

            return $part;
        });

        $this->reorders->evaluate((string) $part->product_id, (string) $part->work_order_id, ReorderTrigger::WorkOrder);

        return $part->load('product:id,sku,name');
    }

    /** Labour and parts cost of the order. */
    public function recalculateCosts(CmmsWorkOrder $workOrder): void
    {
        $minutes = (int) CmmsWorkOrderTimeLog::query()->where('work_order_id', $workOrder->id)->sum('minutes');
        $rate = $this->hourlyRate($workOrder);
        $parts = CmmsWorkOrderPart::query()->where('work_order_id', $workOrder->id)->get(['quantity_consumed', 'unit_cost']);
        $partsCost = round((float) $parts->sum(static fn (CmmsWorkOrderPart $part): float => (float) $part->quantity_consumed * (float) $part->unit_cost), 2);
        $laborCost = round($minutes / 60 * $rate, 2);

        $workOrder->forceFill(['labor_minutes' => $minutes, 'labor_cost' => $laborCost, 'parts_cost' => $partsCost, 'total_cost' => round($laborCost + $partsCost, 2)])->save();
    }

    private function hourlyRate(CmmsWorkOrder $workOrder): float
    {
        if ($workOrder->technician_id !== null) {
            $rate = DB::table('esm_service_technicians')->where('id', $workOrder->technician_id)->where('tenant_id', $workOrder->tenant_id)->value('hourly_cost_rate');

            if ($rate !== null) {
                return (float) $rate;
            }
        }

        return (float) config('cmms.default_hourly_labor_rate', 0.0);
    }

    private function assertEditable(CmmsWorkOrder $workOrder): void
    {
        if (in_array($workOrder->status, [WorkOrderStatus::Completed, WorkOrderStatus::Closed, WorkOrderStatus::Cancelled], true)) {
            throw CmmsRuleViolation::because('WORK_ORDER_NOT_EDITABLE', ['status' => $workOrder->status->value]);
        }
    }

    private function assertChecklistDone(CmmsWorkOrder $workOrder): void
    {
        $missing = CmmsWorkOrderTask::query()->where('work_order_id', $workOrder->id)->where('is_required', true)->whereNull('completed_at')->count();

        if ($missing > 0) {
            throw CmmsRuleViolation::because('WORK_ORDER_CHECKLIST_INCOMPLETE', ['missing' => $missing]);
        }
    }

    private function stopRunningTimers(CmmsWorkOrder $workOrder, CarbonImmutable $at): void
    {
        CmmsWorkOrderTimeLog::query()->where('work_order_id', $workOrder->id)->whereNull('ended_at')->get()->each(fn (CmmsWorkOrderTimeLog $log) => $this->closeLog($log, $at));
    }

    private function closeLog(CmmsWorkOrderTimeLog $log, CarbonImmutable $at): void
    {
        $log->forceFill(['ended_at' => $at, 'minutes' => max(1, (int) round(CarbonImmutable::parse($log->started_at)->diffInSeconds($at, true) / 60))])->save();
    }

    /** The asset is "in maintenance" while one of its orders is being worked on and active again when none is left. */
    private function syncAssetStatus(CmmsWorkOrder $workOrder, WorkOrderStatus $to): void
    {
        $asset = CmmsAsset::query()->find($workOrder->asset_id);

        if ($asset === null) {
            return;
        }

        if ($to === WorkOrderStatus::InProgress) {
            $this->assets->setOperational($asset, OperationalStatus::InMaintenance);

            return;
        }

        if (in_array($to, [WorkOrderStatus::Completed, WorkOrderStatus::Cancelled, WorkOrderStatus::Closed], true)) {
            $stillWorking = CmmsWorkOrder::query()->where('asset_id', $asset->id)->where('id', '!=', $workOrder->id)->whereIn('status', [WorkOrderStatus::InProgress->value, WorkOrderStatus::WaitingParts->value])->exists();

            if (! $stillWorking && $asset->operational_status === OperationalStatus::InMaintenance) {
                $this->assets->setOperational($asset, OperationalStatus::Active);
            }
        }
    }
}
