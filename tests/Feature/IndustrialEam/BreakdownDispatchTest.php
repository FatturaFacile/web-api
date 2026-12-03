<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\IndustrialEam\Models\EamAsset;
use Modules\IndustrialEam\Models\EamCapacityBlock;
use Modules\IndustrialEam\Models\EamWorkOrder;
use Modules\IndustrialEam\Notifications\BreakdownDispatchedNotification;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
});

afterEach(function (): void {
    eamThaw();
});

it('reports a breakdown by scanned QR tag and stops the machine', function (): void {
    $stoppedAt = eamFreeze('2027-05-10 14:30:00');
    $workCenterId = (string) Str::uuid();
    $assetId = eamAsset($this, 'BD-A', 'machine', null, ['criticality_class' => 'A_CriticalBottleneck', 'work_center_id' => $workCenterId]);

    $response = $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_tag_qr' => 'EAM:BD-A', 'failure_description' => 'Press hydraulics lost pressure'])->assertCreated();

    $response->assertJsonPath('data.asset_id', $assetId)
        ->assertJsonPath('data.maintenance_type', 'CorrectiveBreakdown')
        ->assertJsonPath('data.priority', 'CriticalLineStop')
        ->assertJsonPath('data.status', 'Open')
        ->assertJsonPath('data.requires_loto', true)
        ->assertJsonPath('data.safety_permit_signed', false)
        ->assertJsonPath('data.reported_via', 'qr')
        ->assertJsonPath('data.failure_description', 'Press hydraulics lost pressure')
        ->assertJsonPath('data.reported_by_operator_id', (string) $this->actor->id)
        ->assertJsonPath('data.asset.status', 'breakdown_stopped')
        ->assertJsonPath('data.machine_restarted_at', null)
        ->assertJsonPath('data.running_downtime_minutes', 0);

    expect(CarbonImmutable::parse($response->json('data.machine_stopped_at'))->equalTo($stoppedAt))->toBeTrue()
        ->and($response->json('data.loto_steps'))->toHaveCount(8)
        ->and($response->json('data.loto_template_code'))->toBe('LOTO_IT_DLGS81');

    $this->getJson(EAM_API."/assets/{$assetId}")->assertOk()->assertJsonPath('data.status', 'breakdown_stopped')->assertJsonPath('data.open_work_orders', 1);

    // The work center is blocked from the stop on, with no end until the machine restarts.
    $block = EamCapacityBlock::query()->withoutGlobalScopes()->where('work_order_id', $response->json('data.id'))->firstOrFail();
    expect($block->kind->value)->toBe('breakdown')
        ->and($block->work_center_id)->toBe($workCenterId)
        ->and($block->starts_at->equalTo($stoppedAt))->toBeTrue()
        ->and($block->ends_at)->toBeNull()
        ->and($block->released_at)->toBeNull();
});

it('reports a breakdown by asset id and sets the priority from the criticality class', function (string $class, string $priority): void {
    $assetId = eamAsset($this, 'BD-'.Str::upper(Str::random(5)), 'machine', null, ['criticality_class' => $class]);

    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Stopped'])->assertCreated()
        ->assertJsonPath('data.priority', $priority)
        ->assertJsonPath('data.reported_via', 'terminal')
        ->assertJsonPath('data.status', 'Open');
})->with([
    'class A' => ['A_CriticalBottleneck', 'CriticalLineStop'],
    'class B' => ['B_Important', 'High'],
    'class C' => ['C_Standard', 'Medium'],
]);

it('lets the reporter set the priority explicitly', function (): void {
    $assetId = eamAsset($this, 'BD-PRIO', 'machine', null, ['criticality_class' => 'A_CriticalBottleneck']);

    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Minor', 'priority' => 'Low'])->assertCreated()->assertJsonPath('data.priority', 'Low');
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => eamAsset($this, 'BD-PRIO2'), 'failure_description' => 'Minor', 'priority' => 'Urgentissimo'])->assertStatus(422)->assertJsonValidationErrors(['priority']);
});

