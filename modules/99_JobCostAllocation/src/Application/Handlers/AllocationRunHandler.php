<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\JobCostAllocation\Application\Commands\ConsolidateMonthlyAllocationRunCommand;
use Modules\JobCostAllocation\Application\Commands\ExecuteWhatIfAllocationSimulationCommand;
use Modules\JobCostAllocation\Application\Commands\ReverseAllocationRunCommand;
use Modules\JobCostAllocation\Application\Services\AllocationEngine;
use Modules\JobCostAllocation\Application\Services\SankeyBuilder;
use Modules\JobCostAllocation\Application\Support\AllocationResult;
use Modules\JobCostAllocation\Application\Support\JobInfo;
use Modules\JobCostAllocation\Application\Support\PoolAllocation;
use Modules\JobCostAllocation\Domain\Enums\AllocationRunStatus;
use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;
use Modules\JobCostAllocation\Domain\ValueObjects\ThreeLevelMargins;
use Modules\JobCostAllocation\Models\AllocationDriverWeight;
use Modules\JobCostAllocation\Models\IndirectHourReconciliation;
use Modules\JobCostAllocation\Models\JobCostAllocationRun;
use Modules\JobCostAllocation\Models\JobFullCostSnapshot;
use Modules\JobCostAllocation\Models\JobIndirectCostPosting;

/**
 * Lifecycle of a monthly allocation run: what-if simulation (draft, nothing posted), consolidation (immutable postings, reconciliation, weights and job
 * snapshots, all or nothing) and reversal (opposite postings, the originals stay). One consolidated run per company and month at a time.
 */
final class AllocationRunHandler
{
    public const string WIP_FRAMEWORK_IT = 'oic_23';

    public const string WIP_FRAMEWORK_CH = 'swiss_gaap_fer_22';

    public function __construct(
        private readonly AllocationEngine $engine,
        private readonly SankeyBuilder $sankey,
        private readonly TenantContext $tenantContext,
    ) {}

    public function simulate(ExecuteWhatIfAllocationSimulationCommand $command): JobCostAllocationRun
    {
        $this->assertPeriodFree($command->year, $command->month);

        $result = $this->engine->compute($command->year, $command->month);

        return DB::transaction(function () use ($command, $result): JobCostAllocationRun {
            JobCostAllocationRun::query()
                ->where('period_year', $command->year)->where('period_month', $command->month)->where('status', AllocationRunStatus::DraftSimulation->value)
                ->get()->each(static fn (JobCostAllocationRun $draft): ?bool => $draft->forceDelete());

            return JobCostAllocationRun::query()->create($this->headerAttributes($result) + [
                'status' => AllocationRunStatus::DraftSimulation->value,
                'notes' => $command->notes,
                'simulated_at' => now(),
                'created_by' => $command->userId,
            ]);
        });
    }

    public function consolidate(ConsolidateMonthlyAllocationRunCommand $command): JobCostAllocationRun
    {
        return DB::transaction(function () use ($command): JobCostAllocationRun {
            $run = JobCostAllocationRun::query()->lockForUpdate()->findOrFail($command->runId);

            if ($run->status !== AllocationRunStatus::DraftSimulation) {
                throw JobCostAllocationRuleViolation::because('run_not_draft', ['status' => $run->status->value], 409);
            }

            $this->assertPeriodFree($run->period_year, $run->period_month);

            $result = $this->engine->compute($run->period_year, $run->period_month);

            if ($result->jobs === []) {
                throw JobCostAllocationRuleViolation::because('no_active_jobs');
            }

            $unallocated = $result->unallocatedPools();

            if ($unallocated !== []) {
                throw JobCostAllocationRuleViolation::because('unallocated_pools', ['pools' => implode(', ', array_map(static fn (PoolAllocation $allocation): string => $allocation->code, $unallocated))]);
            }

            $reference = sprintf('JCA-%04d%02d-%s', $run->period_year, $run->period_month, strtoupper(substr(str_replace('-', '', $run->id), -8)));
            $postingDate = $run->periodEnd()->toDateString();

            $this->writeWeights($run, $result, $command->userId);
            $this->writeReconciliation($run, $result, $command->userId);
            $this->writePostings($run, $result, $reference, $postingDate, $command->userId);
            $this->writeSnapshots($run, $result);

            $run->forceFill($this->headerAttributes($result) + [
                'status' => AllocationRunStatus::Consolidated->value,
                'journal_reference' => $reference,
                'consolidated_at' => now(),
                'consolidated_by' => $command->userId,
                'updated_by' => $command->userId,
            ])->save();

            return $run->refresh();
        });
    }

