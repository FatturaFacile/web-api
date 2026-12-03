<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\QualityMaintenance\Models\PlanExtension;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    qmcSetUp($this);
    $this->asset = qmcAsset($this, ['name' => 'Press']);
});

test('the calendar recurrence is converted into the frequency in days of the asset module', function (string $unit, int $interval, int $days): void {
    $plan = qmcMaintenancePlan($this, (string) $this->asset->id, ['recurrence_unit' => $unit, 'recurrence_interval' => $interval, 'name' => "Every {$interval} {$unit}"]);

    expect($plan['frequency_days'])->toEqual($days)->and($plan['recurrence_unit'])->toBe($unit)->and($plan['recurrence_interval'])->toBe($interval);
})->with([
    'daily' => ['daily', 1, 1],
    'every 3 days' => ['daily', 3, 3],
    'weekly' => ['weekly', 1, 7],
    'every 2 weeks' => ['weekly', 2, 14],
    'monthly' => ['monthly', 1, 30],
    'every 2 months' => ['monthly', 2, 60],
    'quarterly' => ['quarterly', 1, 90],
    'yearly' => ['yearly', 1, 365],
    'custom is a number of days' => ['custom', 45, 45],
]);

test('a plan is created with its extension and read back', function (): void {
    $plan = $this->postJson(QMC_API.'/plans', [
        'asset_id' => (string) $this->asset->id, 'name' => 'Quarterly inspection', 'strategy' => 'preventive', 'recurrence_unit' => 'quarterly', 'recurrence_interval' => 1,
        'next_due_date' => now()->addDays(40)->toDateString(), 'lead_time_days' => 5, 'estimated_duration_hours' => 3.5, 'estimated_cost' => 400, 'loto_required' => true,
        'safety_instructions' => 'Lock out and tag out the main switch', 'required_skills' => ['hydraulics', 'electrical'],
        'checklist' => [['title' => 'Bleed the circuit', 'required' => true, 'sort' => 1], ['title' => 'Check the seals', 'required' => false, 'sort' => 0]],
    ])->assertCreated()
        ->assertJsonPath('data.name', 'Quarterly inspection')
        ->assertJsonPath('data.asset_id', (string) $this->asset->id)
        ->assertJsonPath('data.asset_name', 'Press')
        ->assertJsonPath('data.strategy', 'preventive')
        ->assertJsonPath('data.maintenance_type', 'preventive')
        ->assertJsonPath('data.trigger_type', 'time')
        ->assertJsonPath('data.frequency_days', 90)
        ->assertJsonPath('data.lead_time_days', 5)
        ->assertJsonPath('data.next_due_date', now()->addDays(40)->toDateString())
        ->assertJsonPath('data.loto_required', true)
        ->assertJsonPath('data.safety_instructions', 'Lock out and tag out the main switch')
        ->assertJsonPath('data.required_skills', ['hydraulics', 'electrical'])
        ->assertJsonPath('data.is_active', true)
        ->assertJsonPath('data.is_due', false)
        ->assertJsonPath('data.has_open_work_order', false)
        ->assertJsonPath('data.days_to_due', 40)
        ->json('data');

    // The checklist is returned in the order of its sort key.
    expect(array_column($plan['checklist'], 'title'))->toBe(['Check the seals', 'Bleed the circuit'])->and($plan['plan_code'])->toStartWith('MPLAN-');
    expect(PlanExtension::query()->where('plan_id', $plan['id'])->count())->toBe(1);

    $this->getJson(QMC_API.'/plans/'.$plan['id'])->assertOk()->assertJsonPath('data.id', $plan['id']);
    $this->getJson(QMC_API.'/plans')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1);
    $this->getJson(QMC_API.'/plans?asset_id='.$this->asset->id)->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/plans?strategy=predictive')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/plans?strategy=preventive')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/plans?q=quarterly')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/plans?due=1')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/plans/'.Str::uuid())->assertNotFound();
});

