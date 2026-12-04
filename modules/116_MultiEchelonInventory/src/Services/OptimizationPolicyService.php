<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Services;

use Illuminate\Support\Facades\DB;
use Modules\MultiEchelonInventory\Domain\Services\AbcXyzClassifier;
use Modules\MultiEchelonInventory\Domain\ValueObjects\PolicyDefaults;
use Modules\MultiEchelonInventory\Models\InventoryOptimizationPolicy;

/**
 * The optimization policies of the active company: one default (no warehouse) and an optional override per warehouse. The default is created
 * with the template values the first time it is read; a warehouse without its own active policy follows the default.
 */
final class OptimizationPolicyService
{
    /**
     * @var list<string>
     */
    private const array FIELDS = [
        'abc_criterion', 'abc_a_pct', 'abc_b_pct', 'abc_c_pct', 'lookback_months', 'xyz_x_max_cv', 'xyz_y_max_cv', 'intermittent_zero_ratio', 'croston_alpha',
        'service_levels', 'excess_stock_days', 'ordering_cost', 'holding_cost_rate_pct', 'review_period_days', 'default_lead_time_days', 'is_active',
    ];

    public function defaultPolicy(): InventoryOptimizationPolicy
    {
        $policy = InventoryOptimizationPolicy::query()->whereNull('warehouse_id')->first();

        return $policy ?? InventoryOptimizationPolicy::query()->create(PolicyDefaults::attributes() + ['warehouse_id' => null]);
    }

    /**
     * The policy that applies to a warehouse: its own when active, otherwise the default.
     */
    public function forWarehouse(?string $warehouseId): InventoryOptimizationPolicy
    {
        if ($warehouseId !== null) {
            $own = InventoryOptimizationPolicy::query()->where('warehouse_id', $warehouseId)->where('is_active', true)->first();

            if ($own !== null) {
                return $own;
            }
        }

        return $this->defaultPolicy();
    }

    /**
     * @return array{default: InventoryOptimizationPolicy, warehouses: list<InventoryOptimizationPolicy>}
     */
    public function all(): array
    {
        return [
            'default' => $this->defaultPolicy(),
            'warehouses' => InventoryOptimizationPolicy::query()->whereNotNull('warehouse_id')->orderBy('created_at')->get()->all(),
        ];
    }

    /**
     * Creates or changes the default policy (no warehouse) or the policy of one warehouse. Service levels not given keep their value.
     *
     * @param  array<string, mixed>  $data
     */
    public function save(array $data, ?string $warehouseId, ?string $userId): InventoryOptimizationPolicy
    {
        return DB::transaction(function () use ($data, $warehouseId, $userId): InventoryOptimizationPolicy {
            $policy = $warehouseId === null
                ? $this->defaultPolicy()
                : (InventoryOptimizationPolicy::query()->where('warehouse_id', $warehouseId)->first() ?? InventoryOptimizationPolicy::query()->make(PolicyDefaults::attributes() + ['warehouse_id' => $warehouseId]));

            $values = array_intersect_key($data, array_flip(self::FIELDS));
            if (isset($values['service_levels'])) {
                $values['service_levels'] = $this->mergeServiceLevels($policy->service_levels ?? PolicyDefaults::SERVICE_LEVELS, (array) $values['service_levels']);
            }

            $policy->fill($values);
            $policy->setAttribute($policy->exists ? 'updated_by' : 'created_by', $userId);
            $policy->save();

            return $policy->refresh();
        });
    }

    /**
     * Stores the service levels of a simulation into a policy (the "Apply simulation" step); the rest of the policy is untouched.
     *
     * @param  array<string, float|int|string>  $serviceLevels
     */
    public function applyServiceLevels(array $serviceLevels, ?string $warehouseId, ?string $userId): InventoryOptimizationPolicy
    {
        return $this->save(['service_levels' => $serviceLevels], $warehouseId, $userId);
    }

    /**
     * @param  array<string, mixed>  $current
     * @param  array<string, mixed>  $incoming
     * @return array<string, float>
     */
    private function mergeServiceLevels(array $current, array $incoming): array
    {
        $merged = [];
        foreach (AbcXyzClassifier::quadrants() as $quadrant) {
            $merged[$quadrant] = round((float) ($incoming[$quadrant] ?? $current[$quadrant] ?? PolicyDefaults::SERVICE_LEVELS[$quadrant]), 3);
        }

        return $merged;
    }
}
