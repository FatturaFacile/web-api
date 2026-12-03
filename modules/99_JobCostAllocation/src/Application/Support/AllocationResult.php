<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Support;

use Modules\JobCostAllocation\Domain\Enums\PostingType;
use Modules\JobCostAllocation\Domain\ValueObjects\HoursReconciliationLine;
use Modules\JobCostAllocation\Domain\ValueObjects\ThreeLevelMargins;

/** Everything one month of allocation produces, before anything is written: the spread of every pool, the hours reconciliation and the margins of every job. */
final readonly class AllocationResult
{
    /**
     * @param  list<JobInfo>  $jobs
     * @param  list<PoolAllocation>  $allocations  the pools followed by the indirect labour
     * @param  list<HoursReconciliationLine>  $reconciliation
     * @param  array<string, array{standard: ThreeLevelMargins, actual: ThreeLevelMargins, progress: numeric-string}>  $margins  per job
     * @param  numeric-string  $totalIndirectHours
     */
    public function __construct(
        public int $year,
        public int $month,
        public array $jobs,
        public array $allocations,
        public array $reconciliation,
        public string $totalIndirectHours,
        public array $margins,
    ) {}

    /** @return numeric-string */
    public function totalPoolAmount(): string
    {
        return $this->sumAllocations(static fn (PoolAllocation $allocation): bool => $allocation->poolId !== null, static fn (PoolAllocation $allocation): string => $allocation->poolAmount);
    }

    /** @return numeric-string */
    public function totalIndirectLaborAmount(): string
    {
        return $this->sumAllocations(static fn (PoolAllocation $allocation): bool => $allocation->poolId === null, static fn (PoolAllocation $allocation): string => $allocation->poolAmount);
    }

    /** @return numeric-string */
    public function totalAllocatedAmount(): string
    {
        return $this->sumAllocations(static fn (): bool => true, static fn (PoolAllocation $allocation): string => $allocation->allocatedTotal());
    }

    /**
     * Pools that carry an amount but could not be spread (no eligible job or every driver base zero).
     *
     * @return list<PoolAllocation>
     */
    public function unallocatedPools(): array
    {
        return array_values(array_filter(
            $this->allocations,
            static fn (PoolAllocation $allocation): bool => ! $allocation->isAllocated() && bccomp($allocation->poolAmount, '0', 2) !== 0,
        ));
    }

    /** @return numeric-string */
    public function allocatedTo(string $projectId, PostingType $type): string
    {
        $total = '0.00';

        foreach ($this->allocations as $allocation) {
            if ($allocation->postingType === $type) {
                $total = bcadd($total, $allocation->amounts[$projectId] ?? '0.00', 2);
            }
        }

        return $total;
    }

    /**
     * @return array<string, mixed>
     */
    public function toPreview(Sankey $sankey): array
    {
        $jobs = [];

        foreach ($this->jobs as $job) {
            $margin = $this->margins[$job->id] ?? null;

            $jobs[] = $job->toArray() + [
                'progress_percentage' => $margin['progress'] ?? '0.0000',
                'allocated' => [
                    'indirect_labor' => $this->allocatedTo($job->id, PostingType::IndirectLabor),
                    'industrial_overhead' => $this->allocatedTo($job->id, PostingType::IndustrialOverhead),
                    'general_admin' => $this->allocatedTo($job->id, PostingType::GeneralAdmin),
                ],
                'standard' => $margin === null ? null : self::marginsToArray($margin['standard']),
                'actual' => $margin === null ? null : self::marginsToArray($margin['actual']),
            ];
        }

        return [
            'period' => ['year' => $this->year, 'month' => $this->month],
            'totals' => [
                'pool_amount' => $this->totalPoolAmount(),
                'indirect_labor_amount' => $this->totalIndirectLaborAmount(),
                'allocated_amount' => $this->totalAllocatedAmount(),
                'indirect_hours' => $this->totalIndirectHours,
                'jobs' => count($this->jobs),
            ],
            'warnings' => array_values(array_unique(array_merge(...array_map(static fn (PoolAllocation $allocation): array => $allocation->warnings, $this->allocations) ?: [[]]))),
            'jobs' => $jobs,
            'pools' => array_map(static fn (PoolAllocation $allocation): array => $allocation->toArray(), $this->allocations),
            'reconciliation' => array_map(static fn (HoursReconciliationLine $line): array => [
                'employee_id' => $line->employeeId,
                'department_id' => $line->departmentId,
                'payroll_hours' => $line->payrollHours,
                'direct_hours' => $line->directHours,
                'indirect_hours' => $line->indirectHours,
                'overbooked_hours' => $line->overbookedHours,
                'hourly_cost_rate' => $line->hourlyCostRate,
                'indirect_cost' => $line->indirectCost,
            ], $this->reconciliation),
            'sankey' => $sankey->toArray(),
        ];
    }

    /**
     * @return array<string, string|null>
     */
    public static function marginsToArray(ThreeLevelMargins $margins): array
    {
        return [
            'revenue' => $margins->figures->revenue,
            'direct_materials' => $margins->figures->directMaterials,
            'direct_labor' => $margins->figures->directLabor,
            'subcontracting' => $margins->figures->subcontracting,
            'direct_costs' => $margins->directCosts,
            'first_margin' => $margins->firstMargin,
            'indirect_labor' => $margins->figures->indirectLabor,
            'industrial_overhead' => $margins->figures->industrialOverhead,
            'second_margin' => $margins->secondMargin,
            'general_admin' => $margins->figures->generalAdmin,
            'third_margin' => $margins->thirdMargin,
            'first_margin_pct' => $margins->firstMarginPct,
            'second_margin_pct' => $margins->secondMarginPct,
            'third_margin_pct' => $margins->thirdMarginPct,
        ];
    }

    /**
     * @param  callable(PoolAllocation): bool  $filter
     * @param  callable(PoolAllocation): string  $amount
     * @return numeric-string
     */
    private function sumAllocations(callable $filter, callable $amount): string
    {
        $total = '0.00';

        foreach ($this->allocations as $allocation) {
            if ($filter($allocation)) {
                $total = bcadd($total, $amount($allocation), 2);
            }
        }

        return $total;
    }
}
