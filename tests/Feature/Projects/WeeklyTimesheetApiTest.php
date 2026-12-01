<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\Projects\Contracts\AttendanceHoursProviderInterface;
use Modules\Projects\Models\ProjectCostEntry;
use Modules\Projects\Models\ProjectTimesheet;
use Modules\Projects\Models\TimesheetPeriod;
use Modules\Projects\Notifications\TimesheetDiscrepancyNotification;
use Modules\Projects\Support\IsoWeek;

require_once __DIR__.'/ProjectsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => projectsSetUp($this));
afterEach(fn () => app(TenantContext::class)->clear());

/**
 * The ISO week before the current one: hours are logged in the past.
 */
function weeklyWeek(): IsoWeek
{
    return IsoWeek::fromDate(now()->subWeek()->toDateString());
}

/**
 * One grid row of a project with the given hours on the first days of the week.
 *
 * @param  list<float|int|string>  $hours
 * @return array<string, mixed>
 */
function weeklyRow(string $projectId, array $hours, bool $billable = true, string $activity = 'DEVELOPMENT'): array
{
    $dates = weeklyWeek()->dates();
    $cells = [];

    foreach ($hours as $index => $value) {
        $cells[$dates[$index]] = ['hours' => $value, 'description' => "Day {$index}"];
    }

    return ['project_id' => $projectId, 'wbs_node_id' => null, 'ticket_id' => null, 'activity_type_code' => $activity, 'is_billable' => $billable, 'cells' => $cells];
}

/**
 * @param  list<array<string, mixed>>  $rows
 */
function weeklySave(object $test, array $rows, ?string $week = null): TestResponse
{
    return $test->putJson('/api/v1/projects/timesheets/matrix', ['week_iso' => $week ?? weeklyWeek()->toString(), 'rows' => $rows]);
}

/**
 * Replaces the attendance port with fixed clocked hours (Y-m-d => hours).
 *
 * @param  array<string, string>  $clocked
 */
function weeklyClocked(array $clocked, string $regime = 'CH'): void
{
    app()->instance(AttendanceHoursProviderInterface::class, new class($clocked, $regime) implements AttendanceHoursProviderInterface
    {
        /** @param array<string, string> $clocked */
        public function __construct(private array $clocked, private string $regime) {}

        public function clockedHours(string $userId, string $from, string $to): array
        {
            return array_filter($this->clocked, static fn (string $date): bool => $date >= $from && $date <= $to, ARRAY_FILTER_USE_KEY);
        }

        public function regime(string $userId): string
        {
            return $this->regime;
        }

        public function isPublicHoliday(string $userId, string $date): bool
        {
            return false;
        }
    });
}

test('the weekly grid is saved with rate snapshots, totals and billable split', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member, '40.00', '90.00');
    projectsActAs($this, $this->member);

    $response = weeklySave($this, [weeklyRow($project->id, [8, '1.5']), weeklyRow($project->id, [2], false, 'MEETING')])->assertOk();
    $dates = weeklyWeek()->dates();

    $response->assertJsonPath('data.period.status', 'Draft')
        ->assertJsonPath('data.period.week_iso', weeklyWeek()->toString())
        ->assertJsonPath('data.totals.total', '11.50')
        ->assertJsonPath('data.totals.billable', '9.50')
        ->assertJsonPath('data.totals.non_billable', '2.00')
        ->assertJsonPath("data.totals.daily.{$dates[0]}", '10.00')
        ->assertJsonCount(2, 'data.rows');

    $billable = collect($response->json('data.rows'))->firstWhere('is_billable', true);
    expect($billable['cells'][$dates[0]])->toMatchArray(['hours' => '8.00', 'internal_cost_rate' => '40.00', 'external_billing_rate' => '90.00', 'approval_status' => 'Pending']);

    $internal = collect($response->json('data.rows'))->firstWhere('is_billable', false);
    expect($internal['cells'][$dates[0]]['external_billing_rate'])->toBe('0.00');
    expect(TimesheetPeriod::query()->where('employee_id', $this->member->id)->count())->toBe(1);
});