test('the plan is validated', function (): void {
    $base = ['asset_id' => (string) $this->asset->id, 'name' => 'Plan'];

    qmcAssertInvalid($this->postJson(QMC_API.'/plans', ['name' => 'Plan']), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', ['asset_id' => (string) Str::uuid(), 'name' => 'Plan']), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', ['asset_id' => (string) $this->asset->id]), 'name');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['recurrence_unit' => 'fortnightly']), 'recurrence_unit');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['recurrence_interval' => 0]), 'recurrence_interval');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['strategy' => 'hope']), 'strategy');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['trigger_type' => 'meter']), 'meter_code');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['trigger_type' => 'meter', 'meter_code' => 'hours']), 'meter_interval_units');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['trigger_type' => 'meter', 'meter_code' => 'hours', 'meter_interval_units' => 0]), 'meter_interval_units');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['checklist' => [['required' => true]]]), 'checklist.0.title');
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['plan_code' => 'bad code']), 'plan_code');

    qmcMaintenancePlan($this, (string) $this->asset->id, ['plan_code' => 'PM-001']);
    qmcAssertInvalid($this->postJson(QMC_API.'/plans', $base + ['plan_code' => 'PM-001']), 'plan_code');

    expect(MaintenancePlan::query()->count())->toBe(1);
});

test('a predictive strategy gives a predictive maintenance type', function (): void {
    $plan = qmcMaintenancePlan($this, (string) $this->asset->id, ['strategy' => 'predictive']);

    expect($plan['strategy'])->toBe('predictive')->and($plan['maintenance_type'])->toBe('predictive');

    $this->getJson(QMC_API.'/plans?strategy=predictive')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/plans?strategy=preventive')->assertOk()->assertJsonCount(0, 'data');
});

test('a plan is changed and its recurrence recomputed', function (): void {
    $plan = qmcMaintenancePlan($this, (string) $this->asset->id);

    $this->putJson(QMC_API.'/plans/'.$plan['id'], ['recurrence_unit' => 'weekly', 'recurrence_interval' => 3, 'name' => 'Every three weeks', 'is_active' => false])->assertOk()
        ->assertJsonPath('data.frequency_days', 21)
        ->assertJsonPath('data.recurrence_unit', 'weekly')
        ->assertJsonPath('data.recurrence_interval', 3)
        ->assertJsonPath('data.name', 'Every three weeks')
        ->assertJsonPath('data.is_active', false);

    // A change of the interval alone keeps the unit.
    $this->putJson(QMC_API.'/plans/'.$plan['id'], ['recurrence_interval' => 2])->assertOk()->assertJsonPath('data.frequency_days', 14);

    $this->putJson(QMC_API.'/plans/'.$plan['id'], ['strategy' => 'predictive'])->assertOk()->assertJsonPath('data.strategy', 'predictive')->assertJsonPath('data.maintenance_type', 'predictive');
    $this->putJson(QMC_API.'/plans/'.$plan['id'], ['checklist' => [['title' => 'Only step']]])->assertOk()->assertJsonCount(1, 'data.checklist');

    $this->getJson(QMC_API.'/plans?is_active=0')->assertOk()->assertJsonCount(1, 'data');
    qmcAssertInvalid($this->putJson(QMC_API.'/plans/'.$plan['id'], ['recurrence_unit' => 'never']), 'recurrence_unit');
});

test('a plan is due when its date, minus the lead time, has come', function (): void {
    qmcMaintenancePlan($this, (string) $this->asset->id, ['name' => 'Past due', 'next_due_date' => now()->subDays(2)->toDateString()]);
    qmcMaintenancePlan($this, (string) $this->asset->id, ['name' => 'Inside the lead time', 'next_due_date' => now()->addDays(3)->toDateString(), 'lead_time_days' => 5]);
    qmcMaintenancePlan($this, (string) $this->asset->id, ['name' => 'Later', 'next_due_date' => now()->addDays(30)->toDateString()]);

    $plans = collect($this->getJson(QMC_API.'/plans')->assertOk()->assertJsonCount(3, 'data')->json('data'))->keyBy('name');

    expect($plans['Past due']['is_due'])->toBeTrue()->and($plans['Past due']['due_reason'])->toBe('time')->and($plans['Past due']['days_to_due'])->toBe(-2)
        ->and($plans['Inside the lead time']['is_due'])->toBeTrue()
        ->and($plans['Later']['is_due'])->toBeFalse()->and($plans['Later']['due_reason'])->toBeNull();

    // The due filter looks at the due date only, the lead time is applied by is_due.
    $this->getJson(QMC_API.'/plans?due=1')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Past due');
});

