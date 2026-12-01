<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Services;

use Carbon\CarbonImmutable;
use Modules\JobCostAllocation\Application\Contracts\JobCostSource;
use Modules\JobCostAllocation\Application\Support\AllocationResult;
use Modules\JobCostAllocation\Application\Support\JobInfo;
use Modules\JobCostAllocation\Application\Support\PoolAllocation;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Domain\Enums\PostingType;
use Modules\JobCostAllocation\Domain\Services\DriverWeightNormalizer;
use Modules\JobCostAllocation\Domain\Services\IndirectHourReconciler;
use Modules\JobCostAllocation\Domain\Services\PennyAllocator;
use Modules\JobCostAllocation\Domain\Services\ThreeLevelMarginCalculator;
use Modules\JobCostAllocation\Domain\ValueObjects\HoursReconciliationLine;
use Modules\JobCostAllocation\Domain\ValueObjects\JobMarginFigures;
use Modules\JobCostAllocation\Domain\ValueObjects\ThreeLevelMargins;
use Modules\JobCostAllocation\Models\AllocationDriverWeight;
use Modules\JobCostAllocation\Models\CostAllocationPool;
use Modules\JobCostAllocation\Models\JobFullCostSnapshot;

/**
 * Computes one month of allocation without writing anything (what-if): reads the pool amounts, spreads each one over the eligible job orders with its
 * allocation key, reconciles the paid hours with the hours booked on jobs, spreads the indirect labour pro rata to the direct hours and derives the three level
 * margins of every job, standard against actual. Consolidation recomputes with this same engine, so a simulation and its consolidation can never diverge.
 */
final class AllocationEngine
{
    public function __construct(
        private readonly JobCostSource $source,
        private readonly PennyAllocator $allocator,
        private readonly DriverWeightNormalizer $normalizer,
        private readonly IndirectHourReconciler $reconciler,
        private readonly ThreeLevelMarginCalculator $calculator,
    ) {}

    public function compute(int $year, int $month): AllocationResult
    {
        $from = CarbonImmutable::create($year, $month, 1)->startOfDay();
        $to = $from->endOfMonth()->startOfDay();
        $jobs = $this->source->activeJobs($from, $to);

        $allocations = [];

        foreach (CostAllocationPool::query()->where('is_active', true)->orderBy('code')->get() as $pool) {
            $allocations[] = $this->allocatePool($pool, $jobs, $year, $month, $from, $to);
        }

        $reconciliation = $this->reconciler->reconcile($this->source->employeeHours($from, $to));
        $allocations[] = $this->allocateIndirectLabor($jobs, $reconciliation, $from, $to);

        return new AllocationResult(
            $year,
            $month,
            $jobs,
            $allocations,
            $reconciliation,
            $this->totalIndirectHours($reconciliation),
            $this->margins($jobs, $allocations, $year, $month, $from, $to),
        );
    }

    /**
     * @param  list<JobInfo>  $jobs
     */
    private function allocatePool(CostAllocationPool $pool, array $jobs, int $year, int $month, CarbonImmutable $from, CarbonImmutable $to): PoolAllocation
    {
        $amount = $this->source->poolAmount($pool, $from, $to);
        $eligible = $this->eligibleJobs($pool, $jobs);
        $ids = array_map(static fn (JobInfo $job): string => $job->id, $eligible);

        $driver = $pool->driver_type;
        $bases = $ids === [] ? [] : $this->bases($pool, $driver, $ids, $year, $month, $from, $to);
        $usedFallback = false;

        if ($ids !== [] && ! $this->hasPositive($bases) && $pool->fallback_driver_type !== null) {
            $driver = $pool->fallback_driver_type;
            $bases = $this->bases($pool, $driver, $ids, $year, $month, $from, $to);
            $usedFallback = true;
        }

        $warnings = [];
        $weights = [];
        $amounts = [];

        if ($ids === []) {
            $warnings[] = 'no_eligible_jobs';
        } elseif (! $this->hasPositive($bases)) {
            $warnings[] = 'driver_bases_all_zero';
        } else {
            $weights = $this->normalizer->normalize($bases);
            $amounts = $this->allocator->allocate($amount, $bases, 2);
        }

        if ($weights === [] && bccomp($amount, '0', 2) === 0) {
            $warnings = [];
        }

        return new PoolAllocation($pool->id, $pool->code, $pool->name, $pool->cost_tier, $pool->cost_tier->postingType(), $driver, $usedFallback, $driver->isManual(), $amount, $bases, $weights, $amounts, $warnings);
    }