it('assigns the technician and alerts the maintenance team', function (): void {
    Notification::fake();
    $technician = tfrUserWithRole((string) $this->tenant->id, 'technician');
    $assetId = eamAsset($this, 'BD-TECH', 'machine', null, ['criticality_class' => 'B_Important']);

    $response = $this->postJson(EAM_API.'/work-orders/breakdown', [
        'asset_id' => $assetId,
        'failure_description' => 'Conveyor jammed',
        'assigned_technician_id' => (string) $technician->id,
        'failure_code_iso14224' => 'FM-BRD',
    ])->assertCreated();

    $response->assertJsonPath('data.status', 'Assigned')
        ->assertJsonPath('data.assigned_technician_id', (string) $technician->id)
        ->assertJsonPath('data.assigned_technician_name', $technician->name)
        ->assertJsonPath('data.failure_code_iso14224', 'FM-BRD');

    Notification::assertSentTo($technician, BreakdownDispatchedNotification::class, static fn (BreakdownDispatchedNotification $notification): bool => $notification->workOrderId === $response->json('data.id')
        && $notification->priority === 'High'
        && $notification->assetCode === 'BD-TECH');

    // The company roles of the maintenance team are alerted as well, once.
    Notification::assertSentToTimes($this->actor, BreakdownDispatchedNotification::class, 1);
    Notification::assertSentToTimes($technician, BreakdownDispatchedNotification::class, 1);
});

it('stores the dispatch as a database notification for the technician', function (): void {
    $technician = tfrUserWithRole((string) $this->tenant->id, 'technician');
    $assetId = eamAsset($this, 'BD-DB');

    $workOrderId = eamBreakdown($this, $assetId, ['assigned_technician_id' => (string) $technician->id]);

    $rows = DB::table('notifications')->where('notifiable_id', (string) $technician->id)->get();
    expect($rows)->toHaveCount(1);

    $payload = (array) json_decode((string) $rows->first()->data, true);
    expect($payload['work_order_id'])->toBe($workOrderId)
        ->and($payload['asset_code'])->toBe('BD-DB')
        ->and($payload['title_key'])->toBe('EAM.NOTIFY.TITLE_BREAKDOWN');
});

it('does not alert anybody again when a second breakdown is refused', function (): void {
    Notification::fake();
    $assetId = eamAsset($this, 'BD-NOISE');

    eamBreakdown($this, $assetId);
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Again'])->assertStatus(409);

    Notification::assertSentToTimes($this->actor, BreakdownDispatchedNotification::class, 1);
});

it('refuses a second open breakdown on the same asset', function (): void {
    $assetId = eamAsset($this, 'BD-TWICE');
    $first = eamBreakdown($this, $assetId);
    $number = $this->getJson(EAM_API."/work-orders/{$first}")->json('data.work_order_number');

    $response = $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Again']);
    eamAssertProblem($response, 409, 'breakdown_already_open');
    expect($response->json('context.work_order_id'))->toBe($first)
        ->and($response->json('context.work_order_number'))->toBe($number)
        ->and($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.breakdown_already_open', ['work_order_number' => $number]));

    // The same through the QR tag.
    eamAssertProblem($this->postJson(EAM_API.'/work-orders/breakdown', ['asset_tag_qr' => 'EAM:BD-TWICE', 'failure_description' => 'Again']), 409, 'breakdown_already_open');

    expect(EamWorkOrder::query()->withoutGlobalScopes()->where('asset_id', $assetId)->count())->toBe(1);
});

it('accepts a new breakdown once the previous one is completed', function (): void {
    $assetId = eamAsset($this, 'BD-AGAIN');
    eamFreeze('2027-05-10 08:00:00');
    eamClosedBreakdown($this, $assetId, 30);

    $this->getJson(EAM_API."/assets/{$assetId}")->assertOk()->assertJsonPath('data.status', 'operational');
    eamBreakdown($this, $assetId);
    $this->getJson(EAM_API."/assets/{$assetId}")->assertOk()->assertJsonPath('data.status', 'breakdown_stopped')->assertJsonPath('data.open_work_orders', 1);
});

it('allows an open breakdown on each of two assets', function (): void {
    eamBreakdown($this, eamAsset($this, 'BD-ONE'));
    eamBreakdown($this, eamAsset($this, 'BD-TWO'));

    $this->getJson(EAM_API.'/work-orders?maintenance_type=CorrectiveBreakdown')->assertOk()->assertJsonPath('meta.total', 2);
});

it('answers 404 to an unknown QR tag or asset', function (): void {
    eamAsset($this, 'BD-KNOWN');

    $response = $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_tag_qr' => 'EAM:NOPE', 'failure_description' => 'Ghost machine']);
    eamAssertProblem($response, 404, 'asset_not_found');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.asset_not_found', ['tag' => 'EAM:NOPE']));

    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => (string) Str::uuid(), 'failure_description' => 'Ghost machine'])->assertNotFound();

    expect(EamWorkOrder::query()->withoutGlobalScopes()->count())->toBe(0);
});