    public function reverse(ReverseAllocationRunCommand $command): JobCostAllocationRun
    {
        return DB::transaction(function () use ($command): JobCostAllocationRun {
            $run = JobCostAllocationRun::query()->lockForUpdate()->findOrFail($command->runId);

            if ($run->status !== AllocationRunStatus::Consolidated) {
                throw JobCostAllocationRuleViolation::because('run_not_consolidated', ['status' => $run->status->value], 409);
            }

            $reference = $run->journal_reference.'-R';
            $today = now()->toDateString();

            foreach (JobIndirectCostPosting::query()->where('run_id', $run->id)->whereNull('reverses_posting_id')->orderBy('id')->get() as $posting) {
                JobIndirectCostPosting::query()->create([
                    'run_id' => $run->id,
                    'pool_id' => $posting->pool_id,
                    'project_id' => $posting->project_id,
                    'posting_date' => $today,
                    'posting_type' => $posting->posting_type->value,
                    'driver_base' => $posting->driver_base,
                    'weight_percentage' => $posting->weight_percentage,
                    'amount' => bcmul((string) $posting->amount, '-1', 2),
                    'journal_reference' => $reference,
                    'reverses_posting_id' => $posting->id,
                    'created_by' => $command->userId,
                ]);
            }

            JobFullCostSnapshot::query()->where('run_id', $run->id)->update(['reversed_at' => now()]);

            $run->forceFill([
                'status' => AllocationRunStatus::Reversed->value,
                'reversal_reference' => $reference,
                'reversed_at' => now(),
                'reversed_by' => $command->userId,
                'reversal_reason' => $command->reason,
                'updated_by' => $command->userId,
            ])->save();

            return $run->refresh();
        });
    }

    private function assertPeriodFree(int $year, int $month): void
    {
        $taken = JobCostAllocationRun::query()
            ->where('period_year', $year)->where('period_month', $month)->where('status', AllocationRunStatus::Consolidated->value)->exists();

        if ($taken) {
            throw JobCostAllocationRuleViolation::because('period_already_consolidated', ['period' => sprintf('%04d-%02d', $year, $month)], 409);
        }
    }

    /**
     * @return array<string, mixed>
     */
    private function headerAttributes(AllocationResult $result): array
    {
        return [
            'period_year' => $result->year,
            'period_month' => $result->month,
            'total_pool_amount' => $result->totalPoolAmount(),
            'total_indirect_labor_amount' => $result->totalIndirectLaborAmount(),
            'total_allocated_amount' => $result->totalAllocatedAmount(),
            'total_indirect_hours' => $result->totalIndirectHours,
            'jobs_count' => count($result->jobs),
            'preview' => $result->toPreview($this->sankey->build($result)),
        ];
    }

    private function writeWeights(JobCostAllocationRun $run, AllocationResult $result, ?string $userId): void
    {
        foreach ($result->allocations as $allocation) {
            if ($allocation->poolId === null) {
                continue;
            }

            foreach ($allocation->weights as $projectId => $weight) {
                AllocationDriverWeight::query()->create([
                    'run_id' => $run->id,
                    'pool_id' => $allocation->poolId,
                    'project_id' => $projectId,
                    'period_year' => $run->period_year,
                    'period_month' => $run->period_month,
                    'driver_type' => $allocation->driver->value,
                    'raw_base_value' => $allocation->bases[$projectId] ?? '0.0000',
                    'weight_percentage' => $weight,
                    'is_manual_override' => $allocation->manualBases,
                    'created_by' => $userId,
                ]);
            }
        }
    }

    private function writeReconciliation(JobCostAllocationRun $run, AllocationResult $result, ?string $userId): void
    {
        foreach ($result->reconciliation as $line) {
            IndirectHourReconciliation::query()->create([
                'run_id' => $run->id,
                'period_year' => $run->period_year,
                'period_month' => $run->period_month,
                'employee_id' => $line->employeeId,
                'department_id' => $line->departmentId,
                'payroll_hours' => $line->payrollHours,
                'direct_hours' => $line->directHours,
                'indirect_hours' => $line->indirectHours,
                'overbooked_hours' => $line->overbookedHours,
                'hourly_cost_rate' => $line->hourlyCostRate,
                'indirect_cost' => $line->indirectCost,
                'created_by' => $userId,
            ]);
        }
    }

