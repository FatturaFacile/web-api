<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Database\Seeders\JobCostAllocationTranslationsSeeder;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Str;
use Modules\JobCostAllocation\Application\Contracts\JobCostSource;
use Modules\JobCostAllocation\Application\Support\JobInfo;
use Modules\JobCostAllocation\Domain\Enums\DriverType;
use Modules\JobCostAllocation\Domain\ValueObjects\EmployeeHours;
use Modules\JobCostAllocation\Domain\ValueObjects\JobMarginFigures;
use Modules\JobCostAllocation\Models\CostAllocationPool;

require_once __DIR__.'/../Logistics/fixtures.php';

const JCA_API = '/api/v1/job-cost-allocation';

/**
 * In-memory source of the job cost allocation tests: the general ledger, Projects and payroll are replaced by plain arrays so that the tests exercise the
 * allocation, consolidation and reporting rules of the module and not the schemas of the other modules.
 */
final class FakeJobCostSource implements JobCostSource
{
    /**
     * @param  list<JobInfo>  $jobs
     * @param  array<string, string>  $poolAmounts  pool code => net amount
     * @param  array<string, array<string, string>>  $bases  driver value => job id => base
     * @param  list<EmployeeHours>  $employees
     * @param  array<string, string>  $directHours  job id => hours
     * @param  array<string, JobMarginFigures>  $actuals
     * @param  array<string, array{budget: JobMarginFigures, progress: string}>  $budgets
     */
    public function __construct(
        public array $jobs = [],
        public array $poolAmounts = [],
        public array $bases = [],
        public array $employees = [],
        public array $directHours = [],
        public array $actuals = [],
        public array $budgets = [],
    ) {}

    public function poolAmount(CostAllocationPool $pool, CarbonImmutable $from, CarbonImmutable $to): string
    {
        return $this->poolAmounts[$pool->code] ?? '0.00';
    }

    public function activeJobs(CarbonImmutable $from, CarbonImmutable $to): array
    {
        return $this->jobs;
    }

    public function driverBases(DriverType $driver, array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $bases = array_fill_keys($projectIds, '0.0000');

        foreach ($this->bases[$driver->value] ?? [] as $id => $value) {
            if (isset($bases[$id])) {
                $bases[$id] = $value;
            }
        }

        return $bases;
    }

    public function employeeHours(CarbonImmutable $from, CarbonImmutable $to): array
    {
        return $this->employees;
    }

    public function directHoursByJob(CarbonImmutable $from, CarbonImmutable $to): array
    {
        return $this->directHours;
    }

    public function actualDirectFigures(array $projectIds, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $figures = [];

        foreach ($projectIds as $id) {
            $figures[$id] = $this->actuals[$id] ?? new JobMarginFigures;
        }

        return $figures;
    }

    public function budgets(array $projectIds): array
    {
        $budgets = [];

        foreach ($projectIds as $id) {
            $budgets[$id] = $this->budgets[$id] ?? ['budget' => new JobMarginFigures, 'progress' => '0.0000'];
        }

        return $budgets;
    }
}

/** A company with an administrator (or another role) acting through the API, the dictionaries seeded and an empty fake source. */
function jcaSetUp(object $test, string $role = 'admin'): void
{
    $test->seed(TranslationSeeder::class);
    (new JobCostAllocationTranslationsSeeder)->run();

    $test->tenant = logisticsTenant('Officine Alfa');
    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);
    $test->source = new FakeJobCostSource;
    app()->instance(JobCostSource::class, $test->source);
}

function jcaJob(string $number, string $status = 'in_progress'): JobInfo
{
    return new JobInfo((string) Str::uuid(), $number, 'Job '.$number, (string) Str::uuid(), (string) Str::uuid(), $status, 'installation');
}

/**
 * Two jobs (J-1 with 30 direct hours, J-2 with 10), one industrial pool of 1000.01 by direct hours and one general admin pool of 500.00 by production value,
 * 40 indirect hours of one employee costing 25.00 an hour.
 *
 * @return array{0: JobInfo, 1: JobInfo}
 */
function jcaScenario(object $test): array
{
    [$one, $two] = [jcaJob('J-1'), jcaJob('J-2')];

    $test->source->jobs = [$one, $two];
    $test->source->poolAmounts = ['WORKSHOP' => '1000.01', 'GENERAL' => '500.00'];
    $test->source->bases = [
        'direct_labor_hours' => [$one->id => '30', $two->id => '10'],
        'production_value' => [$one->id => '60000', $two->id => '20000'],
    ];
    $test->source->employees = [new EmployeeHours((string) Str::uuid(), null, '200.00', '160.00', '5000.00')];
    $test->source->directHours = [$one->id => '30.00', $two->id => '10.00'];
    $test->source->actuals = [
        $one->id => new JobMarginFigures(revenue: '60000.00', directMaterials: '20000.00', directLabor: '18000.00', subcontracting: '2000.00'),
        $two->id => new JobMarginFigures(revenue: '20000.00', directMaterials: '5000.00', directLabor: '6000.00'),
    ];
    $test->source->budgets = [
        $one->id => ['budget' => new JobMarginFigures(revenue: '65000.00', directMaterials: '19000.00', directLabor: '17000.00', subcontracting: '2000.00'), 'progress' => '100.0000'],
        $two->id => ['budget' => new JobMarginFigures(revenue: '20000.00', directMaterials: '5000.00', directLabor: '5000.00'), 'progress' => '100.0000'],
    ];

    jcaPool($test, ['code' => 'WORKSHOP', 'name' => 'Workshop', 'cost_tier' => 'industrial_overhead', 'driver_type' => 'direct_labor_hours']);
    jcaPool($test, ['code' => 'GENERAL', 'name' => 'General administrative', 'cost_tier' => 'general_admin', 'driver_type' => 'production_value']);

    return [$one, $two];
}

/**
 * @param  array<string, mixed>  $overrides
 */
function jcaPool(object $test, array $overrides = []): string
{
    return (string) $test->postJson(JCA_API.'/pools', array_merge([
        'code' => 'POOL-'.Str::upper(Str::random(5)),
        'name' => 'Cost pool',
        'cost_tier' => 'industrial_overhead',
        'driver_type' => 'direct_labor_hours',
        'source_account_codes' => ['6100*'],
    ], $overrides))->assertCreated()->json('data.id');
}

/** Simulates the month and returns the run data. @return array<string, mixed> */
function jcaSimulate(object $test, int $year = 2026, int $month = 3): array
{
    return $test->postJson(JCA_API.'/runs/simulate', ['year' => $year, 'month' => $month])->assertCreated()->json('data');
}