it('validates the breakdown report', function (): void {
    $assetId = eamAsset($this, 'BD-VAL');

    $this->postJson(EAM_API.'/work-orders/breakdown', ['failure_description' => 'No asset'])->assertStatus(422)->assertJsonValidationErrors(['asset_id', 'asset_tag_qr']);
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId])->assertStatus(422)->assertJsonValidationErrors(['failure_description']);
    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => 'not-a-uuid', 'failure_description' => 'Bad id'])->assertStatus(422)->assertJsonValidationErrors(['asset_id']);
});

it('refuses an unknown ISO 14224 failure code and leaves the machine running', function (): void {
    $assetId = eamAsset($this, 'BD-CODE');

    $response = $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Weird', 'failure_code_iso14224' => 'FM-XXX']);
    eamAssertProblem($response, 422, 'failure_code_unknown');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.failure_code_unknown', ['code' => 'FM-XXX']));

    $this->getJson(EAM_API."/assets/{$assetId}")->assertOk()->assertJsonPath('data.status', 'operational');
    expect(EamWorkOrder::query()->withoutGlobalScopes()->count())->toBe(0);
});

it('refuses a breakdown on a decommissioned asset', function (): void {
    $assetId = eamAsset($this, 'BD-OLD');
    $this->putJson(EAM_API."/assets/{$assetId}", ['status' => 'decommissioned'])->assertOk();

    eamAssertProblem($this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Dead']), 422, 'asset_decommissioned');
    eamAssertProblem($this->postJson(EAM_API.'/work-orders', ['asset_id' => $assetId, 'maintenance_type' => 'Preventive']), 422, 'asset_decommissioned');

    expect(EamAsset::query()->withoutGlobalScopes()->findOrFail($assetId)->status->value)->toBe('decommissioned');
});

it('raises the same corrective flow from a manually created corrective order', function (): void {
    $assetId = eamAsset($this, 'BD-MANUAL');

    $response = $this->postJson(EAM_API.'/work-orders', ['asset_id' => $assetId, 'maintenance_type' => 'CorrectiveBreakdown', 'failure_description' => 'Reported on paper'])->assertCreated();

    $response->assertJsonPath('data.reported_via', 'manual')->assertJsonPath('data.requires_loto', true)->assertJsonPath('data.asset.status', 'breakdown_stopped');
    expect($response->json('data.machine_stopped_at'))->not->toBeNull();
});

it('does not require the LOTO permit when the company switched it off', function (): void {
    config(['eam.loto_required_for_breakdown' => false]);
    $assetId = eamAsset($this, 'BD-NOLOTO');

    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Stopped'])->assertCreated()
        ->assertJsonPath('data.requires_loto', false)
        ->assertJsonPath('data.loto_steps', []);
});

it('takes the Swiss lockout template for a Swiss asset', function (): void {
    $assetId = eamAsset($this, 'BD-CH', 'machine', null, ['jurisdiction' => 'CH_SUVA']);

    $this->postJson(EAM_API.'/work-orders/breakdown', ['asset_id' => $assetId, 'failure_description' => 'Stopped'])->assertCreated()
        ->assertJsonPath('data.loto_template_code', 'LOTO_CH_SUVA')
        ->assertJsonCount(8, 'data.loto_steps');
});

it('shows the running downtime of a breakdown that is still open', function (): void {
    eamFreeze('2027-05-10 08:00:00');
    $id = eamBreakdown($this, eamAsset($this, 'BD-RUN'));

    eamFreeze('2027-05-10 09:15:00');
    $this->getJson(EAM_API."/work-orders/{$id}")->assertOk()->assertJsonPath('data.running_downtime_minutes', 75)->assertJsonPath('data.actual_downtime_minutes', 0);
    $this->getJson(EAM_API.'/dashboard')->assertOk()->assertJsonPath('data.open_breakdowns', 1)->assertJsonPath('data.recent_breakdowns.0.running_downtime_minutes', 75);
});
