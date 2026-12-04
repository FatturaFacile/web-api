<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialEam\Application\Contracts\SpareStockGateway;
use Modules\IndustrialEam\Application\Contracts\WorkCenterCapacityPort;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\CapacityBlockKind;
use Modules\IndustrialEam\Domain\Enums\CriticalityClass;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\TriggerType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderPriority;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Domain\Exceptions\EamRuleViolation;
use Modules\IndustrialEam\Domain\Services\PreventiveDueCalculator;
use Modules\IndustrialEam\Domain\Services\ReliabilityMath;
use Modules\IndustrialEam\Events\MachineBreakdownReported;
use Modules\IndustrialEam\Events\PreventiveWorkOrderGenerated;
use Modules\IndustrialEam\Events\WorkOrderCompleted;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamPreventivePlan;
use Modules\IndustrialEam\Models\EamRegisterEntry;
use Modules\IndustrialEam\Models\EamWorkOrder;
use Modules\IndustrialEam\Models\EamWorkOrderPart;

/**
 * Work order lifecycle: preventive and predictive orders generated from the plans (with the spare parts reserved and the work center blocked), corrective
 * orders raised at a breakdown, the LOTO permit gate before the work starts, the consumption of the spare parts, the completion with the downtime, the costs,
 * the signatures, the KPIs and the safety register entry, the verification and the cancellation.
 */
final class WorkOrderService
{
    public function __construct(
        private readonly NumberGenerator $numbers,
        private readonly PlanService $plans,
        private readonly SpareService $spares,
        private readonly SpareStockGateway $stock,
        private readonly WorkCenterCapacityPort $capacity,
        private readonly EamKpiCalculatorService $kpis,
        private readonly SafetyRegisterService $register,
        private readonly CatalogService $catalog,
        private readonly LookupService $lookups,
        private readonly ReliabilityMath $math,
        private readonly PreventiveDueCalculator $calculator,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EamWorkOrder>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $page = EamWorkOrder::query()
            ->with(['asset:id,asset_code,name,status,criticality_class,work_center_id', 'plan:id,title,checklist_tasks_json', 'parts'])
            ->when(isset($filters['status']), static fn (Builder $query) => $query->where('status', $filters['status']))
            ->when(isset($filters['maintenance_type']), static fn (Builder $query) => $query->where('maintenance_type', $filters['maintenance_type']))
            ->when(isset($filters['priority']), static fn (Builder $query) => $query->where('priority', $filters['priority']))
            ->when(isset($filters['asset_id']), static fn (Builder $query) => $query->where('asset_id', $filters['asset_id']))
            ->when(isset($filters['assigned_technician_id']), static fn (Builder $query) => $query->where('assigned_technician_id', $filters['assigned_technician_id']))
            ->when(isset($filters['from']), static fn (Builder $query) => $query->whereDate('created_at', '>=', $filters['from']))
            ->when(isset($filters['to']), static fn (Builder $query) => $query->whereDate('created_at', '<=', $filters['to']))
            ->when(isset($filters['q']) && $filters['q'] !== '', static function (Builder $query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['q']).'%';
                $query->where(static fn (Builder $inner) => $inner->whereRaw('LOWER(work_order_number) LIKE ?', [$term])->orWhereRaw('LOWER(failure_description) LIKE ?', [$term]));
            })
            ->orderByRaw("CASE priority WHEN 'CriticalLineStop' THEN 0 WHEN 'High' THEN 1 WHEN 'Medium' THEN 2 ELSE 3 END")
            ->orderByDesc('created_at')
            ->paginate($perPage);

        $this->decorateMany($page->getCollection()->all());

