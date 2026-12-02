<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\JobCostAllocation\Domain\ValueObjects\JobMarginFigures;
use Modules\JobCostAllocation\Models\JobCostAllocationRun;

require_once __DIR__.'/JobCostAllocationSupport.php';

uses(RefreshDatabase::class);

/** Simulates and consolidates March 2026 of the scenario. */
function jcaConsolidate(object $test, int $month = 3): string
{
    $run = jcaSimulate($test, 2026, $month);
    $test->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertOk();

    return (string) $run['id'];
}

describe('three level income statement', function (): void {
    beforeEach(function (): void {
        jcaSetUp($this);
        [$this->one, $this->two] = jcaScenario($this);
    });

    test('it compares standard and actual line by line with the three margins and the variance', function (): void {
        jcaConsolidate($this);

        $report = $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-01&period_to=2026-12')->assertOk()->json('data');
        $totals = $report['totals'];
        $first = collect($report['rows'])->firstWhere('project_id', $this->one->id);

        expect($report['rows'])->toHaveCount(2)
            ->and($totals['revenue']['actual'])->toBe('80000.00')
            ->and($totals['revenue']['standard'])->toBe('85000.00')
            ->and($totals['revenue']['variance'])->toBe('-5000.00')
            ->and($totals['revenue']['variance_pct'])->toBe('-5.88')
            ->and($totals['first_margin']['actual'])->toBe('29000.00')
            ->and($totals['second_margin']['actual'])->toBe('26999.99')
            ->and($totals['third_margin']['actual'])->toBe('26499.99')
            ->and($totals['margin_pct']['third_margin']['actual'])->toBe('33.12')
            ->and($first['project_number'])->toBe('J-1')
            ->and($first['lines']['first_margin']['standard'])->toBe('27000.00')
            ->and($first['lines']['first_margin']['actual'])->toBe('20000.00')
            ->and($first['lines']['first_margin']['variance'])->toBe('-7000.00');
    });

    test('it follows the period range, the job and the status filters', function (): void {
        jcaConsolidate($this);

        $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-04&period_to=2026-12')->assertOk()->assertJsonCount(0, 'data.rows');
        $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-01&period_to=2026-12&project_id='.$this->two->id)->assertOk()
            ->assertJsonCount(1, 'data.rows')->assertJsonPath('data.rows.0.project_number', 'J-2');
        $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-01&period_to=2026-12&status=closed')->assertOk()->assertJsonCount(0, 'data.rows');
        $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-13')->assertStatus(422)->assertJsonValidationErrors(['period_from']);
    });

    test('a reversed run does not count and a simulation is never reported', function (): void {
        jcaSimulate($this);

        $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-01&period_to=2026-12')->assertOk()->assertJsonCount(0, 'data.rows');

        $id = jcaConsolidate($this, 4);
        $this->postJson(JCA_API.'/runs/'.$id.'/reverse', ['reason' => 'Mistake'])->assertOk();

        $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-01&period_to=2026-12')->assertOk()->assertJsonCount(0, 'data.rows');
    });

    test('the standard of a month is the budget earned by the progress of that month only', function (): void {
        jcaConsolidate($this, 3);

        // The job was already at 100% when March was consolidated, so April earns no further budget.
        $run = jcaSimulate($this, 2026, 4);
        $job = collect($run['preview']['jobs'])->firstWhere('id', $this->one->id);

        expect($job['standard']['revenue'])->toBe('0.00');
    });
});

