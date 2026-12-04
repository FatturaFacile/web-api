<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Models;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\JobCostAllocation\Domain\Enums\AllocationRunStatus;

/**
 * Monthly allocation run (aggregate root): a what-if simulation (draft), the consolidated run that locks the immutable postings, or the reversed run.
 *
 * @property int $period_year
 * @property int $period_month
 * @property AllocationRunStatus $status
 * @property string $total_pool_amount
 * @property string $total_indirect_labor_amount
 * @property string $total_allocated_amount
 * @property string $total_indirect_hours
 * @property int $jobs_count
 * @property string|null $journal_reference
 * @property string|null $reversal_reference
 * @property array<string, mixed>|null $preview
 * @property string|null $notes
 * @property CarbonInterface|null $simulated_at
 * @property CarbonInterface|null $consolidated_at
 * @property CarbonInterface|null $reversed_at
 * @property string|null $reversal_reason
 */
final class JobCostAllocationRun extends BaseEnterpriseModel
{
    protected $table = 'job_cost_allocation_runs';

    protected function casts(): array
    {
        return [
            'status' => AllocationRunStatus::class,
            'period_year' => 'integer',
            'period_month' => 'integer',
            'jobs_count' => 'integer',
            'total_pool_amount' => 'decimal:2',
            'total_indirect_labor_amount' => 'decimal:2',
            'total_allocated_amount' => 'decimal:2',
            'total_indirect_hours' => 'decimal:2',
            'preview' => 'array',
            'simulated_at' => 'datetime',
            'consolidated_at' => 'datetime',
            'reversed_at' => 'datetime',
        ];
    }

    /** @return HasMany<JobIndirectCostPosting, $this> */
    public function postings(): HasMany
    {
        return $this->hasMany(JobIndirectCostPosting::class, 'run_id');
    }

    /** @return HasMany<JobFullCostSnapshot, $this> */
    public function snapshots(): HasMany
    {
        return $this->hasMany(JobFullCostSnapshot::class, 'run_id');
    }

    /** @return HasMany<IndirectHourReconciliation, $this> */
    public function reconciliations(): HasMany
    {
        return $this->hasMany(IndirectHourReconciliation::class, 'run_id');
    }

    /** @return HasMany<AllocationDriverWeight, $this> */
    public function weights(): HasMany
    {
        return $this->hasMany(AllocationDriverWeight::class, 'run_id');
    }

    public function periodStart(): CarbonImmutable
    {
        return CarbonImmutable::create($this->period_year, $this->period_month, 1)->startOfDay();
    }

    public function periodEnd(): CarbonImmutable
    {
        return $this->periodStart()->endOfMonth()->startOfDay();
    }
}