test('saving the grid again replaces the cells and removes the rows that are gone', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);

    weeklySave($this, [weeklyRow($project->id, [8]), weeklyRow($project->id, [3], true, 'DESIGN')])->assertOk();
    $response = weeklySave($this, [weeklyRow($project->id, [4, 4])])->assertOk();

    $response->assertJsonPath('data.totals.total', '8.00')->assertJsonCount(1, 'data.rows');
    expect(ProjectTimesheet::query()->where('user_id', $this->member->id)->count())->toBe(2);
});

test('a row without hours survives as structure and is dropped on submission', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);

    $response = weeklySave($this, [weeklyRow($project->id, [0])])->assertOk();
    $response->assertJsonCount(1, 'data.rows')->assertJsonPath('data.totals.total', '0.00');

    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertUnprocessable();
});

test('a day cannot exceed 24 hours across projects', function (): void {
    $first = projectsProject($this);
    $second = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);

    weeklySave($this, [weeklyRow($first->id, [14]), weeklyRow($second->id, [14])])->assertUnprocessable();
    expect(ProjectTimesheet::query()->count())->toBe(0);
});

test('a missing rate refuses the entry instead of inventing one', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);

    weeklySave($this, [weeklyRow($project->id, [4])])->assertUnprocessable()->assertJsonValidationErrors(['cost_rate']);
});

test('an unknown week, activity or a date outside the week is refused', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);

    weeklySave($this, [weeklyRow($project->id, [1])], '2027-W53')->assertUnprocessable();
    weeklySave($this, [weeklyRow($project->id, [1], true, 'NOPE')])->assertUnprocessable();

    $row = weeklyRow($project->id, [1]);
    $row['cells'][now()->addYear()->toDateString()] = ['hours' => 1];
    weeklySave($this, [$row])->assertUnprocessable();
});

test('copy previous week clones the structure, and the hours when asked', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    $previous = weeklyWeek();
    $current = $previous->next();

    weeklySave($this, [weeklyRow($project->id, [8, 6])])->assertOk();

    $structure = $this->postJson('/api/v1/projects/timesheets/matrix/copy-previous', ['week_iso' => $current->toString()])->assertOk();
    $structure->assertJsonCount(1, 'data.rows')->assertJsonPath('data.totals.total', '0.00');

    $this->postJson('/api/v1/projects/timesheets/matrix/copy-previous', ['week_iso' => $current->next()->toString(), 'include_hours' => true])->assertOk()
        ->assertJsonPath('data.totals.total', '14.00');
});

test('a discrepancy with the clocked attendance must be acknowledged and alerts the employee and HR', function (): void {
    Notification::fake();
    $hr = projectsUser($this, 'hr');
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    $dates = weeklyWeek()->dates();
    weeklyClocked([$dates[0] => '8.00']);

    weeklySave($this, [weeklyRow($project->id, [6])])->assertOk()
        ->assertJsonPath('data.attendance.has_discrepancy', true)
        ->assertJsonPath("data.attendance.daily.{$dates[0]}.status", 'UnderLogged')
        ->assertJsonPath("data.attendance.daily.{$dates[0]}.delta", '2.00');

    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString()])
        ->assertUnprocessable()->assertJsonValidationErrors(['acknowledge_discrepancy']);

    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true, 'discrepancy_note' => 'Internal training'])
        ->assertOk()->assertJsonPath('data.period.status', 'Submitted')->assertJsonPath('data.period.attendance_status', 'UnderLogged');

    Notification::assertSentTo([$this->member, $hr], TimesheetDiscrepancyNotification::class);
});

