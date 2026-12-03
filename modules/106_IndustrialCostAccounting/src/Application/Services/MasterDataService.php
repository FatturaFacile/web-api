<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;
use Modules\IndustrialCostAccounting\Domain\Services\ActivityCostMath;
use Modules\IndustrialCostAccounting\Models\AbcActivityPool;
use Modules\IndustrialCostAccounting\Models\CostAllocationDriver;
use Modules\IndustrialCostAccounting\Models\CostCenterDriverMatrix;
use Modules\IndustrialCostAccounting\Models\IndustrialCostCenter;

/**
 * Cost centers, drivers, driver matrix cells and activity pools of the tenant.
 */
final class MasterDataService
{
    public function __construct(private readonly ErpDriverCollectorService $collector) {}

    /**
     * @return Collection<int, IndustrialCostCenter>
     */
    public function centers(): Collection
    {
        return IndustrialCostCenter::query()->orderBy('allocation_order')->orderBy('code')->get();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function saveCenter(?string $id, array $data, ?string $userId): IndustrialCostCenter
    {
        $center = $id === null ? new IndustrialCostCenter(['created_by' => $userId]) : IndustrialCostCenter::query()->findOrFail($id);

        if (isset($data['parent_id']) && $id !== null && $this->wouldCycle($id, (string) $data['parent_id'])) {
            throw IndustrialCostException::unprocessable('cost_center_cycle');
        }

        $center->fill($data)->save();

        return $center;
    }

    public function deleteCenter(string $id): void
    {
        $center = IndustrialCostCenter::query()->findOrFail($id);

        if (IndustrialCostCenter::query()->where('parent_id', $id)->exists()) {
            throw IndustrialCostException::conflict('cost_center_has_children');
        }

        if (DB::table('cost_center_period_results')->where('cost_center_id', $id)->whereNull('deleted_at')->exists()) {
            throw IndustrialCostException::conflict('cost_center_in_use');
        }

        $center->delete();
    }

    /**
     * @return Collection<int, CostAllocationDriver>
     */
    public function drivers(): Collection
    {
        return CostAllocationDriver::query()->orderBy('code')->get();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function saveDriver(?string $id, array $data, ?string $userId): CostAllocationDriver
    {
        $driver = $id === null ? new CostAllocationDriver(['created_by' => $userId]) : CostAllocationDriver::query()->findOrFail($id);

        if ($driver->exists && $driver->tenant_id === null) {
            throw IndustrialCostException::conflict('global_driver_read_only');
        }

        $driver->fill($data)->save();

        return $driver;
    }

    /**
     * @return Collection<int, CostCenterDriverMatrix>
     */
    public function matrix(int $year, int $month): Collection
    {
        return CostCenterDriverMatrix::query()->where('period_year', $year)->where('period_month', $month)->with(['source', 'target', 'driver'])->get();
    }

    /**
     * Upserts the cells of a period; a cell without quantity and percentage is removed.
     *
     * @param  list<array<string, mixed>>  $cells
     * @return Collection<int, CostCenterDriverMatrix>
     */
    public function saveMatrix(int $year, int $month, array $cells, ?string $userId): Collection
    {
        DB::transaction(function () use ($year, $month, $cells, $userId): void {
            foreach ($cells as $cell) {
                if ($cell['source_cost_center_id'] === $cell['target_cost_center_id']) {
                    throw IndustrialCostException::unprocessable('matrix_self_allocation');
                }

                $key = [
                    'period_year' => $year, 'period_month' => $month,
                    'source_cost_center_id' => $cell['source_cost_center_id'], 'target_cost_center_id' => $cell['target_cost_center_id'],
                    'driver_id' => $cell['driver_id'] ?? null,
                ];
                $existing = CostCenterDriverMatrix::query()->where($key)->first();
                $quantity = (float) ($cell['driver_quantity'] ?? 0);
                $percentage = $cell['allocation_percentage'] ?? null;

                if ($quantity <= 0.0 && $percentage === null) {
                    $existing?->delete();

                    continue;
                }

                $values = ['driver_quantity' => $quantity, 'allocation_percentage' => $percentage, 'is_override' => (bool) ($cell['is_override'] ?? true)];

                if ($existing === null) {
                    CostCenterDriverMatrix::query()->create($key + $values + ['created_by' => $userId]);
                } else {
                    $existing->update($values);
                }
            }
        });

        return $this->matrix($year, $month);
    }

    /**
     * Pulls the driver volumes of the ERP modules into the activity pools of the period.
     *
     * @return array{synced_pools: int}
     */
    public function syncDrivers(int $year, int $month): array
    {
        return ['synced_pools' => $this->collector->syncPools($year, $month)];
    }

    /**
     * @return Collection<int, AbcActivityPool>
     */
    public function pools(): Collection
    {
        return AbcActivityPool::query()->with(['driver', 'costCenter'])->orderBy('code')->get();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function savePool(?string $id, array $data, ?string $userId): AbcActivityPool
    {
        $pool = $id === null ? new AbcActivityPool(['created_by' => $userId]) : AbcActivityPool::query()->findOrFail($id);
        $pool->fill($data);
        $pool->calculated_rate_per_driver_unit = (string) ActivityCostMath::poolRate((float) $pool->total_activity_cost, (float) $pool->total_driver_volume);
        $pool->save();

        return $pool->load(['driver', 'costCenter']);
    }

    public function deletePool(string $id): void
    {
        AbcActivityPool::query()->findOrFail($id)->delete();
    }

    private function wouldCycle(string $id, string $parentId): bool
    {
        $guard = 0;

        while ($parentId !== '' && $guard++ < 100) {
            if ($parentId === $id) {
                return true;
            }

            $parentId = (string) IndustrialCostCenter::query()->whereKey($parentId)->value('parent_id');
        }

        return false;
    }
}
