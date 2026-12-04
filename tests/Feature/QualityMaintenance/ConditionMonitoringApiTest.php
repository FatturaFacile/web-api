<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    qmcSetUp($this);
    $this->asset = qmcAsset($this, ['name' => 'Spindle']);
});

/**
 * Records one reading and answers the evaluated reading.
 *
 * @return array<string, mixed>
 */
function qmcReading(object $test, string $ruleId, float $value, array $extra = []): array
{
    // Every reading gets its own minute so that "the latest reading" is never a tie within the same second.
    static $sequence = 0;
    $readAt = now()->subHours(6)->addMinutes(++$sequence)->toDateTimeString();

    return $test->postJson(QMC_API.'/readings', ['rule_id' => $ruleId, 'value' => $value, 'read_at' => $readAt] + $extra)->assertCreated()->json('data.0');
}

function qmcOperationalStatus(object $test, string $assetId): string
{
    return (string) $test->getJson(QMC_API.'/assets/'.$assetId.'/profile')->assertOk()->json('data.operational_status');
}

test('a rule is created, listed, changed and deleted', function (): void {
    $rule = $this->postJson(QMC_API.'/condition-rules', [
        'asset_id' => (string) $this->asset->id, 'name' => 'Spindle vibration', 'parameter_code' => 'vib_rms', 'unit' => 'mm/s', 'direction' => 'above',
        'warning_threshold' => 4.5, 'critical_threshold' => 7.1, 'auto_work_order' => true, 'cooldown_hours' => 24,
    ])->assertCreated()
        ->assertJsonPath('data.name', 'Spindle vibration')
        ->assertJsonPath('data.direction', 'above')
        ->assertJsonPath('data.warning_threshold', 4.5)
        ->assertJsonPath('data.critical_threshold', 7.1)
        ->assertJsonPath('data.auto_work_order', true)
        ->assertJsonPath('data.is_active', true)
        ->assertJsonPath('data.asset_name', 'Spindle')
        ->json('data');

    $this->getJson(QMC_API.'/condition-rules')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1);
    $this->getJson(QMC_API.'/condition-rules?asset_id='.$this->asset->id)->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/condition-rules?is_active=0')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(QMC_API.'/condition-rules?q=vib')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(QMC_API.'/condition-rules/'.$rule['id'])->assertOk()->assertJsonPath('data.parameter_code', 'vib_rms');

    $this->putJson(QMC_API.'/condition-rules/'.$rule['id'], ['warning_threshold' => 5, 'is_active' => false])->assertOk()
        ->assertJsonPath('data.warning_threshold', 5.0)->assertJsonPath('data.critical_threshold', 7.1)->assertJsonPath('data.is_active', false);
    $this->getJson(QMC_API.'/condition-rules?is_active=0')->assertOk()->assertJsonCount(1, 'data');

    $this->deleteJson(QMC_API.'/condition-rules/'.$rule['id'])->assertOk();
    $this->getJson(QMC_API.'/condition-rules/'.$rule['id'])->assertNotFound();
});

test('the rule is validated and its thresholds must be reached warning first', function (): void {
    $payload = ['asset_id' => (string) $this->asset->id, 'name' => 'Pressure', 'parameter_code' => 'press', 'direction' => 'above', 'warning_threshold' => 4, 'critical_threshold' => 8];

    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', ['warning_threshold' => 9] + $payload), 'critical_threshold');
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', ['direction' => 'below'] + $payload), 'critical_threshold');
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', ['direction' => 'sideways'] + $payload), 'direction');
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', ['parameter_code' => 'bad code'] + $payload), 'parameter_code');
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', ['asset_id' => (string) Str::uuid()] + $payload), 'asset_id');
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', collect($payload)->except('name')->all()), 'name');
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', ['cooldown_hours' => -1] + $payload), 'cooldown_hours');

    // A plan of another asset cannot be linked.
    $otherAsset = qmcAsset($this);
    $plan = qmcMaintenancePlan($this, (string) $otherAsset->id);
    qmcAssertInvalid($this->postJson(QMC_API.'/condition-rules', ['plan_id' => $plan['id']] + $payload), 'plan_id');

    // The thresholds of an existing rule are checked together with the stored ones.
    $rule = qmcRule($this, (string) $this->asset->id);
    qmcAssertInvalid($this->putJson(QMC_API.'/condition-rules/'.$rule['id'], ['warning_threshold' => 10]), 'critical_threshold');
    qmcAssertInvalid($this->putJson(QMC_API.'/condition-rules/'.$rule['id'], ['asset_id' => (string) $otherAsset->id]), 'asset_id');

    expect(ConditionRule::query()->count())->toBe(1);
});

