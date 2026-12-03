<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\JobCostAllocation\Domain\Exceptions\JobCostAllocationRuleViolation;
use Modules\JobCostAllocation\Models\AllocationDriverWeight;
use Modules\JobCostAllocation\Models\IndirectHourReconciliation;
use Modules\JobCostAllocation\Models\JobCostAllocationRun;
use Modules\JobCostAllocation\Models\JobFullCostSnapshot;
use Modules\JobCostAllocation\Models\JobIndirectCostPosting;

require_once __DIR__.'/JobCostAllocationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    jcaSetUp($this);
    [$this->one, $this->two] = jcaScenario($this);
});

/** @param  iterable<JobIndirectCostPosting>  $postings */
function jcaPostingSum(iterable $postings): string
{
    $sum = '0.00';

    foreach ($postings as $posting) {
        $sum = bcadd($sum, (string) $posting->amount, 2);
    }

    return $sum;
}

test('the what-if simulation allocates every pool to the penny and posts nothing', function (): void {
    $run = jcaSimulate($this);
    $preview = $run['preview'];
    $workshop = collect($preview['pools'])->firstWhere('code', 'WORKSHOP');
    $labor = collect($preview['pools'])->firstWhere('code', 'INDIRECT_LABOR');

    expect($run['status'])->toBe('draft_simulation')
        // 1000.01 split 75% / 25% by direct hours: the odd penny goes to the largest remainder
        ->and($workshop['amounts'][$this->one->id])->toBe('750.01')
        ->and($workshop['amounts'][$this->two->id])->toBe('250.00')
        ->and($workshop['allocated_amount'])->toBe('1000.01')
        ->and($workshop['weights'][$this->one->id])->toBe('75.000000')
        // 40 unbooked hours at 25.00 an hour, spread by the direct hours
        ->and($labor['amounts'][$this->one->id])->toBe('750.00')
        ->and($labor['amounts'][$this->two->id])->toBe('250.00')
        ->and($preview['totals']['indirect_hours'])->toBe('40.00')
        ->and($preview['totals']['pool_amount'])->toBe('1500.01')
        ->and($preview['totals']['indirect_labor_amount'])->toBe('1000.00')
        ->and($preview['totals']['allocated_amount'])->toBe('2500.01')
        ->and(JobIndirectCostPosting::query()->count())->toBe(0)
        ->and(JobFullCostSnapshot::query()->count())->toBe(0);
});

test('the preview carries the three level margins and the Sankey nodes and links', function (): void {
    $preview = jcaSimulate($this)['preview'];
    $job = collect($preview['jobs'])->firstWhere('id', $this->one->id);

    expect($job['actual']['first_margin'])->toBe('20000.00')
        ->and($job['actual']['second_margin'])->toBe('18499.99')
        ->and($job['actual']['third_margin'])->toBe('18124.99')
        ->and($job['standard']['first_margin'])->toBe('27000.00');

    $nodes = collect($preview['sankey']['nodes']);

    expect($nodes->where('type', 'pool')->count())->toBe(3)
        ->and($nodes->where('type', 'driver')->pluck('label_key')->all())->toContain('JOBCOST.V.DRIVER.direct_labor_hours', 'JOBCOST.V.DRIVER.production_value')
        ->and($nodes->where('type', 'job')->count())->toBe(2);

    // Every euro that enters a driver leaves it towards the jobs.
    $links = collect($preview['sankey']['links']);
    $into = $links->filter(fn (array $link): bool => str_starts_with($link['target'], 'driver:'))->reduce(fn (string $sum, array $link): string => bcadd($sum, $link['value'], 2), '0.00');
    $out = $links->filter(fn (array $link): bool => str_starts_with($link['source'], 'driver:'))->reduce(fn (string $sum, array $link): string => bcadd($sum, $link['value'], 2), '0.00');

    expect($into)->toBe($out)->and($into)->toBe('2500.01');
});

test('a new simulation of the month replaces the previous draft', function (): void {
    $first = jcaSimulate($this);
    $second = jcaSimulate($this);

    expect($second['id'])->not->toBe($first['id'])
        ->and(JobCostAllocationRun::query()->count())->toBe(1);

    $this->getJson(JCA_API.'/runs/'.$second['id'].'/preview')->assertOk()->assertJsonPath('data.status', 'draft_simulation')->assertJsonPath('data.preview.totals.jobs', 2);
});

test('consolidation writes immutable postings that add up to the allocated amount, the reconciliation and the job snapshots', function (): void {
    $run = jcaSimulate($this);

    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertOk()
        ->assertJsonPath('data.status', 'consolidated')
        ->assertJsonPath('data.total_allocated_amount', '2500.01');

    $stored = JobCostAllocationRun::query()->findOrFail($run['id']);
    $postings = JobIndirectCostPosting::query()->where('run_id', $run['id'])->get();

    expect($stored->journal_reference)->toStartWith('JCA-202603-')
        ->and(jcaPostingSum($postings))->toBe('2500.01')
        ->and(jcaPostingSum($postings->where('posting_type.value', 'industrial_overhead')))->toBe('1000.01')
        ->and(jcaPostingSum($postings->where('posting_type.value', 'general_admin')))->toBe('500.00')
        ->and(jcaPostingSum($postings->where('posting_type.value', 'indirect_labor')))->toBe('1000.00')
        ->and($postings->every(fn (JobIndirectCostPosting $posting): bool => $posting->journal_reference === $stored->journal_reference))->toBeTrue()
        ->and(IndirectHourReconciliation::query()->where('run_id', $run['id'])->sum('indirect_hours'))->toEqual(40)
        ->and(AllocationDriverWeight::query()->where('run_id', $run['id'])->count())->toBe(4)
        ->and(JobFullCostSnapshot::query()->where('run_id', $run['id'])->count())->toBe(2);

    $snapshot = JobFullCostSnapshot::query()->where('project_id', $this->one->id)->firstOrFail();

    expect((string) $snapshot->act_third_margin)->toBe('18124.99')
        ->and((string) $snapshot->std_revenue)->toBe('65000.00')
        ->and($snapshot->wip_eligible)->toBeTrue()
        // direct costs + indirect labour + industrial overhead; the general and administrative overhead is a period cost
        ->and((string) $snapshot->wip_valuation)->toBe('41500.01')
        ->and($snapshot->wip_framework)->toBe('oic_23');
});