test('a plan based on a meter is due when the meter reaches the next due value', function (): void {
    $this->postJson(QMC_API.'/assets/'.$this->asset->id.'/meter', ['operating_hours' => 100])->assertOk();

    $plan = qmcMaintenancePlan($this, (string) $this->asset->id, ['name' => 'Oil change', 'trigger_type' => 'meter', 'meter_code' => 'hours', 'meter_interval_units' => 500]);

    expect($plan['next_due_meter'])->toEqual(600.0)->and($plan['last_meter_reading'])->toEqual(100.0)->and($plan['current_meter'])->toEqual(100.0)->and($plan['is_due'])->toBeFalse();

    $this->postJson(QMC_API.'/assets/'.$this->asset->id.'/meter', ['operating_hours' => 599.5])->assertOk();
    $this->getJson(QMC_API.'/plans/'.$plan['id'])->assertOk()->assertJsonPath('data.is_due', false);

    $this->postJson(QMC_API.'/assets/'.$this->asset->id.'/meter', ['operating_hours' => 600])->assertOk();
    $this->getJson(QMC_API.'/plans/'.$plan['id'])->assertOk()->assertJsonPath('data.is_due', true)->assertJsonPath('data.due_reason', 'meter')->assertJsonPath('data.current_meter', 600.0);
});

test('the work order of a plan is opened by hand with the checklist as tasks and only once', function (): void {
    $plan = qmcMaintenancePlan($this, (string) $this->asset->id, ['loto_required' => true]);

    $workOrder = $this->postJson(QMC_API.'/plans/'.$plan['id'].'/generate-work-order')->assertCreated()
        ->assertJsonPath('data.kind', 'preventive')
        ->assertJsonPath('data.plan_id', $plan['id'])
        ->assertJsonPath('data.status', 'scheduled')
        ->assertJsonPath('data.stops_asset', true)
        ->assertJsonPath('data.asset_id', (string) $this->asset->id)
        ->assertJsonCount(2, 'data.tasks')
        ->assertJsonPath('data.tasks.0.title', 'Check oil level')
        ->assertJsonPath('data.tasks.0.is_required', true)
        ->assertJsonPath('data.tasks.1.is_required', false)
        ->assertJsonPath('data.required_tasks_pending', 1)
        ->json('data');

    $this->getJson(QMC_API.'/plans/'.$plan['id'])->assertOk()->assertJsonPath('data.has_open_work_order', true);

    // The plan already has an open work order.
    $this->postJson(QMC_API.'/plans/'.$plan['id'].'/generate-work-order')->assertStatus(422)->assertJsonValidationErrors(['plan']);

    // Once cancelled a new one can be opened, on the date asked.
    $this->postJson(QMC_API.'/work-orders/'.$workOrder['id'].'/cancel')->assertOk();
    $this->postJson(QMC_API.'/plans/'.$plan['id'].'/generate-work-order', ['scheduled_date' => now()->addDays(3)->toDateString()])->assertCreated()
        ->assertJsonPath('data.scheduled_date', now()->addDays(3)->toDateString());
});

test('an inactive plan opens no work order', function (): void {
    $plan = qmcMaintenancePlan($this, (string) $this->asset->id);
    $this->putJson(QMC_API.'/plans/'.$plan['id'], ['is_active' => false])->assertOk();

    qmcAssertInvalid($this->postJson(QMC_API.'/plans/'.$plan['id'].'/generate-work-order'), 'plan');
    $this->postJson(QMC_API.'/plans/'.Str::uuid().'/generate-work-order')->assertNotFound();
});