test('a reading is evaluated against the thresholds in the direction of the rule', function (): void {
    $above = qmcRule($this, (string) $this->asset->id, ['auto_work_order' => false]);
    $below = qmcRule($this, (string) $this->asset->id, ['name' => 'Oil pressure', 'parameter_code' => 'oil_press', 'direction' => 'below', 'warning_threshold' => 3, 'critical_threshold' => 1, 'auto_work_order' => false]);

    expect(qmcReading($this, $above['id'], 2.0)['status'])->toBe('normal')
        ->and(qmcReading($this, $above['id'], 4.5)['status'])->toBe('warning')
        ->and(qmcReading($this, $above['id'], 7.1)['status'])->toBe('critical')
        ->and(qmcReading($this, $below['id'], 5.0)['status'])->toBe('normal')
        ->and(qmcReading($this, $below['id'], 3.0)['status'])->toBe('warning')
        ->and(qmcReading($this, $below['id'], 0.5)['status'])->toBe('critical');

    $this->getJson(QMC_API.'/readings')->assertOk()->assertJsonCount(6, 'data')->assertJsonPath('meta.total', 6);
    $this->getJson(QMC_API.'/readings?status=critical')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(QMC_API.'/readings?rule_id='.$below['id'])->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(QMC_API.'/readings?asset_id='.$this->asset->id.'&status=warning')->assertOk()->assertJsonCount(2, 'data');
});

test('a reading carries its rule and unit and a batch is stored in one call', function (): void {
    $rule = qmcRule($this, (string) $this->asset->id, ['auto_work_order' => false]);

    $batch = $this->postJson(QMC_API.'/readings', ['readings' => [
        ['rule_id' => $rule['id'], 'value' => 1.0, 'read_at' => now()->subHours(2)->toDateTimeString(), 'source' => 'sensor'],
        ['rule_id' => $rule['id'], 'value' => 5.0, 'read_at' => now()->subHour()->toDateTimeString(), 'source' => 'sensor'],
    ]])->assertCreated()->assertJsonCount(2, 'data')->json('data');

    expect(array_column($batch, 'status'))->toBe(['normal', 'warning'])
        ->and($batch[0]['rule_name'])->toBe('Spindle vibration')
        ->and($batch[0]['parameter_code'])->toBe('vib_rms')
        ->and($batch[0]['unit'])->toBe('mm/s')
        ->and($batch[0]['source'])->toBe('sensor')
        ->and($batch[1]['value'])->toEqual(5.0);

    expect(qmcReading($this, $rule['id'], 2.0)['source'])->toBe('manual');

    qmcAssertInvalid($this->postJson(QMC_API.'/readings', ['readings' => []]), 'readings');
    qmcAssertInvalid($this->postJson(QMC_API.'/readings', ['rule_id' => $rule['id']]), 'readings.0.value');
    qmcAssertInvalid($this->postJson(QMC_API.'/readings', ['rule_id' => (string) Str::uuid(), 'value' => 1]), 'readings.0.rule_id');
});

test('a reading of an inactive rule is refused', function (): void {
    $rule = qmcRule($this, (string) $this->asset->id);
    $this->putJson(QMC_API.'/condition-rules/'.$rule['id'], ['is_active' => false])->assertOk();

    qmcAssertInvalid($this->postJson(QMC_API.'/readings', ['rule_id' => $rule['id'], 'value' => 9]), 'rule_id');
    expect(ConditionReading::query()->count())->toBe(0);
});

test('a warning reading degrades an operational asset and a normal one lets it recover', function (): void {
    $rule = qmcRule($this, (string) $this->asset->id, ['auto_work_order' => false]);
    $assetId = (string) $this->asset->id;

    qmcReading($this, $rule['id'], 1.0);
    expect(qmcOperationalStatus($this, $assetId))->toBe('operational');

    qmcReading($this, $rule['id'], 5.0);
    expect(qmcOperationalStatus($this, $assetId))->toBe('degraded');

    qmcReading($this, $rule['id'], 8.0);
    expect(qmcOperationalStatus($this, $assetId))->toBe('degraded');

    qmcReading($this, $rule['id'], 1.0);
    expect(qmcOperationalStatus($this, $assetId))->toBe('operational');
});