test('a posting can neither be changed nor deleted', function (): void {
    $run = jcaSimulate($this);
    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertOk();
    $posting = JobIndirectCostPosting::query()->firstOrFail();

    expect(fn () => $posting->update(['amount' => '1.00']))->toThrow(JobCostAllocationRuleViolation::class)
        ->and(fn () => $posting->delete())->toThrow(JobCostAllocationRuleViolation::class);
});

test('a month can be consolidated only once and a consolidated month cannot be simulated again', function (): void {
    $run = jcaSimulate($this);
    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertOk();

    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertStatus(409)->assertJsonPath('code', 'run_not_draft');
    $this->postJson(JCA_API.'/runs/simulate', ['year' => 2026, 'month' => 3])->assertStatus(409)->assertJsonPath('code', 'period_already_consolidated');
});

test('a pool that carries an amount but has no allocation base blocks the consolidation', function (): void {
    $this->source->bases['production_value'] = [];
    $run = jcaSimulate($this);

    expect(collect($run['preview']['warnings']))->toContain('driver_bases_all_zero');

    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertStatus(422)->assertJsonPath('code', 'unallocated_pools');

    expect(JobIndirectCostPosting::query()->count())->toBe(0)
        ->and(JobCostAllocationRun::query()->findOrFail($run['id'])->status->value)->toBe('draft_simulation');
});

test('a month without active jobs cannot be consolidated', function (): void {
    $this->source->jobs = [];
    $run = jcaSimulate($this);

    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertStatus(422)->assertJsonPath('code', 'no_active_jobs');
});

test('the reversal writes opposite postings, keeps the originals and frees the month', function (): void {
    $run = jcaSimulate($this);
    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertOk();

    $this->postJson(JCA_API.'/runs/'.$run['id'].'/reverse', ['reason' => 'Wrong hours imported'])->assertOk()
        ->assertJsonPath('data.status', 'reversed')
        ->assertJsonPath('data.reversal_reason', 'Wrong hours imported');

    $postings = JobIndirectCostPosting::query()->where('run_id', $run['id'])->get();
    $originals = $postings->whereNull('reverses_posting_id');
    $reversals = $postings->whereNotNull('reverses_posting_id');

    expect($originals)->toHaveCount($reversals->count())
        ->and(jcaPostingSum($originals))->toBe('2500.01')
        ->and(jcaPostingSum($reversals))->toBe('-2500.01')
        ->and(jcaPostingSum($postings))->toBe('0.00')
        ->and($reversals->every(fn (JobIndirectCostPosting $posting): bool => str_ends_with($posting->journal_reference, '-R')))->toBeTrue()
        ->and(JobFullCostSnapshot::query()->whereNull('reversed_at')->count())->toBe(0);

    // The month can be simulated and consolidated again.
    $again = jcaSimulate($this);
    $this->postJson(JCA_API.'/runs/'.$again['id'].'/consolidate')->assertOk()->assertJsonPath('data.status', 'consolidated');
});

test('only a consolidated run can be reversed and the reason is required', function (): void {
    $run = jcaSimulate($this);

    $this->postJson(JCA_API.'/runs/'.$run['id'].'/reverse', ['reason' => 'Too early'])->assertStatus(409)->assertJsonPath('code', 'run_not_consolidated');
    $this->postJson(JCA_API.'/runs/'.$run['id'].'/reverse', [])->assertStatus(422)->assertJsonValidationErrors(['reason']);
});

test('the error detail is served in the language of the user', function (): void {
    $run = jcaSimulate($this);
    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertOk();

    $this->actor->forceFill(['locale' => 'de'])->save();

    $this->postJson(JCA_API.'/runs/simulate', ['year' => 2026, 'month' => 3])->assertStatus(409)
        ->assertJsonPath('detail', 'Die Periode 2026-03 ist bereits konsolidiert: den Lauf zuerst stornieren.');
});

test('the postings and the reconciliation of a run are listed', function (): void {
    $run = jcaSimulate($this);
    $this->postJson(JCA_API.'/runs/'.$run['id'].'/consolidate')->assertOk();

    $this->getJson(JCA_API.'/runs/'.$run['id'].'/postings')->assertOk()->assertJsonCount(6, 'data');
    $this->getJson(JCA_API.'/runs/'.$run['id'].'/reconciliation')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.indirect_hours', '40.00')
        ->assertJsonPath('data.0.hourly_cost_rate', '25.000000')
        ->assertJsonPath('data.0.indirect_cost', '1000.00');

    $this->getJson(JCA_API.'/runs?run_status=consolidated')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(JCA_API.'/runs?run_status=reversed')->assertOk()->assertJsonCount(0, 'data');
});
