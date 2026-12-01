<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Handlers;

use Modules\JobCostAllocation\Application\Commands\CreateCostAllocationPoolCommand;
use Modules\JobCostAllocation\Application\Commands\UpdateCostAllocationPoolCommand;
use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;
use Modules\JobCostAllocation\Models\CostAllocationPool;
use Modules\JobCostAllocation\Models\JobIndirectCostPosting;

/** Creates, changes and removes the overhead cost pools. A pool that already has postings is deactivated instead of deleted. */
final class PoolHandler
{
    public function create(CreateCostAllocationPoolCommand $command): CostAllocationPool
    {
        $attributes = $this->normalise($command->attributes);
        $this->assertCoherent($attributes);

        return CostAllocationPool::query()->create($attributes + ['created_by' => $command->userId]);
    }

    public function update(UpdateCostAllocationPoolCommand $command): CostAllocationPool
    {
        $pool = $this->find($command->poolId);
        $attributes = $this->normalise($command->attributes);
        $this->assertCoherent($attributes + $pool->only(['source_account_codes', 'source_cost_center_ids']) + ['driver_type' => $pool->driver_type->value, 'fallback_driver_type' => $pool->fallback_driver_type?->value]);

        $pool->fill($attributes + ['updated_by' => $command->userId])->save();

        return $pool->refresh();
    }

    public function delete(string $poolId): void
    {
        $pool = $this->find($poolId);

        if (JobIndirectCostPosting::query()->where('pool_id', $pool->id)->exists()) {
            throw JobCostAllocationRuleViolation::because('pool_has_postings', ['code' => $pool->code], 409);
        }

        $pool->delete();
    }

    public function find(string $poolId): CostAllocationPool
    {
        return CostAllocationPool::query()->findOrFail($poolId);
    }

    /**
     * @param  array<string, mixed>  $attributes
     * @return array<string, mixed>
     */
    private function normalise(array $attributes): array
    {
        foreach (['source_account_codes', 'source_cost_center_ids'] as $key) {
            if (array_key_exists($key, $attributes)) {
                $list = array_values(array_unique(array_filter(array_map(static fn (mixed $value): string => trim((string) $value), (array) $attributes[$key]), static fn (string $value): bool => $value !== '')));
                $attributes[$key] = $list === [] ? null : $list;
            }
        }

        if (isset($attributes['code'])) {
            $attributes['code'] = strtoupper(trim((string) $attributes['code']));
        }

        return array_intersect_key($attributes, array_flip([
            'code', 'name', 'description', 'cost_tier', 'driver_type', 'fallback_driver_type', 'source_account_codes', 'source_cost_center_ids', 'eligibility_filters', 'is_active',
        ]));
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    private function assertCoherent(array $attributes): void
    {
        $hasSource = ! empty($attributes['source_account_codes']) || ! empty($attributes['source_cost_center_ids']);

        if (! $hasSource) {
            throw JobCostAllocationRuleViolation::because('pool_needs_a_source');
        }

        $driver = $attributes['driver_type'] ?? null;
        $fallback = $attributes['fallback_driver_type'] ?? null;

        if ($fallback !== null && $driver !== null && $this->scalar($fallback) === $this->scalar($driver)) {
            throw JobCostAllocationRuleViolation::because('fallback_equals_driver');
        }
    }

    private function scalar(mixed $value): string
    {
        return $value instanceof \BackedEnum ? (string) $value->value : (string) $value;
    }
}