describe('year-end WIP valuation', function (): void {
    beforeEach(function (): void {
        jcaSetUp($this);
        [$this->one, $this->two] = jcaScenario($this);
    });

    test('it values the open jobs without the general and administrative overhead', function (): void {
        jcaConsolidate($this);

        $report = $this->getJson(JCA_API.'/reports/wip-valuation?year=2026')->assertOk()->json('data');

        expect($report['framework'])->toBe('oic_23')
            ->and($report['rows'])->toHaveCount(2)
            ->and($report['totals']['wip_valuation'])->toBe('53000.01')
            ->and($report['totals']['general_admin'])->toBe('500.00')
            ->and(collect($report['rows'])->firstWhere('project_number', 'J-1')['wip_valuation'])->toBe('41500.01');
    });

    test('a closed job is not carried in work in progress', function (): void {
        $closed = jcaJob('J-3', 'closed');
        $this->source->jobs[] = $closed;
        $this->source->actuals[$closed->id] = new JobMarginFigures(revenue: '100.00', directLabor: '40.00');
        $this->source->bases['direct_labor_hours'][$closed->id] = '5';
        $this->source->bases['production_value'][$closed->id] = '100';
        jcaConsolidate($this);

        $rows = $this->getJson(JCA_API.'/reports/wip-valuation?year=2026')->assertOk()->json('data.rows');

        expect(collect($rows)->pluck('project_number')->all())->not->toContain('J-3');
    });

    test('the valuation is exported as csv, xlsx and json files', function (): void {
        jcaConsolidate($this);

        $csv = $this->get(JCA_API.'/reports/wip-valuation?year=2026&format=csv');
        $csv->assertOk()->assertHeader('Content-Disposition', 'attachment; filename="wip-valuation-2026.csv"');

        expect($csv->getContent())->toContain('J-1')->toContain('41500.01');

        $this->get(JCA_API.'/reports/wip-valuation?year=2026&format=xlsx')->assertOk()
            ->assertHeader('Content-Type', 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
        $this->get(JCA_API.'/reports/wip-valuation?year=2026&format=json&download=1')->assertOk()
            ->assertHeader('Content-Disposition', 'attachment; filename="wip-valuation-2026.json"');
    });
});

describe('access and tenant isolation', function (): void {
    test('a member reads the module but cannot change it', function (): void {
        jcaSetUp($this, 'member');

        $this->getJson(JCA_API.'/pools')->assertOk();
        $this->postJson(JCA_API.'/pools', ['code' => 'X', 'name' => 'X', 'cost_tier' => 'general_admin', 'driver_type' => 'production_value', 'source_account_codes' => ['6500*']])->assertForbidden();
        $this->postJson(JCA_API.'/runs/simulate', ['year' => 2026, 'month' => 3])->assertForbidden();
    });

    test('pools and runs of another company are invisible', function (): void {
        jcaSetUp($this);
        [$this->one, $this->two] = jcaScenario($this);
        $poolId = jcaPool($this);
        $runId = jcaConsolidate($this);

        $other = logisticsTenant('Officine Beta');
        logisticsUser($other);

        $this->getJson(JCA_API.'/pools')->assertOk()->assertJsonCount(0, 'data');
        $this->getJson(JCA_API.'/pools/'.$poolId)->assertNotFound();
        $this->getJson(JCA_API.'/runs')->assertOk()->assertJsonCount(0, 'data');
        $this->getJson(JCA_API.'/runs/'.$runId)->assertNotFound();
        $this->postJson(JCA_API.'/runs/'.$runId.'/reverse', ['reason' => 'Foreign run'])->assertNotFound();
        $this->getJson(JCA_API.'/reports/three-level-margins?period_from=2026-01&period_to=2026-12')->assertOk()->assertJsonCount(0, 'data.rows');

        expect(JobCostAllocationRun::query()->withoutGlobalScopes()->count())->toBe(1);
    });

    test('two companies can use the same pool code', function (): void {
        jcaSetUp($this);
        jcaPool($this, ['code' => 'SHARED']);

        $other = logisticsTenant('Officine Beta');
        logisticsUser($other);

        $this->postJson(JCA_API.'/pools', ['code' => 'SHARED', 'name' => 'Beta pool', 'cost_tier' => 'general_admin', 'driver_type' => 'production_value', 'source_account_codes' => ['6500*']])
            ->assertCreated();
    });
});