test('a matched week submits without acknowledgement and locks the grid', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    $dates = weeklyWeek()->dates();
    weeklyClocked([$dates[0] => '8.00', $dates[1] => '8.10']);

    weeklySave($this, [weeklyRow($project->id, [8, 8])])->assertOk()->assertJsonPath('data.attendance.has_discrepancy', false);
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString()])->assertOk();

    weeklySave($this, [weeklyRow($project->id, [1])])->assertStatus(409);
    $this->postJson('/api/v1/projects/timesheets/matrix/copy-previous', ['week_iso' => weeklyWeek()->toString()])->assertStatus(409);
});

test('both approval levels make the hours final: labour cost on the project and billable hours ready to bill', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member, '40.00', '90.00');
    projectsActAs($this, $this->member);
    weeklySave($this, [weeklyRow($project->id, [8, 2]), weeklyRow($project->id, [1], false, 'MEETING')])->assertOk();
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertOk();
    $period = TimesheetPeriod::query()->where('employee_id', $this->member->id)->firstOrFail();
    $entryIds = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->pluck('id')->all();

    // Project manager level first: the week stays submitted until the line manager decides.
    projectsActAs($this, $this->manager);
    $this->getJson('/api/v1/projects/timesheets/approvals/inbox?scope=pm')->assertOk()
        ->assertJsonCount(3, 'data.pm.entries')->assertJsonPath('data.pm.summary.revenue', '900.00')->assertJsonPath('data.pm.summary.cost', '440.00');
    $this->postJson('/api/v1/projects/timesheets/entries/pm-approve', ['entry_ids' => $entryIds])->assertOk()->assertJsonPath('data.approved', 3);
    expect($period->refresh()->status)->toBe('Submitted')->and(ProjectCostEntry::query()->count())->toBe(0);

    // Line manager level completes the approval.
    projectsActAs($this, $this->owner);
    $this->getJson('/api/v1/projects/timesheets/approvals/inbox?scope=line_manager')->assertOk()->assertJsonCount(1, 'data.line_manager.periods');
    $this->postJson('/api/v1/projects/timesheets/periods/approve', ['period_ids' => [$period->id]])->assertOk()->assertJsonPath('data.approved', 1);

    expect($period->refresh()->status)->toBe('Approved')
        ->and(ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->where('status', 'approved')->count())->toBe(3)
        ->and(ProjectTimesheet::query()->where('is_billable', true)->where('billing_status', 'ReadyToBill')->count())->toBe(2)
        ->and(ProjectTimesheet::query()->where('is_billable', false)->where('billing_status', 'Unbilled')->count())->toBe(1)
        ->and((float) ProjectCostEntry::query()->where('project_id', $project->id)->where('cost_category', 'labour')->sum('total_cost'))->toBe(440.0);

    $this->getJson('/api/v1/projects/timesheets/unbilled?project_id='.$project->id)->assertOk()
        ->assertJsonPath('data.totals.hours', '10.00')->assertJsonPath('data.totals.amount', '900.00')
        ->assertJsonPath('data.groups.0.project_id', $project->id);

    $this->postJson("/api/v1/projects/timesheets/periods/{$period->id}/lock")->assertOk()->assertJsonPath('data.status', 'Locked');
    projectsActAs($this, $this->member);
    weeklySave($this, [weeklyRow($project->id, [1])])->assertStatus(409);
});

test('the line manager approval alone does not finalise the week', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    weeklySave($this, [weeklyRow($project->id, [4])])->assertOk();
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertOk();
    $period = TimesheetPeriod::query()->where('employee_id', $this->member->id)->firstOrFail();

    projectsActAs($this, $this->owner);
    $this->postJson("/api/v1/projects/timesheets/periods/{$period->id}/approve")->assertOk();

    expect($period->refresh()->status)->toBe('Submitted')->and($period->line_manager_approved_at)->not->toBeNull()->and(ProjectCostEntry::query()->count())->toBe(0);
});

