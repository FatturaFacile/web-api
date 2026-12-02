<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\JobCostAllocation\Application\Commands\ConfigureDriverWeightsCommand;
use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;
use Modules\JobCostAllocation\Domain\Services\DriverWeightNormalizer;
use Modules\JobCostAllocation\Models\AllocationDriverWeight;
use Modules\JobCostAllocation\Models\CostAllocationPool;

/**
 * Stores the manual driver bases of a pool for one period and returns the normalised weights, so that the configurator can show the live 100% check.
 * The bases are replaced as a whole: a job that is not in the list loses its base.
 */
final class DriverWeightsHandler
{
    public function __construct(private readonly DriverWeightNormalizer $normalizer) {}

    /**
     * @return array{weights: list<array{project_id: string, raw_base_value: string, weight_percentage: string}>, total_percentage: string, is_normalised: bool}
     */
    public function handle(ConfigureDriverWeightsCommand $command): array
    {
        $pool = CostAllocationPool::query()->findOrFail($command->poolId);

        if (! $pool->driver_type->isManual() && $pool->fallback_driver_type?->isManual() !== true) {
            throw JobCostAllocationRuleViolation::because('driver_is_not_manual', ['driver' => $pool->driver_type->value]);
        }

        $driver = $pool->driver_type->isManual() ? $pool->driver_type : $pool->fallback_driver_type;
        $bases = [];

        foreach ($command->bases as $row) {
            $value = bcadd((string) $row['raw_base_value'], '0', 4);

            if (bccomp($value, '0', 4) < 0) {
                throw JobCostAllocationRuleViolation::because('negative_driver_base');
            }

            $bases[$row['project_id']] = $value;
        }

        $weights = $this->hasPositive($bases) ? $this->normalizer->normalize($bases) : array_fill_keys(array_keys($bases), '0.000000');

        DB::transaction(function () use ($command, $pool, $driver, $bases, $weights): void {
            AllocationDriverWeight::query()
                ->whereNull('run_id')->where('pool_id', $pool->id)->where('period_year', $command->year)->where('period_month', $command->month)
                ->forceDelete();

            foreach ($bases as $projectId => $base) {
                AllocationDriverWeight::query()->create([
                    'run_id' => null,
                    'pool_id' => $pool->id,
                    'project_id' => $projectId,
                    'period_year' => $command->year,
                    'period_month' => $command->month,
                    'driver_type' => $driver->value,
                    'raw_base_value' => $base,
                    'weight_percentage' => $weights[$projectId],
                    'is_manual_override' => true,
                    'created_by' => $command->userId,
                ]);
            }
        });

        $result = [];

        foreach ($bases as $projectId => $base) {
            $result[] = ['project_id' => $projectId, 'raw_base_value' => $base, 'weight_percentage' => $weights[$projectId]];
        }

        $total = '0';

        foreach ($weights as $weight) {
            $total = bcadd($total, $weight, 6);
        }

        return ['weights' => $result, 'total_percentage' => $total, 'is_normalised' => $this->normalizer->sumsToHundred($weights)];
    }

    /**
     * @param  array<string, numeric-string>  $bases
     */
    private function hasPositive(array $bases): bool
    {
        foreach ($bases as $base) {
            if (bccomp($base, '0', 4) > 0) {
                return true;
            }
        }

        return false;
    }
}