test('the asset stays degraded while another rule of it is still in warning', function (): void {
    $vibration = qmcRule($this, (string) $this->asset->id, ['auto_work_order' => false]);
    $temperature = qmcRule($this, (string) $this->asset->id, ['name' => 'Temperature', 'parameter_code' => 'temp', 'warning_threshold' => 60, 'critical_threshold' => 80, 'auto_work_order' => false]);
    $assetId = (string) $this->asset->id;

    qmcReading($this, $vibration['id'], 5.0);
    qmcReading($this, $temperature['id'], 65.0);
    qmcReading($this, $vibration['id'], 1.0);
    expect(qmcOperationalStatus($this, $assetId))->toBe('degraded');

    qmcReading($this, $temperature['id'], 30.0);
    expect(qmcOperationalStatus($this, $assetId))->toBe('operational');
});

test('a critical reading opens one predictive work order and the cooldown and the open work order prevent another one', function (): void {
    $rule = qmcRule($this, (string) $this->asset->id);
    $assetId = (string) $this->asset->id;

    // A warning opens nothing.
    expect(qmcReading($this, $rule['id'], 5.0)['work_order_id'])->toBeNull();
    $this->getJson(QMC_API.'/work-orders')->assertOk()->assertJsonCount(0, 'data');

    $critical = qmcReading($this, $rule['id'], 7.6);
    expect($critical['status'])->toBe('critical')->and($critical['work_order_id'])->not->toBeNull();

    $this->getJson(QMC_API.'/work-orders/'.$critical['work_order_id'])->assertOk()
        ->assertJsonPath('data.kind', 'predictive')
        ->assertJsonPath('data.maintenance_type', 'predictive')
        ->assertJsonPath('data.priority', 'high')
        ->assertJsonPath('data.status', 'scheduled')
        ->assertJsonPath('data.asset_id', $assetId)
        ->assertJsonPath('data.condition_rule_id', $rule['id'])
        ->assertJsonPath('data.title', 'Spindle vibration');

    expect(qmcOperationalStatus($this, $assetId))->toBe('degraded');
    expect(ConditionRule::query()->findOrFail($rule['id'])->last_triggered_at)->not->toBeNull();

    // The rule already has an open work order: a second critical reading opens nothing.
    expect(qmcReading($this, $rule['id'], 9.0)['work_order_id'])->toBeNull();
    expect(MaintenanceWorkOrder::query()->where('maintenance_type', 'predictive')->count())->toBe(1);

    // Cancelled, the cooldown of 24 hours still holds.
    $this->postJson(QMC_API.'/work-orders/'.$critical['work_order_id'].'/cancel', ['reason' => 'False alarm'])->assertOk();
    expect(qmcReading($this, $rule['id'], 9.0)['work_order_id'])->toBeNull();
    expect(MaintenanceWorkOrder::query()->where('maintenance_type', 'predictive')->count())->toBe(1);

    // Without a cooldown the next critical reading opens a new one.
    $this->putJson(QMC_API.'/condition-rules/'.$rule['id'], ['cooldown_hours' => 0])->assertOk();
    $again = qmcReading($this, $rule['id'], 9.5);
    expect($again['work_order_id'])->not->toBeNull()->and($again['work_order_id'])->not->toBe($critical['work_order_id']);
    expect(MaintenanceWorkOrder::query()->where('maintenance_type', 'predictive')->where('status', 'scheduled')->count())->toBe(1);
});

test('a rule without automatic work orders only records the critical reading', function (): void {
    $rule = qmcRule($this, (string) $this->asset->id, ['auto_work_order' => false]);

    expect(qmcReading($this, $rule['id'], 9.0)['work_order_id'])->toBeNull();
    $this->getJson(QMC_API.'/work-orders')->assertOk()->assertJsonCount(0, 'data');
});

test('the work order of a critical reading takes the checklist of the plan of the rule', function (): void {
    $plan = qmcMaintenancePlan($this, (string) $this->asset->id, ['name' => 'Vibration analysis', 'strategy' => 'predictive', 'checklist' => [['title' => 'Capture the spectrum', 'required' => true]]]);
    $rule = qmcRule($this, (string) $this->asset->id, ['plan_id' => $plan['id']]);

    $reading = qmcReading($this, $rule['id'], 8.0);

    $this->getJson(QMC_API.'/work-orders/'.$reading['work_order_id'])->assertOk()
        ->assertJsonPath('data.plan_id', $plan['id'])
        ->assertJsonCount(1, 'data.tasks')
        ->assertJsonPath('data.tasks.0.title', 'Capture the spectrum')
        ->assertJsonPath('data.required_tasks_pending', 1);
});