        return $page;
    }

    public function find(string $id): EamWorkOrder
    {
        $workOrder = EamWorkOrder::query()->with(['asset:id,asset_code,name,status,criticality_class,work_center_id', 'plan:id,title,checklist_tasks_json', 'parts'])->findOrFail($id);
        $this->decorateMany([$workOrder]);

        return $workOrder;
    }

    /**
     * A work order opened by hand. A corrective breakdown goes through the breakdown flow so the machine stop is recorded.
     *
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): EamWorkOrder
    {
        $asset = EamAsset::query()->findOrFail($data['asset_id']);
        $type = MaintenanceType::from((string) $data['maintenance_type']);

        if ($type === MaintenanceType::CorrectiveBreakdown) {
            return $this->openBreakdown($asset, $data + ['reported_via' => 'manual'], $userId);
        }

        if ($asset->status === AssetStatus::Decommissioned) {
            throw EamRuleViolation::because('asset_decommissioned');
        }

        $requiresLoto = (bool) ($data['requires_loto'] ?? false);
        $assigned = ! empty($data['assigned_technician_id']) || ! empty($data['external_vendor_id']);

        $workOrder = EamWorkOrder::query()->create([
            'work_order_number' => $this->numbers->next(EamWorkOrder::class),
            'asset_id' => $asset->id,
            'plan_id' => $data['plan_id'] ?? null,
            'maintenance_type' => $type,
            'priority' => $data['priority'] ?? WorkOrderPriority::Medium->value,
            'status' => $assigned ? WorkOrderStatus::Assigned : WorkOrderStatus::Open,
            'failure_description' => $data['failure_description'] ?? null,
            'reported_by_operator_id' => $userId,
            'assigned_technician_id' => $data['assigned_technician_id'] ?? null,
            'external_vendor_id' => $data['external_vendor_id'] ?? null,
            'requires_loto' => $requiresLoto,
            'loto_instructions_json' => $requiresLoto ? $this->plans->resolveLotoProcedure(null, $asset) : null,
            'reported_via' => 'manual',
            'scheduled_for' => $data['scheduled_for'] ?? null,
            'created_by' => $userId,
        ]);

        return $this->find((string) $workOrder->id);
    }

    /**
     * The corrective order of a breakdown: the asset stops, the stop is stamped, the work center is blocked until the restart and the order needs the LOTO
     * permit before the repair.
     *
     * @param  array<string, mixed>  $data
     */
    public function openBreakdown(EamAsset $asset, array $data, ?string $userId): EamWorkOrder
    {
        if ($asset->status === AssetStatus::Decommissioned) {
            throw EamRuleViolation::because('asset_decommissioned');
        }

        $workOrder = DB::transaction(function () use ($asset, $data, $userId): EamWorkOrder {
            $locked = EamAsset::query()->lockForUpdate()->findOrFail($asset->id);

            $open = EamWorkOrder::query()->where('asset_id', $locked->id)->where('maintenance_type', MaintenanceType::CorrectiveBreakdown->value)
                ->whereIn('status', $this->openStatuses())->first();

            if ($open instanceof EamWorkOrder) {
                throw EamRuleViolation::because('breakdown_already_open', ['work_order_id' => (string) $open->id, 'work_order_number' => $open->work_order_number], 409);
            }

            $now = CarbonImmutable::now();
            $priority = isset($data['priority']) ? WorkOrderPriority::from((string) $data['priority']) : match ($locked->criticality_class) {
                CriticalityClass::A => WorkOrderPriority::CriticalLineStop,
                CriticalityClass::B => WorkOrderPriority::High,
                CriticalityClass::C => WorkOrderPriority::Medium,
            };
            $requiresLoto = (bool) config('eam.loto_required_for_breakdown', true);
            $assigned = ! empty($data['assigned_technician_id']) || ! empty($data['external_vendor_id']);

            $workOrder = EamWorkOrder::query()->create([
                'work_order_number' => $this->numbers->next(EamWorkOrder::class),
                'asset_id' => $locked->id,
                'maintenance_type' => MaintenanceType::CorrectiveBreakdown,
                'priority' => $priority,
                'status' => $assigned ? WorkOrderStatus::Assigned : WorkOrderStatus::Open,
                'failure_code_iso14224' => $data['failure_code_iso14224'] ?? null,
                'failure_description' => $data['failure_description'] ?? null,
                'reported_by_operator_id' => $userId,
                'assigned_technician_id' => $data['assigned_technician_id'] ?? null,
                'external_vendor_id' => $data['external_vendor_id'] ?? null,
                'machine_stopped_at' => $now,
                'requires_loto' => $requiresLoto,
                'loto_instructions_json' => $requiresLoto ? $this->plans->resolveLotoProcedure(null, $locked) : null,
                'reported_via' => $data['reported_via'] ?? 'api',
                'scheduled_for' => $now,
                'created_by' => $userId,
            ]);

            $locked->forceFill(['status' => AssetStatus::BreakdownStopped, 'updated_by' => $userId])->save();
            $this->capacity->block($locked->work_center_id, (string) $locked->id, (string) $workOrder->id, CapacityBlockKind::Breakdown, $now, null);

            return $workOrder;
        });

        event(new MachineBreakdownReported((string) $workOrder->id, (string) $asset->id, $workOrder->priority->value));

        return $this->find((string) $workOrder->id);
    }

    /**
     * The preventive (or predictive, for an IoT trigger) order of a due plan, unless the plan already has an open order: the checklist and the LOTO procedure
     * come from the plan, the spare parts kit is reserved, the work center is blocked for the estimated downtime and the plan moves to its next due value.
     */
    public function openFromPlan(EamPreventivePlan $plan, EamAsset $asset, CarbonImmutable $now): ?EamWorkOrder
    {
        $reservedItems = [];

        $workOrder = DB::transaction(function () use ($plan, $asset, $now, &$reservedItems): ?EamWorkOrder {
            $lockedPlan = EamPreventivePlan::query()->lockForUpdate()->findOrFail($plan->id);

            $open = EamWorkOrder::query()->where('plan_id', $lockedPlan->id)->whereIn('status', $this->openStatuses())->exists();

            if ($open || ! $lockedPlan->is_active) {
                return null;
            }

            $scheduled = $now->addHours((int) config('eam.preventive_lead_hours', 24));
            $type = $lockedPlan->trigger_type === TriggerType::IotThreshold ? MaintenanceType::Predictive : MaintenanceType::Preventive;

            $workOrder = EamWorkOrder::query()->create([
                'work_order_number' => $this->numbers->next(EamWorkOrder::class),
                'asset_id' => $asset->id,
                'plan_id' => $lockedPlan->id,
                'maintenance_type' => $type,
                'priority' => $asset->criticality_class === CriticalityClass::A ? WorkOrderPriority::High : WorkOrderPriority::Medium,
                'status' => WorkOrderStatus::Open,
                'requires_loto' => $lockedPlan->requires_loto,
                'loto_instructions_json' => $lockedPlan->requires_loto ? $this->plans->resolveLotoProcedure($lockedPlan->safety_lockout_procedure_loto, $asset) : null,
                'reported_via' => 'plan',
                'scheduled_for' => $scheduled,
            ]);

            $kit = $lockedPlan->required_spare_parts_kit_json ?? [];
            $items = $this->stock->describe(array_map(static fn (array $line): string => (string) $line['warehouse_item_id'], $kit));

            foreach ($kit as $line) {
                $itemId = (string) $line['warehouse_item_id'];
                EamWorkOrderPart::query()->create([
                    'work_order_id' => $workOrder->id,
                    'warehouse_item_id' => $itemId,
                    'reserved_qty' => (float) $line['quantity'],
                    'unit_cost' => $items[$itemId]['unit_cost'] ?? 0.0,
                ]);
                $reservedItems[] = $itemId;
            }

            if ($lockedPlan->estimated_downtime_minutes > 0) {
                $this->capacity->block($asset->work_center_id, (string) $asset->id, (string) $workOrder->id, CapacityBlockKind::PlannedMaintenance, $scheduled, $scheduled->addMinutes($lockedPlan->estimated_downtime_minutes));
            }

            $next = $this->calculator->nextDue($lockedPlan->trigger_type, $now->toDateTimeImmutable(), $asset->running_hours_counter, $asset->cycles_stroke_counter, $lockedPlan->calendar_interval_days, $lockedPlan->hours_interval, $lockedPlan->strokes_interval);
            $lockedPlan->forceFill([
                'last_triggered_at' => $now,
                'last_triggered_hours' => $asset->running_hours_counter,
                'last_triggered_strokes' => $asset->cycles_stroke_counter,
                'next_due_date' => $next['next_due_date'],
                'next_due_hours' => $next['next_due_hours'],
                'next_due_strokes' => $next['next_due_strokes'],
            ])->save();

            return $workOrder;
        });

        if (! $workOrder instanceof EamWorkOrder) {
            return null;
        }

        $this->spares->checkLowStock(array_values(array_unique($reservedItems)));
        event(new PreventiveWorkOrderGenerated((string) $workOrder->id, (string) $asset->id, (string) $plan->id));

        return $this->find((string) $workOrder->id);
    }

    /**
     * The latest work orders of an asset.
     *
     * @return list<EamWorkOrder>
     */
    public function recentForAsset(string $assetId, int $limit = 10): array
    {
        $orders = EamWorkOrder::query()
            ->with(['asset:id,asset_code,name,status,criticality_class,work_center_id', 'plan:id,title,checklist_tasks_json', 'parts'])
            ->where('asset_id', $assetId)->orderByDesc('created_at')->limit($limit)->get()->all();
        $this->decorateMany($orders);

        return $orders;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): EamWorkOrder
    {
        $workOrder = EamWorkOrder::query()->findOrFail($id);

        if ($workOrder->status->isFinal() || $workOrder->status === WorkOrderStatus::Completed) {
            throw EamRuleViolation::because('work_order_closed', [], 409);
        }

        $workOrder->fill(array_intersect_key($data, array_flip(['priority', 'failure_description', 'scheduled_for', 'assigned_technician_id', 'external_vendor_id'])) + ['updated_by' => $userId]);

        if (array_key_exists('requires_loto', $data) && in_array($workOrder->status, [WorkOrderStatus::Open, WorkOrderStatus::Assigned], true)) {
            $workOrder->requires_loto = (bool) $data['requires_loto'];
            $workOrder->loto_instructions_json = $workOrder->requires_loto ? $this->plans->resolveLotoProcedure($workOrder->loto_instructions_json, $workOrder->asset()->firstOrFail()) : null;
        }

        $workOrder->save();

        return $this->find($id);
    }

    /**
     * @param  array<string, mixed>  $data  assigned_technician_id and / or external_vendor_id
     */
    public function assign(string $id, array $data, ?string $userId): EamWorkOrder
    {
        return $this->locked($id, function (EamWorkOrder $workOrder) use ($data, $userId): void {
            if (! in_array($workOrder->status, [WorkOrderStatus::Open, WorkOrderStatus::Assigned], true)) {
                throw EamRuleViolation::because('invalid_transition', ['from' => $workOrder->status->value, 'to' => WorkOrderStatus::Assigned->value], 409);
            }

            $technician = $data['assigned_technician_id'] ?? $workOrder->assigned_technician_id;
            $vendor = $data['external_vendor_id'] ?? $workOrder->external_vendor_id;

            if ($technician === null && $vendor === null) {
                throw EamRuleViolation::because('assignee_required');
            }

            $workOrder->forceFill(['assigned_technician_id' => $technician, 'external_vendor_id' => $vendor, 'status' => WorkOrderStatus::Assigned, 'updated_by' => $userId])->save();
        });
    }

    /**
     * Signs the lockout / tagout permit: every step of the procedure must be checked. The order is LotoLocked from then on.
     *
     * @param  array<string, mixed>  $data  completed_steps, padlock_reference, photo_references, signature
     */
    public function signLoto(string $id, array $data, ?string $userId): EamWorkOrder
    {
        return $this->locked($id, function (EamWorkOrder $workOrder) use ($data, $userId): void {
            if (! $workOrder->requires_loto) {
                throw EamRuleViolation::because('loto_not_required');
            }

            $this->move($workOrder, WorkOrderStatus::LotoLocked);

            $required = array_map(static fn (array $step): int => (int) $step['step'], $workOrder->loto_instructions_json['steps'] ?? []);
            $done = array_values(array_unique(array_map('intval', (array) ($data['completed_steps'] ?? []))));
            $missing = array_values(array_diff($required, $done));

            if ($missing !== []) {
                throw EamRuleViolation::because('loto_steps_incomplete', ['missing_steps' => implode(', ', $missing)]);
            }

            $signedAt = CarbonImmutable::now();
            sort($done);

            $workOrder->forceFill([
                'safety_permit_signed' => true,
                'loto_checklist_completed_json' => [
                    'completed_steps' => $done,
                    'signed_at' => $signedAt->toIso8601String(),
                    'signed_by' => $userId,
                    'padlock_reference' => $data['padlock_reference'] ?? null,
                    'photo_references' => array_values((array) ($data['photo_references'] ?? [])),
                    'signature_hash' => $this->signature((string) $workOrder->id, 'loto', (string) $data['signature'], $userId, $signedAt),
                ],
                'updated_by' => $userId,
            ])->save();
        });
    }

    /**
     * Starts the work. A work order that needs LOTO cannot start without the signed permit.
     */
    public function start(string $id, ?string $userId): EamWorkOrder
    {
        return $this->locked($id, function (EamWorkOrder $workOrder) use ($userId): void {
            $this->assertLotoGate($workOrder);
            $this->move($workOrder, WorkOrderStatus::InProgress);

            $now = CarbonImmutable::now();
            $asset = EamAsset::query()->lockForUpdate()->findOrFail($workOrder->asset_id);

            $workOrder->started_at ??= $now;
            $workOrder->machine_stopped_at ??= $now;
            $workOrder->forceFill(['updated_by' => $userId]);
            $workOrder->save();

            if ($asset->status === AssetStatus::Operational) {
                $asset->forceFill(['status' => AssetStatus::UnderMaintenance, 'updated_by' => $userId])->save();
            }

            if (! $this->capacity->hasBlockForWorkOrder((string) $workOrder->id)) {
                $this->capacity->block($asset->work_center_id, (string) $asset->id, (string) $workOrder->id, CapacityBlockKind::PlannedMaintenance, $now, null);
            }
        });
    }

    public function pendingParts(string $id, ?string $userId): EamWorkOrder
    {
        return $this->locked($id, function (EamWorkOrder $workOrder) use ($userId): void {
            $this->move($workOrder, WorkOrderStatus::PendingParts);
            $workOrder->forceFill(['updated_by' => $userId])->save();
        });
    }

    /**
     * Records the spare parts used. The stock movement is booked when the order is completed.
     *
     * @param  list<array{warehouse_item_id: string, warehouse_id?: string|null, consumed_qty: float|int|string, unit_cost?: float|int|string|null}>  $parts
     */
    public function consumeParts(string $id, array $parts, ?string $userId): EamWorkOrder
    {
        $workOrder = $this->locked($id, function (EamWorkOrder $workOrder) use ($parts, $userId): void {
            if (! in_array($workOrder->status, [WorkOrderStatus::InProgress, WorkOrderStatus::PendingParts], true)) {
                throw EamRuleViolation::because('work_order_not_in_progress', ['status' => $workOrder->status->value]);
            }

            $items = $this->stock->describe(array_map(static fn (array $part): string => (string) $part['warehouse_item_id'], $parts));

            foreach ($parts as $part) {
                $itemId = (string) $part['warehouse_item_id'];
                $warehouseId = $part['warehouse_id'] ?? null;

                $line = EamWorkOrderPart::query()->where('work_order_id', $workOrder->id)->where('warehouse_item_id', $itemId)
                    ->when($warehouseId !== null, static fn (Builder $query) => $query->where(static fn (Builder $inner) => $inner->where('warehouse_id', $warehouseId)->orWhereNull('warehouse_id')))
                    ->orderByRaw('CASE WHEN stock_movement_id IS NULL THEN 0 ELSE 1 END')
                    ->first();

                $quantity = (float) $part['consumed_qty'];
                $unitCost = isset($part['unit_cost']) ? (float) $part['unit_cost'] : ($line instanceof EamWorkOrderPart && $line->unit_cost > 0.0 ? $line->unit_cost : ($items[$itemId]['unit_cost'] ?? 0.0));

                if ($line instanceof EamWorkOrderPart && $line->stock_movement_id === null) {
                    // An explicit cost prices only the quantity just recorded: the line keeps the weighted average cost.
                    $total = $line->consumed_qty + $quantity;
                    $average = isset($part['unit_cost']) && $line->consumed_qty > 0 && $total > 0
                        ? round(($line->consumed_qty * $line->unit_cost + $quantity * $unitCost) / $total, 4)
                        : $unitCost;

                    $line->forceFill([
                        'consumed_qty' => $total,
                        'warehouse_id' => $warehouseId ?? $line->warehouse_id,
                        'unit_cost' => $average,
                        'updated_by' => $userId,
                    ])->save();

                    continue;
                }

                EamWorkOrderPart::query()->create([
                    'work_order_id' => $workOrder->id,
                    'warehouse_item_id' => $itemId,
                    'warehouse_id' => $warehouseId,
                    'reserved_qty' => 0,
                    'consumed_qty' => $quantity,
                    'unit_cost' => $unitCost,
                    'created_by' => $userId,
                ]);
            }

            $workOrder->forceFill(['spare_parts_total_cost' => $this->partsCost($workOrder), 'updated_by' => $userId])->save();
        });

        return $workOrder;
    }

    /**
     * Completes the work: restart stamp and downtime, costs, signatures, the spare parts leave the stock and the unused reservations are released, the work
     * center is released (unless the register blocks the machine), the asset KPIs are recalculated and the safety register entry is written.
     *
     * @param  array<string, mixed>  $data
     */
    public function complete(string $id, array $data, ?string $userId, ?string $userName): EamWorkOrder
    {
        $consumedItems = [];

        $workOrder = $this->locked($id, function (EamWorkOrder $workOrder) use ($data, $userId, $userName, &$consumedItems): void {
            $this->assertLotoGate($workOrder);
            $this->move($workOrder, WorkOrderStatus::Completed);

            $asset = EamAsset::query()->lockForUpdate()->findOrFail($workOrder->asset_id);
            $now = CarbonImmutable::now();
            $isBreakdown = $workOrder->maintenance_type === MaintenanceType::CorrectiveBreakdown;
            $failureCode = $data['failure_code_iso14224'] ?? $workOrder->failure_code_iso14224;

            if ($isBreakdown && ($failureCode === null || $failureCode === '')) {
                throw EamRuleViolation::because('failure_code_required');
            }

            if ($failureCode !== null && $failureCode !== '' && ! $this->catalog->failureCodeExists((string) $failureCode)) {
                throw EamRuleViolation::because('failure_code_unknown', ['code' => (string) $failureCode]);
            }

            $restartedAt = isset($data['machine_restarted_at']) ? CarbonImmutable::parse((string) $data['machine_restarted_at']) : $now;

            if ($workOrder->machine_stopped_at !== null && $restartedAt->lessThan($workOrder->machine_stopped_at)) {
                throw EamRuleViolation::because('restart_before_stop');
            }

            $hours = (float) ($data['internal_labor_hours'] ?? 0);
            $laborCost = isset($data['internal_labor_cost']) ? (float) $data['internal_labor_cost'] : round($hours * (float) config('eam.labor_rate_per_hour', 45.0), 2);

            foreach ($workOrder->parts()->get() as $part) {
                if ($part->consumed_qty > 0 && $part->stock_movement_id === null) {
                    $movement = $this->stock->issue((string) $part->warehouse_item_id, $part->consumed_qty, $part->warehouse_id, $workOrder, $part->unit_cost, $workOrder->work_order_number);
                    $part->stock_movement_id = $movement;
                    $consumedItems[] = (string) $part->warehouse_item_id;
                }

                $part->reserved_qty = 0;
                $part->save();
            }

            $workOrder->forceFill([
                'failure_code_iso14224' => $failureCode,
                'root_cause_analysis' => $data['root_cause_analysis'] ?? $workOrder->root_cause_analysis,
                'resolution_notes' => $data['resolution_notes'] ?? $workOrder->resolution_notes,
                'internal_labor_hours' => $hours,
                'internal_labor_cost' => $laborCost,
                'external_vendor_cost' => (float) ($data['external_vendor_cost'] ?? $workOrder->external_vendor_cost),
                'spare_parts_total_cost' => $this->partsCost($workOrder),
                'machine_restarted_at' => $restartedAt,
                'actual_downtime_minutes' => $workOrder->machine_stopped_at !== null ? $this->math->downtimeMinutes($workOrder->machine_stopped_at, $restartedAt) : 0,
                'operator_signature_hash' => $this->signature((string) $workOrder->id, 'operator', (string) $data['operator_signature'], $userId, $now),
                'technician_signature_hash' => $this->signature((string) $workOrder->id, 'technician', (string) $data['technician_signature'], $userId, $now),
                'completed_at' => $now,
                'updated_by' => $userId,
            ])->save();

            $entry = $this->register->recordFromWorkOrder($workOrder, $asset, $data, $userId, $userName);

            if ($entry->outcome->blocksOperation()) {
                $asset->forceFill(['status' => AssetStatus::UnderMaintenance, 'updated_by' => $userId])->save();
            } else {
                $this->capacity->releaseForWorkOrder((string) $workOrder->id, $restartedAt);
                $this->releaseHeldBlocks($asset, $restartedAt);
                $asset->forceFill(['status' => $this->restoredStatus($asset), 'updated_by' => $userId])->save();
            }

            $this->acknowledgeIotMetric($workOrder, $asset);
            $this->kpis->recalculate($asset);
        });

        $this->spares->checkLowStock(array_values(array_unique($consumedItems)));
        event(new WorkOrderCompleted((string) $workOrder->id, (string) $workOrder->asset_id, $workOrder->maintenance_type->value, $workOrder->actual_downtime_minutes));

        return $workOrder;
    }

    public function verifyClose(string $id, ?string $userId): EamWorkOrder
    {
        return $this->locked($id, function (EamWorkOrder $workOrder) use ($userId): void {
            $this->move($workOrder, WorkOrderStatus::VerifiedClosed);
            $workOrder->forceFill(['verified_at' => CarbonImmutable::now(), 'updated_by' => $userId])->save();
        });
    }

    public function cancel(string $id, ?string $reason, ?string $userId): EamWorkOrder
    {
        return $this->locked($id, function (EamWorkOrder $workOrder) use ($reason, $userId): void {
            $this->move($workOrder, WorkOrderStatus::Cancelled);
            $now = CarbonImmutable::now();

            $workOrder->forceFill(['cancelled_at' => $now, 'cancel_reason' => $reason, 'updated_by' => $userId])->save();
            EamWorkOrderPart::query()->where('work_order_id', $workOrder->id)->whereNull('stock_movement_id')->update(['reserved_qty' => 0]);
            $this->capacity->releaseForWorkOrder((string) $workOrder->id, $now);

            $asset = EamAsset::query()->lockForUpdate()->findOrFail($workOrder->asset_id);
            $asset->forceFill(['status' => $this->restoredStatus($asset), 'updated_by' => $userId])->save();
        });
    }

    /**
     * @param  callable(EamWorkOrder): void  $action
     */
    private function locked(string $id, callable $action): EamWorkOrder
    {
        DB::transaction(function () use ($id, $action): void {
            $action(EamWorkOrder::query()->lockForUpdate()->findOrFail($id));
        });

        return $this->find($id);
    }

    private function move(EamWorkOrder $workOrder, WorkOrderStatus $to): void
    {
        if (! $workOrder->status->canMoveTo($to)) {
            throw EamRuleViolation::because('invalid_transition', ['from' => $workOrder->status->value, 'to' => $to->value], 409);
        }

        $workOrder->status = $to;
    }

    private function assertLotoGate(EamWorkOrder $workOrder): void
    {
        if ($workOrder->requires_loto && ! $workOrder->safety_permit_signed) {
            throw EamRuleViolation::because('loto_permit_required');
        }
    }

    private function partsCost(EamWorkOrder $workOrder): float
    {
        return round((float) $workOrder->parts()->get()->sum(static fn (EamWorkOrderPart $part): float => $part->consumed_qty * $part->unit_cost), 2);
    }

    /**
     * Status of the asset when no work order holds it down: a corrective order still open keeps it stopped, a running work keeps it under maintenance, and
     * so does an inspection that blocked it.
     */
    private function restoredStatus(EamAsset $asset): AssetStatus
    {
        if ($asset->status === AssetStatus::Decommissioned) {
            return AssetStatus::Decommissioned;
        }

        $base = EamWorkOrder::query()->where('asset_id', $asset->id);

        if ((clone $base)->where('maintenance_type', MaintenanceType::CorrectiveBreakdown->value)->whereIn('status', $this->openStatuses())->exists()) {
            return AssetStatus::BreakdownStopped;
        }

        if ((clone $base)->whereIn('status', [WorkOrderStatus::InProgress->value, WorkOrderStatus::PendingParts->value])->exists()) {
            return AssetStatus::UnderMaintenance;
        }

        $last = EamRegisterEntry::query()->where('asset_id', $asset->id)->orderByDesc('id')->first();

        return $last instanceof EamRegisterEntry && $last->outcome === InspectionOutcome::NonCompliantBlocked ? AssetStatus::UnderMaintenance : AssetStatus::Operational;
    }

    /**
     * The predictive order of an IoT plan consumes the reading that raised it: the metric is cleared from the asset, so the plan fires again only on a new
     * reading above the threshold (no new order the moment this one is completed).
     */
    private function acknowledgeIotMetric(EamWorkOrder $workOrder, EamAsset $asset): void
    {
        if ($workOrder->plan_id === null || $workOrder->plan->trigger_type !== TriggerType::IotThreshold || $workOrder->plan->iot_metric_key === null) {
            return;
        }

        $metrics = $asset->iot_metrics_json ?? [];
        unset($metrics[$workOrder->plan->iot_metric_key]);
        $asset->forceFill(['iot_metrics_json' => $metrics === [] ? null : $metrics])->save();
    }

    /**
     * Releases the capacity blocks that stayed open because an earlier inspection of the asset blocked it.
     */
    private function releaseHeldBlocks(EamAsset $asset, CarbonImmutable $at): void
    {
        $held = EamWorkOrder::query()->where('asset_id', $asset->id)->whereIn('status', [WorkOrderStatus::Completed->value, WorkOrderStatus::VerifiedClosed->value])->pluck('id');

        foreach ($held as $workOrderId) {
            $this->capacity->releaseForWorkOrder((string) $workOrderId, $at);
        }
    }

    private function signature(string $workOrderId, string $role, string $signature, ?string $userId, CarbonImmutable $at): string
    {
        return hash('sha256', implode('|', [$workOrderId, $role, $signature, (string) $userId, $at->toIso8601String()]));
    }

    /**
     * @return list<string>
     */
    private function openStatuses(): array
    {
        return array_values(array_map(static fn (WorkOrderStatus $status): string => $status->value, array_filter(WorkOrderStatus::cases(), static fn (WorkOrderStatus $status): bool => $status->isOpen())));
    }

    /**
     * Adds the names of the technician, the vendor and the spare parts, the live downtime and the LOTO steps to the orders.
     *
     * @param  list<EamWorkOrder>  $workOrders
     */
    private function decorateMany(array $workOrders): void
    {
        $users = $this->lookups->userNames(array_map(static fn (EamWorkOrder $order): ?string => $order->assigned_technician_id, $workOrders));
        $vendors = $this->lookups->supplierNames(array_map(static fn (EamWorkOrder $order): ?string => $order->external_vendor_id, $workOrders));
        $itemIds = [];

        foreach ($workOrders as $order) {
            foreach ($order->parts as $part) {
                $itemIds[] = (string) $part->warehouse_item_id;
            }
        }

        $items = $this->stock->describe(array_values(array_unique($itemIds)));

        foreach ($workOrders as $order) {
            $order->setAttribute('assigned_technician_name', $order->assigned_technician_id !== null ? ($users[$order->assigned_technician_id] ?? null) : null);
            $order->setAttribute('external_vendor_name', $order->external_vendor_id !== null ? ($vendors[$order->external_vendor_id] ?? null) : null);
            $order->setAttribute('running_downtime_minutes', $this->runningDowntime($order));

            foreach ($order->parts as $part) {
                $part->setAttribute('name', $items[(string) $part->warehouse_item_id]['name'] ?? null);
                $part->setAttribute('sku', $items[(string) $part->warehouse_item_id]['sku'] ?? null);
            }
        }
    }

    /**
     * Minutes the machine has been down so far for a breakdown that has not been restarted (the stored downtime otherwise).
     */
    private function runningDowntime(EamWorkOrder $order): int
    {
        if ($order->machine_stopped_at === null) {
            return 0;
        }

        if ($order->machine_restarted_at !== null || $order->status->isFinal() || $order->status === WorkOrderStatus::Completed) {
            return $order->actual_downtime_minutes;
        }

        return $this->math->downtimeMinutes($order->machine_stopped_at, CarbonImmutable::now());
    }
}