    /**
     * @param  list<string>  $ids
     * @return array<string, numeric-string>
     */
    private function bases(CostAllocationPool $pool, DriverType $driver, array $ids, int $year, int $month, CarbonImmutable $from, CarbonImmutable $to): array
    {
        if (! $driver->isManual()) {
            return $this->source->driverBases($driver, $ids, $from, $to);
        }

        $bases = array_fill_keys($ids, '0.0000');

        $rows = AllocationDriverWeight::query()
            ->whereNull('run_id')->where('pool_id', $pool->id)->where('period_year', $year)->where('period_month', $month)
            ->where('driver_type', $driver->value)->get();

        foreach ($rows as $row) {
            if (isset($bases[$row->project_id])) {
                $bases[$row->project_id] = bcadd((string) $row->raw_base_value, '0', 4);
            }
        }

        return $bases;
    }

    /**
     * @param  list<JobInfo>  $jobs
     * @param  list<HoursReconciliationLine>  $reconciliation
     */
    private function allocateIndirectLabor(array $jobs, array $reconciliation, CarbonImmutable $from, CarbonImmutable $to): PoolAllocation
    {
        $amount = $this->reconciler->totalIndirectCost($reconciliation);
        $direct = $this->source->directHoursByJob($from, $to);
        $bases = [];

        foreach ($jobs as $job) {
            $bases[$job->id] = bcadd($direct[$job->id] ?? '0', '0', 4);
        }

        $weights = [];
        $amounts = [];
        $warnings = [];

        if ($this->hasPositive($bases)) {
            $weights = $this->normalizer->normalize($bases);
            $amounts = $this->allocator->allocate($amount, $bases, 2);
        } elseif (bccomp($amount, '0', 2) !== 0) {
            $warnings[] = 'driver_bases_all_zero';
        }

        return new PoolAllocation(null, 'INDIRECT_LABOR', 'INDIRECT_LABOR', null, PostingType::IndirectLabor, DriverType::DirectLaborHours, false, false, $amount, $bases, $weights, $amounts, $warnings);
    }

    /**
     * @param  list<JobInfo>  $jobs
     * @return list<JobInfo>
     */
    private function eligibleJobs(CostAllocationPool $pool, array $jobs): array
    {
        $filters = $pool->eligibility_filters ?? [];
        $types = $filters['project_types'] ?? [];
        $statuses = $filters['statuses'] ?? [];
        $excluded = $filters['excluded_project_ids'] ?? [];

        return array_values(array_filter($jobs, static fn (JobInfo $job): bool => ($types === [] || in_array($job->type, $types, true))
            && ($statuses === [] || in_array($job->status, $statuses, true))
            && ! in_array($job->id, $excluded, true)));
    }