    private function writePostings(JobCostAllocationRun $run, AllocationResult $result, string $reference, string $postingDate, ?string $userId): void
    {
        foreach ($result->allocations as $allocation) {
            foreach ($allocation->amounts as $projectId => $amount) {
                if (bccomp($amount, '0', 2) === 0) {
                    continue;
                }

                JobIndirectCostPosting::query()->create([
                    'run_id' => $run->id,
                    'pool_id' => $allocation->poolId,
                    'project_id' => $projectId,
                    'posting_date' => $postingDate,
                    'posting_type' => $allocation->postingType->value,
                    'driver_base' => $allocation->bases[$projectId] ?? '0.0000',
                    'weight_percentage' => $allocation->weights[$projectId] ?? '0.000000',
                    'amount' => $amount,
                    'journal_reference' => $reference,
                    'created_by' => $userId,
                ]);
            }
        }
    }

    private function writeSnapshots(JobCostAllocationRun $run, AllocationResult $result): void
    {
        $framework = $this->framework();

        foreach ($result->jobs as $job) {
            $margins = $result->margins[$job->id] ?? null;

            if ($margins === null) {
                continue;
            }

            $open = $job->status !== 'closed';
            $actual = $margins['actual'];

            JobFullCostSnapshot::query()->create($this->snapshotAttributes($run, $job, $margins['standard'], $actual, $margins['progress']) + [
                'wip_eligible' => $open,
                'wip_framework' => $open ? $framework : null,
                'wip_valuation' => $open ? $this->wipCost($actual) : '0.00',
            ]);
        }
    }

    /**
     * Cost that may be carried in work in progress: direct costs, indirect labour and industrial overhead. General and administrative overhead and selling
     * costs are period costs under both OIC 23 and Swiss GAAP FER 22 and never enter the valuation.
     *
     * @return numeric-string
     */
    private function wipCost(ThreeLevelMargins $actual): string
    {
        return bcadd(bcadd($actual->directCosts, $actual->figures->indirectLabor, 2), $actual->figures->industrialOverhead, 2);
    }

    /**
     * @return array<string, mixed>
     */
    private function snapshotAttributes(JobCostAllocationRun $run, JobInfo $job, ThreeLevelMargins $standard, ThreeLevelMargins $actual, string $progress): array
    {
        $attributes = [
            'run_id' => $run->id,
            'project_id' => $job->id,
            'project_number' => $job->number,
            'project_name' => $job->name,
            'customer_id' => $job->customerId,
            'project_manager_id' => $job->managerId,
            'project_status' => $job->status,
            'period_year' => $run->period_year,
            'period_month' => $run->period_month,
            'period_end' => $run->periodEnd()->toDateString(),
            'progress_percentage' => $progress,
        ];

        foreach (['std' => $standard, 'act' => $actual] as $prefix => $margins) {
            $attributes[$prefix.'_revenue'] = $margins->figures->revenue;
            $attributes[$prefix.'_direct_materials'] = $margins->figures->directMaterials;
            $attributes[$prefix.'_direct_labor'] = $margins->figures->directLabor;
            $attributes[$prefix.'_subcontracting'] = $margins->figures->subcontracting;
            $attributes[$prefix.'_indirect_labor'] = $margins->figures->indirectLabor;
            $attributes[$prefix.'_industrial_overhead'] = $margins->figures->industrialOverhead;
            $attributes[$prefix.'_general_admin'] = $margins->figures->generalAdmin;
            $attributes[$prefix.'_first_margin'] = $margins->firstMargin;
            $attributes[$prefix.'_second_margin'] = $margins->secondMargin;
            $attributes[$prefix.'_third_margin'] = $margins->thirdMargin;
        }

        return $attributes;
    }

    private function framework(): string
    {
        $country = strtoupper((string) ($this->tenantContext->getTenant()?->getAttribute('country') ?? 'IT'));

        return $country === 'CH' ? self::WIP_FRAMEWORK_CH : self::WIP_FRAMEWORK_IT;
    }
}
