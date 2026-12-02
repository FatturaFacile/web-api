<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Projects\Models\ActiveProjectTimer;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Models\ProjectWbsNode;
use Modules\Projects\Models\TimesheetPeriod;

require_once __DIR__.'/ProjectsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => projectsSetUp($this));
afterEach(function (): void {
    $this->travelBack();
    app(TenantContext::class)->clear();
});

/**
 * @return array<string, mixed>
 */
function timerPayload(string $projectId, array $overrides = []): array
{
    return ['project_id' => $projectId, 'activity_type_code' => 'DEVELOPMENT', 'is_billable' => true, 'description' => 'Timer work', ...$overrides];
}

test('a timer runs, pauses, resumes and stops into the week of the stop day', function (): void {
    $this->travelTo(now()->startOfWeek()->addDays(2)->setTime(9, 0));
    $project = projectsProject($this);
    projectsRateCard($this, $this->member, '40.00', '90.00');
    projectsActAs($this, $this->member);

    $this->getJson('/api/v1/projects/timesheets/timer')->assertOk()->assertJsonPath('data', null);

    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($project->id))->assertCreated()
        ->assertJsonPath('data.project_id', $project->id)->assertJsonPath('data.is_paused', false)->assertJsonPath('data.stopped_entry', null);

    $this->travel(30)->minutes();
    $this->postJson('/api/v1/projects/timesheets/timer/pause')->assertOk()->assertJsonPath('data.is_paused', true)->assertJsonPath('data.elapsed_seconds', 1800);

    $this->travel(45)->minutes();
    $this->getJson('/api/v1/projects/timesheets/timer')->assertOk()->assertJsonPath('data.elapsed_seconds', 1800);

    $this->postJson('/api/v1/projects/timesheets/timer/resume')->assertOk()->assertJsonPath('data.is_paused', false);
    $this->travel(60)->minutes();

    $this->postJson('/api/v1/projects/timesheets/timer/stop', ['description' => 'Finished'])->assertOk()
        ->assertJsonPath('data.timer', null)->assertJsonPath('data.entry.hours_worked', '1.50')->assertJsonPath('data.entry.work_summary', 'Finished');

    expect(ActiveProjectTimer::query()->count())->toBe(0)
        ->and(ProjectTimesheet::query()->where('user_id', $this->member->id)->sum('hours_worked'))->toEqual(1.5)
        ->and(TimesheetPeriod::query()->where('employee_id', $this->member->id)->value('total_logged_hours'))->toEqual(1.5);
});

test('starting a second timer stops and logs the running one', function (): void {
    $this->travelTo(now()->startOfWeek()->addDays(1)->setTime(9, 0));
    $first = projectsProject($this);
    $second = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);

    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($first->id))->assertCreated();
    $this->travel(2)->hours();

    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($second->id, ['activity_type_code' => 'MEETING', 'is_billable' => false]))->assertCreated()
        ->assertJsonPath('data.project_id', $second->id)->assertJsonPath('data.stopped_entry.project_id', $first->id)->assertJsonPath('data.stopped_entry.hours_worked', '2.00');

    expect(ActiveProjectTimer::query()->count())->toBe(1)->and(ProjectTimesheet::query()->count())->toBe(1);
});

test('a timer started on a WBS node logs against it and a foreign node is refused', function (): void {
    $this->travelTo(now()->startOfWeek()->addDays(1)->setTime(9, 0));
    $project = projectsProject($this);
    $other = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    $node = ProjectWbsNode::create(['tenant_id' => $this->tenant->id, 'project_id' => $other->id, 'title' => 'Foreign', 'wbs_code' => '1']);

    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($project->id, ['wbs_node_id' => $node->id]))->assertUnprocessable();
    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($project->id, ['activity_type_code' => 'NOPE']))->assertUnprocessable();
    expect(ActiveProjectTimer::query()->count())->toBe(0);
});

test('pause, resume, stop and discard need a timer, and discard logs nothing', function (): void {
    $this->travelTo(now()->startOfWeek()->addDays(1)->setTime(9, 0));
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);

    $this->postJson('/api/v1/projects/timesheets/timer/pause')->assertStatus(409);
    $this->postJson('/api/v1/projects/timesheets/timer/stop')->assertStatus(409);
    $this->deleteJson('/api/v1/projects/timesheets/timer')->assertStatus(409);

    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($project->id))->assertCreated();
    $this->postJson('/api/v1/projects/timesheets/timer/resume')->assertStatus(409);
    $this->postJson('/api/v1/projects/timesheets/timer/pause')->assertOk();
    $this->postJson('/api/v1/projects/timesheets/timer/pause')->assertStatus(409);

    $this->deleteJson('/api/v1/projects/timesheets/timer')->assertOk();
    expect(ActiveProjectTimer::query()->count())->toBe(0)->and(ProjectTimesheet::query()->count())->toBe(0);
});

test('a timer whose week is already submitted keeps running instead of losing the time', function (): void {
    $this->travelTo(now()->startOfWeek()->addDays(1)->setTime(9, 0));
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);

    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($project->id))->assertCreated();
    TimesheetPeriod::create(['tenant_id' => $this->tenant->id, 'employee_id' => $this->member->id, 'week_iso' => now()->isoWeekYear().'-W'.str_pad((string) now()->isoWeek(), 2, '0', STR_PAD_LEFT), 'start_date' => now()->startOfWeek()->toDateString(), 'end_date' => now()->endOfWeek()->toDateString(), 'status' => 'Submitted']);
    $this->travel(1)->hours();

    $this->postJson('/api/v1/projects/timesheets/timer/stop')->assertStatus(409);
    expect(ActiveProjectTimer::query()->count())->toBe(1);
});

test('a timer is private to its owner and to the company', function (): void {
    $this->travelTo(now()->startOfWeek()->addDays(1)->setTime(9, 0));
    $project = projectsProject($this);
    projectsActAs($this, $this->member);
    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($project->id))->assertCreated();

    projectsActAs($this, $this->manager);
    $this->getJson('/api/v1/projects/timesheets/timer')->assertOk()->assertJsonPath('data', null);

    projectsActAs($this, $this->reader);
    $this->postJson('/api/v1/projects/timesheets/timer/start', timerPayload($project->id))->assertForbidden();
});