    /**
     * @param  list<JobInfo>  $jobs
     * @param  list<PoolAllocation>  $allocations
     * @return array<string, array{standard: ThreeLevelMargins, actual: ThreeLevelMargins, progress: numeric-string}>
     */
    private function margins(array $jobs, array $allocations, int $year, int $month, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $ids = array_map(static fn (JobInfo $job): string => $job->id, $jobs);

        if ($ids === []) {
            return [];
        }

        $actuals = $this->source->actualDirectFigures($ids, $from, $to);
        $budgets = $this->source->budgets($ids);
        $previous = $this->previousProgress($ids, $year, $month);
        $margins = [];

        foreach ($jobs as $job) {
            $direct = $actuals[$job->id] ?? new JobMarginFigures;
            $actual = new JobMarginFigures(
                $direct->revenue,
                $direct->directMaterials,
                $direct->directLabor,
                $direct->subcontracting,
                $this->allocated($allocations, $job->id, PostingType::IndirectLabor),
                $this->allocated($allocations, $job->id, PostingType::IndustrialOverhead),
                $this->allocated($allocations, $job->id, PostingType::GeneralAdmin),
            );

            $budget = $budgets[$job->id] ?? ['budget' => new JobMarginFigures, 'progress' => '0.0000'];
            $delta = max(0.0, (float) $budget['progress'] - (float) ($previous[$job->id] ?? 0));
            $share = number_format($delta, 4, '.', '');

            $margins[$job->id] = [
                'standard' => $this->calculator->calculate($this->standard($budget['budget'], $share, $actual)),
                'actual' => $this->calculator->calculate($actual),
                'progress' => bcadd($budget['progress'], '0', 4),
            ];
        }

        return $margins;
    }

    /**
     * The standard of the period is the budget earned by the progress of the period; the standard overhead is the actual overhead rate applied to the
     * standard direct cost, so that the variance of the overhead shows the volume effect only.
     */
    private function standard(JobMarginFigures $budget, string $progressShare, JobMarginFigures $actual): JobMarginFigures
    {
        $earn = static fn (string $amount): string => bcdiv(bcmul($amount, $progressShare, 6), '100', 2);

        $materials = $earn($budget->directMaterials);
        $labor = $earn($budget->directLabor);
        $subcontracting = $earn($budget->subcontracting);
        $standardDirect = bcadd(bcadd($materials, $labor, 2), $subcontracting, 2);
        $actualDirect = bcadd(bcadd($actual->directMaterials, $actual->directLabor, 2), $actual->subcontracting, 2);
        $scale = static fn (string $overhead): string => bccomp($actualDirect, '0', 2) > 0
            ? bcadd(bcdiv(bcmul($overhead, $standardDirect, 6), $actualDirect, 6), '0', 2)
            : '0.00';

        return new JobMarginFigures(
            $earn($budget->revenue),
            $materials,
            $labor,
            $subcontracting,
            $scale($actual->indirectLabor),
            $scale($actual->industrialOverhead),
            $scale($actual->generalAdmin),
        );
    }

    /**
     * @param  list<string>  $ids
     * @return array<string, string>
     */
    private function previousProgress(array $ids, int $year, int $month): array
    {
        $rows = JobFullCostSnapshot::query()
            ->whereIn('project_id', $ids)->whereNull('reversed_at')
            ->whereRaw('(period_year * 100 + period_month) < ?', [$year * 100 + $month])
            ->orderByDesc('period_year')->orderByDesc('period_month')
            ->get(['project_id', 'progress_percentage']);

        $progress = [];

        foreach ($rows as $row) {
            $progress[$row->project_id] ??= (string) $row->getAttribute('progress_percentage');
        }

        return $progress;
    }

    /**
     * @param  list<PoolAllocation>  $allocations
     * @return numeric-string
     */
    private function allocated(array $allocations, string $projectId, PostingType $type): string
    {
        $total = '0.00';

        foreach ($allocations as $allocation) {
            if ($allocation->postingType === $type) {
                $total = bcadd($total, $allocation->amounts[$projectId] ?? '0.00', 2);
            }
        }

        return $total;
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

    /**
     * @param  list<HoursReconciliationLine>  $lines
     * @return numeric-string
     */
    private function totalIndirectHours(array $lines): string
    {
        $total = '0.00';

        foreach ($lines as $line) {
            $total = bcadd($total, $line->indirectHours, 2);
        }

        return $total;
    }
}