test('a rejection returns the whole week to the employee with the reason, and resubmission starts over', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    weeklySave($this, [weeklyRow($project->id, [4, 4])])->assertOk();
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertOk();
    $period = TimesheetPeriod::query()->where('employee_id', $this->member->id)->firstOrFail();
    $entry = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->firstOrFail();

    projectsActAs($this, $this->manager);
    $this->postJson("/api/v1/projects/timesheets/entries/{$entry->id}/pm-reject", ['reason' => ''])->assertUnprocessable();
    $this->postJson("/api/v1/projects/timesheets/entries/{$entry->id}/pm-reject", ['reason' => 'Wrong WBS node'])->assertOk()->assertJsonPath('data.status', 'Rejected');
    expect($entry->refresh()->approval_status)->toBe('Rejected')->and($entry->pm_rejection_reason)->toBe('Wrong WBS node');

    projectsActAs($this, $this->member);
    $this->getJson('/api/v1/projects/timesheets/matrix?week='.weeklyWeek()->toString())->assertOk()
        ->assertJsonPath('data.period.status', 'Rejected')->assertJsonPath('data.period.rejection_reason', 'Wrong WBS node')->assertJsonPath('data.period.is_editable', true);
    weeklySave($this, [weeklyRow($project->id, [4])])->assertOk();
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertOk()->assertJsonPath('data.period.status', 'Submitted');
    expect(ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->where('approval_status', 'Pending')->count())->toBe(1);
});

test('the line manager can reject a submitted week and nobody approves their own week without the role', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->manager);
    projectsActAs($this, $this->manager);
    weeklySave($this, [weeklyRow($project->id, [4])])->assertOk();
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertOk();
    $period = TimesheetPeriod::query()->where('employee_id', $this->manager->id)->firstOrFail();
    $entry = ProjectTimesheet::query()->where('timesheet_period_id', $period->id)->firstOrFail();

    $this->postJson("/api/v1/projects/timesheets/entries/{$entry->id}/pm-approve")->assertForbidden();
    $this->postJson("/api/v1/projects/timesheets/periods/{$period->id}/approve")->assertForbidden();

    projectsActAs($this, $this->owner);
    $this->postJson("/api/v1/projects/timesheets/periods/{$period->id}/reject", ['reason' => 'Missing travel time'])->assertOk()->assertJsonPath('data.status', 'Rejected');
});

test('a member cannot read another employee grid or approve hours', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    weeklySave($this, [weeklyRow($project->id, [4])])->assertOk();
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertOk();
    $period = TimesheetPeriod::query()->where('employee_id', $this->member->id)->firstOrFail();

    $other = projectsUser($this, 'member');
    projectsActAs($this, $other);
    $this->getJson('/api/v1/projects/timesheets/matrix?week='.weeklyWeek()->toString().'&employee_id='.$this->member->id)->assertForbidden();
    $this->postJson("/api/v1/projects/timesheets/periods/{$period->id}/approve")->assertForbidden();
    $this->getJson('/api/v1/projects/timesheets/unbilled')->assertForbidden();

    projectsActAs($this, $this->owner);
    $this->getJson('/api/v1/projects/timesheets/matrix?week='.weeklyWeek()->toString().'&employee_id='.$this->member->id)->assertOk()->assertJsonPath('data.totals.total', '4.00');
});

test('timesheets of another company are not visible', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    weeklySave($this, [weeklyRow($project->id, [4])])->assertOk();

    $stranger = projectsUser($this, 'owner', $this->otherTenant);
    projectsActAs($this, $stranger, $this->otherTenant);
    $this->getJson('/api/v1/projects/timesheets/matrix?week='.weeklyWeek()->toString().'&employee_id='.$this->member->id)->assertUnprocessable();
    $this->getJson('/api/v1/projects/timesheets/matrix?week='.weeklyWeek()->toString())->assertOk()->assertJsonPath('data.totals.total', '0.00');
});

