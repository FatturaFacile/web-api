<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Queries;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Modules\GeneralLedger\Models\CostCenter;
use Modules\JobCostAllocation\Application\Contracts\JobCostSource;
use Modules\JobCostAllocation\Domain\Enums\CostTier;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Models\AllocationDriverWeight;
use Modules\JobCostAllocation\Models\CostAllocationPool;
use Modules\JobCostAllocation\Models\IndirectHourReconciliation;
use Modules\JobCostAllocation\Models\JobCostAllocationRun;
use Modules\JobCostAllocation\Models\JobIndirectCostPosting;

/** Simple reads of the module: pools, runs, reconciliation lines, postings, manual driver bases and the lookups of the configurator. */
final class JobCostReadModel
{
    public function __construct(private readonly JobCostSource $source) {}

    /**
     * @param  array<string, mixed>  $filters
     */
    public function pools(array $filters, int $perPage): LengthAwarePaginator
    {
        return CostAllocationPool::query()
            ->when($filters['cost_tier'] ?? null, static fn ($query, string $tier) => $query->where('cost_tier', $tier))
            ->when(($filters['is_active'] ?? null) !== null, static fn ($query) => $query->where('is_active', (bool) $filters['is_active']))
            ->orderBy('code')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function runs(array $filters, int $perPage): LengthAwarePaginator
    {
        return JobCostAllocationRun::query()
            ->when($filters['run_status'] ?? null, static fn ($query, string $status) => $query->where('status', $status))
            ->when($filters['year'] ?? null, static fn ($query, int|string $year) => $query->where('period_year', (int) $year))
            ->when($filters['month'] ?? null, static fn ($query, int|string $month) => $query->where('period_month', (int) $month))
            ->orderByDesc('period_year')->orderByDesc('period_month')->orderByDesc('created_at')
            ->paginate($perPage);
    }

    public function run(string $runId): JobCostAllocationRun
    {
        return JobCostAllocationRun::query()->findOrFail($runId);
    }

    /** @return Collection<int, IndirectHourReconciliation> */
    public function reconciliation(string $runId): Collection
    {
        $run = $this->run($runId);

        return IndirectHourReconciliation::query()->where('run_id', $run->id)->orderByDesc('indirect_hours')->get();
    }

    /** @return Collection<int, JobIndirectCostPosting> */
    public function postings(string $runId): Collection
    {
        $run = $this->run($runId);

        return JobIndirectCostPosting::query()->where('run_id', $run->id)->orderBy('project_id')->orderBy('created_at')->get();
    }

    /**
     * @return list<array{project_id: string, raw_base_value: string, weight_percentage: string}>
     */
    public function manualWeights(string $poolId, int $year, int $month): array
    {
        return AllocationDriverWeight::query()
            ->whereNull('run_id')->where('pool_id', $poolId)->where('period_year', $year)->where('period_month', $month)
            ->get()
            ->map(static fn (AllocationDriverWeight $row): array => ['project_id' => $row->project_id, 'raw_base_value' => (string) $row->raw_base_value, 'weight_percentage' => (string) $row->weight_percentage])
            ->values()->all();
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function jobs(int $year, int $month): array
    {
        $from = CarbonImmutable::create($year, $month, 1)->startOfDay();

        return array_map(static fn ($job): array => $job->toArray(), $this->source->activeJobs($from, $from->endOfMonth()->startOfDay()));
    }

    /**
     * @return array{cost_centers: list<array{id: string, code: string, name: string}>, drivers: list<array{value: string, is_manual: bool}>, cost_tiers: list<string>}
     */
    public function lookups(): array
    {
        return [
            'cost_centers' => CostCenter::query()->orderBy('code')->get(['id', 'code', 'name'])
                ->map(static fn (CostCenter $center): array => ['id' => (string) $center->id, 'code' => (string) $center->code, 'name' => (string) $center->name])->values()->all(),
            'drivers' => array_map(static fn (DriverType $driver): array => ['value' => $driver->value, 'is_manual' => $driver->isManual()], DriverType::cases()),
            'cost_tiers' => CostTier::values(),
        ];
    }
}
