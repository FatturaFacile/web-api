<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\AssetManagement\Services\MaintenanceManagementService;
use Modules\QualityMaintenance\Domain\Services\ConditionEvaluator;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;
use Modules\QualityMaintenance\Models\WorkOrderDetail;
use Modules\QualityMaintenance\Services\Concerns\ScopedToTenant;

/**
 * Condition monitoring: readings are evaluated against the rule of their parameter (warning and critical thresholds, direction above or below). A warning or
 * critical reading puts an operational asset in the degraded status; a critical reading of a rule with auto_work_order opens a predictive work order (priority
 * high) unless the rule already has an open work order or was triggered less than cooldown_hours ago. A normal reading lets a degraded asset go back to
 * operational when no other active rule of the asset is in warning or critical.
 */
final readonly class ConditionMonitoringService
{
    use ScopedToTenant;

    public function __construct(
        private ConditionEvaluator $evaluator,
        private WorkOrderService $workOrders,
        private PlantStatusService $plantStatus,
        private QmcDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginateRules(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ConditionRule::query()->with('asset:id,asset_number,name');

        if (! empty($filters['asset_id'])) {
            $query->where('asset_id', $filters['asset_id']);
        }

        if (array_key_exists('is_active', $filters) && $filters['is_active'] !== null && $filters['is_active'] !== '') {
            $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN));
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(name) LIKE ?', [$term])->orWhereRaw('LOWER(parameter_code) LIKE ?', [$term]));
        }

        return $query->orderBy('name')->paginate($perPage);
    }

    public function findRule(string $id): ConditionRule
    {
        return ConditionRule::query()->with('asset:id,asset_number,name')->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createRule(array $data): ConditionRule
    {
        return DB::transaction(function () use ($data): ConditionRule {
            FixedAsset::query()->findOrFail($data['asset_id']);
            $this->assertPlan($data['plan_id'] ?? null, (string) $data['asset_id']);
            $this->assertThresholds((string) $data['direction'], (float) $data['warning_threshold'], (float) $data['critical_threshold']);

            $rule = ConditionRule::create(array_intersect_key($data, array_flip([
                'asset_id', 'name', 'parameter_code', 'unit', 'direction', 'warning_threshold', 'critical_threshold', 'plan_id', 'auto_work_order', 'cooldown_hours', 'is_active',
            ])) + ['tenant_id' => $this->tenantId()]);

            return $this->findRule((string) $rule->id);
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function updateRule(ConditionRule $rule, array $data): ConditionRule
    {
        return DB::transaction(function () use ($rule, $data): ConditionRule {
            $locked = ConditionRule::query()->whereKey($rule->id)->lockForUpdate()->firstOrFail();
            $changes = array_intersect_key($data, array_flip(['name', 'parameter_code', 'unit', 'direction', 'warning_threshold', 'critical_threshold', 'plan_id', 'auto_work_order', 'cooldown_hours', 'is_active']));
            $this->assertPlan($changes['plan_id'] ?? null, (string) $locked->asset_id);
            $this->assertThresholds(
                (string) ($changes['direction'] ?? $locked->direction),
                (float) ($changes['warning_threshold'] ?? $locked->warning_threshold),
                (float) ($changes['critical_threshold'] ?? $locked->critical_threshold),
            );
            $locked->update($changes);

            return $this->findRule((string) $locked->id);
        });
    }

    public function deleteRule(ConditionRule $rule): void
    {
        $rule->delete();
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function paginateReadings(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = ConditionReading::query()->with('rule:id,name,parameter_code,unit');

        foreach (['asset_id', 'rule_id', 'status', 'source'] as $column) {
            if (! empty($filters[$column])) {
                $query->where($column, $filters[$column]);
            }
        }

        if (! empty($filters['from'])) {
            $query->where('read_at', '>=', $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->where('read_at', '<=', $filters['to']);
        }

        return $query->orderByDesc('read_at')->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * Stores and evaluates a batch of readings atomically (a single reading is a batch of one).
     *
     * @param  list<array<string, mixed>>  $readings
     * @return Collection<int, ConditionReading>
     */
    public function record(array $readings, ?string $actorId): Collection
    {
        return DB::transaction(function () use ($readings, $actorId): Collection {
            $stored = new Collection;

            foreach ($readings as $input) {
                $stored->push($this->recordOne($input, $actorId));
            }

            return ConditionReading::query()->with('rule:id,name,parameter_code,unit')->whereIn('id', $stored->pluck('id'))->orderBy('read_at')->get();
        });
    }

    /**
     * @param  array<string, mixed>  $input
     */
    private function recordOne(array $input, ?string $actorId): ConditionReading
    {
        $rule = ConditionRule::query()->whereKey($input['rule_id'])->lockForUpdate()->firstOrFail();

        if (! $rule->is_active) {
            throw $this->dictionary->invalid('rule_id', 'rule_inactive');
        }

        $status = $this->evaluator->evaluate((float) $input['value'], (string) $rule->direction, (float) $rule->warning_threshold, (float) $rule->critical_threshold);

        $reading = ConditionReading::create([
            'tenant_id' => $this->tenantId(),
            'asset_id' => $rule->asset_id,
            'rule_id' => $rule->id,
            'value' => $input['value'],
            'read_at' => $input['read_at'] ?? now(),
            'status' => $status,
            'source' => $input['source'] ?? 'manual',
        ]);

        $profile = $this->plantStatus->ensureProfile((string) $rule->asset_id);

        if ($status !== ConditionEvaluator::Normal && $profile->operational_status === 'operational') {
            $profile->update(['operational_status' => 'degraded']);
        }

        if ($status === ConditionEvaluator::Critical && $rule->auto_work_order && $this->mayOpenWorkOrder($rule)) {
            $workOrder = $this->workOrders->createFromCondition($rule, $reading, $actorId);
            $reading->update(['work_order_id' => $workOrder->id]);
            $rule->update(['last_triggered_at' => now()]);
        }

        if ($status === ConditionEvaluator::Normal && $profile->operational_status === 'degraded') {
            $this->plantStatus->refresh((string) $rule->asset_id);
        }

        return $reading;
    }

    private function mayOpenWorkOrder(ConditionRule $rule): bool
    {
        $open = WorkOrderDetail::query()->where('condition_rule_id', $rule->id)
            ->whereIn('work_order_id', MaintenanceWorkOrder::query()->select('id')->whereIn('status', MaintenanceManagementService::OpenStatuses))
            ->exists();

        if ($open) {
            return false;
        }

        return $rule->last_triggered_at === null || $rule->last_triggered_at->copy()->addHours((int) $rule->cooldown_hours)->isPast();
    }

    private function assertThresholds(string $direction, float $warning, float $critical): void
    {
        if (! $this->evaluator->thresholdsAreCoherent($direction, $warning, $critical)) {
            throw $this->dictionary->invalid('critical_threshold', 'thresholds_incoherent', ['direction' => $direction]);
        }
    }

    private function assertPlan(?string $planId, string $assetId): void
    {
        if ($planId !== null && ! MaintenancePlan::query()->whereKey($planId)->where('asset_id', $assetId)->exists()) {
            throw $this->dictionary->invalid('plan_id', 'plan_not_of_asset');
        }
    }
}