test('the reconciliation reports days and weeks against the clocked attendance', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    $dates = weeklyWeek()->dates();
    weeklyClocked([$dates[0] => '8.00', $dates[1] => '8.00', $dates[2] => '9.00', $dates[3] => '8.00']);
    weeklySave($this, [weeklyRow($project->id, [8, 9, 8, 0, 5])])->assertOk();

    $response = $this->getJson("/api/v1/projects/timesheets/reconciliation?from={$dates[0]}&to={$dates[6]}")->assertOk();
    $days = collect($response->json('data.days'))->keyBy('date');

    expect($days[$dates[0]]['status'])->toBe('Matched')
        ->and($days[$dates[1]]['status'])->toBe('OverLogged')->and($days[$dates[1]]['delta'])->toBe('-1.00')
        ->and($days[$dates[2]]['status'])->toBe('UnderLogged')->and($days[$dates[2]]['delta'])->toBe('1.00')
        ->and($days[$dates[3]]['status'])->toBe('UnderLogged')
        ->and($days[$dates[4]]['status'])->toBe('MissingAttendance')
        ->and($days[$dates[5]]['status'])->toBe('Matched');
    $response->assertJsonPath('data.regime', 'CH')->assertJsonPath('data.weeks.0.week_iso', weeklyWeek()->toString())->assertJsonPath('data.weeks.0.attendance_hours', '33.00')->assertJsonPath('data.weeks.0.logged_hours', '30.00');
});

test('the weekly ceiling of the regime raises a flag', function (): void {
    projectsActAs($this, $this->member);
    $dates = weeklyWeek()->dates();
    weeklyClocked(array_fill_keys(array_slice($dates, 0, 5), '10.00'), 'IT');

    $this->getJson("/api/v1/projects/timesheets/reconciliation?from={$dates[0]}&to={$dates[6]}")->assertOk()
        ->assertJsonPath('data.regime', 'IT')->assertJsonPath('data.weeks.0.flags.0', 'WEEKLY_MAX_EXCEEDED');
});

test('the options list open projects with their pickers', function (): void {
    $project = projectsProject($this);
    projectsActAs($this, $this->member);

    $this->getJson('/api/v1/projects/timesheets/options')->assertOk()
        ->assertJsonPath('data.projects.0.id', $project->id)
        ->assertJsonPath('data.currencies', ['CHF', 'EUR'])
        ->assertJsonFragment(['code' => 'MILEAGE', 'label_key' => 'PROJECT_TIMESHEETS.CATEGORY_MILEAGE', 'is_mileage' => true]);
});

test('hours already invoiced leave the billing queue', function (): void {
    $project = projectsProject($this);
    projectsRateCard($this, $this->member);
    projectsActAs($this, $this->member);
    weeklySave($this, [weeklyRow($project->id, [4])])->assertOk();
    $this->postJson('/api/v1/projects/timesheets/periods/submit', ['week_iso' => weeklyWeek()->toString(), 'acknowledge_discrepancy' => true])->assertOk();
    $period = TimesheetPeriod::query()->where('employee_id', $this->member->id)->firstOrFail();

    projectsActAs($this, $this->manager);
    $this->postJson('/api/v1/projects/timesheets/entries/pm-approve', ['entry_ids' => ProjectTimesheet::query()->pluck('id')->all()])->assertOk();
    projectsActAs($this, $this->owner);
    $this->postJson('/api/v1/projects/timesheets/periods/approve', ['period_ids' => [$period->id]])->assertOk();
    $this->getJson('/api/v1/projects/timesheets/unbilled')->assertOk()->assertJsonPath('data.totals.hours', '4.00');

    ProjectTimesheet::query()->update(['invoice_id' => (string) Str::uuid()]);
    $this->getJson('/api/v1/projects/timesheets/unbilled')->assertOk()->assertJsonPath('data.totals.hours', '0.00')->assertJsonCount(0, 'data.groups');
    expect(ProjectTimesheet::query()->where('billing_status', 'Billed')->count())->toBe(1);
});
