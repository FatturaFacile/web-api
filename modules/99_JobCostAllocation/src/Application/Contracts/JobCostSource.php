<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Contracts;

use Carbon\CarbonImmutable;
use Modules\JobCostAllocation\Application\Support\JobInfo;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Domain\ValueObjects\EmployeeHours;
use Modules\JobCostAllocation\Domain\ValueObjects\JobMarginFigures;
use Modules\JobCostAllocation\Models\CostAllocationPool;

/**
 * Read side of the other modules the allocation depends on: the general ledger (Mod 009) and its cost centers (Mod 148) for the pools, the job orders,
 * timesheets, costs and budgets of Projects (Mod 049 / 056) and the hours and cost paid at payroll (Mod 051). Every method works on the active company.
 */
interface JobCostSource
{
    /**
     * Net posted amount (debit - credit) of the general ledger lines that match the account and cost center filters of the pool and are not already
     * charged to a job.
     *
     * @return numeric-string
     */
    public function poolAmount(CostAllocationPool $pool, CarbonImmutable $from, CarbonImmutable $to): string;

    /**
     * Job orders that can receive overhead in the period: not draft, not cancelled and not closed before the period.
     *
     * @return list<JobInfo>
     */
    public function activeJobs(CarbonImmutable $from, CarbonImmutable $to): array;

    /**
     * Driver base of every job for an automatic driver (hours, material cost, accrued revenue, production value).
     *
     * @param  list<string>  $projectIds
     * @return array<string, numeric-string>
     */
    public function driverBases(DriverType $driver, array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array;

    /** @return list<EmployeeHours> */
    public function employeeHours(CarbonImmutable $from, CarbonImmutable $to): array;

    /**
     * Approved hours booked on each job in the period.
     *
     * @return array<string, numeric-string>
     */
    public function directHoursByJob(CarbonImmutable $from, CarbonImmutable $to): array;

    /**
     * Revenue and direct costs (materials, labour, subcontracting) of the jobs in the period; the overhead lines are zero.
     *
     * @param  list<string>  $projectIds
     * @return array<string, JobMarginFigures>
     */
    public function actualDirectFigures(array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array;

    /**
     * Whole-job budget (revenue, materials, labour, subcontracting) and the completion percentage of each job.
     *
     * @param  list<string>  $projectIds
     * @return array<string, array{budget: JobMarginFigures, progress: numeric-string}>
     */
    public function budgets(array $projectIds): array;
}
