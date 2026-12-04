<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\InventoryCountEntry;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Models\TransferOrder;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Models\WmsScanSyncLog;
use Modules\Wms\Scanning\Models\WmsScanSyncSetting;
use Modules\Wms\Scanning\Services\ScanConflictPolicyService;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    scanningSetUp();
});

/**
 * @param  array<string, mixed>  $payload
 * @return array<string, mixed>
 */
function policyEvent(string $uuid, int $sequence, string $device, string $workflow, array $payload, int $minutesAgo = 10, string $operation = 'commit'): array
{
    return [
        'client_event_uuid' => $uuid,
        'device_uid' => $device,
        'sequence_number' => $sequence,
        'scanned_at' => now()->subMinutes($minutesAgo)->toIso8601String(),
        'workflow' => $workflow,
        'operation' => $operation,
        'payload' => $payload,
    ];
}

/**
 * A pick event of a terminal: the right bin picks the line, the other bin is refused as wrong.
 *
 * @return array<string, mixed>
 */
function policyPick(string $uuid, int $sequence, string $device, string $lineId, string $binBarcode, int $minutesAgo = 10): array
{
    return policyEvent($uuid, $sequence, $device, 'picking', ['scan' => scanningLabel('L1'), 'pick_line_id' => $lineId, 'bin_code' => $binBarcode, 'quantity' => '1'], $minutesAgo);
}

function policySet(ConflictPolicy $policy): void
{
    test()->putJson('/api/v1/wms/sync/settings', ['conflict_policy' => $policy->value])->assertOk();
}

/**
 * A pick line in a bin, with a second bin the terminal can wrongly name.
 *
 * @return array{0: string, 1: WarehouseBin, 2: WarehouseBin}
 */
function policyPickSetUp(): array
{
    $item = scanningItem();
    $bin = logisticsBin(test()->warehouse);
    $other = logisticsBin(test()->warehouse, bin: 'B2');
    $lineId = scanningPickLine($bin, $item, '1', logisticsLot($item, ['lot_number' => 'L1']));

    return [$lineId, $bin, $other];
}

test('the company reads and changes the conflict policy and starts with the supervisor', function (): void {
    $this->getJson('/api/v1/wms/sync/settings')
        ->assertOk()
        ->assertJsonPath('data.conflict_policy', 'manual')
        ->assertJsonPath('data.policies', ConflictPolicy::values());

    $this->putJson('/api/v1/wms/sync/settings', ['conflict_policy' => 'server_wins'])
        ->assertOk()
        ->assertJsonPath('data.conflict_policy', 'server_wins');
    $this->putJson('/api/v1/wms/sync/settings', ['conflict_policy' => 'last_write_wins'])->assertOk();
    $this->putJson('/api/v1/wms/sync/settings', ['conflict_policy' => 'coin_toss'])->assertStatus(422)->assertJsonValidationErrors(['conflict_policy']);
    $this->putJson('/api/v1/wms/sync/settings', [])->assertStatus(422)->assertJsonValidationErrors(['conflict_policy']);

    $this->getJson('/api/v1/wms/sync/settings')->assertOk()->assertJsonPath('data.conflict_policy', 'last_write_wins');
    $this->assertDatabaseCount('wms_scan_sync_settings', 1);
});

test('one company never reads or changes the policy of another', function (): void {
    policySet(ConflictPolicy::ServerWins);
    $first = $this->tenant;

    logisticsUser(logisticsTenant('Other company'));
    $this->getJson('/api/v1/wms/sync/settings')->assertOk()->assertJsonPath('data.conflict_policy', 'manual');
    policySet(ConflictPolicy::MergeQuantities);
    app(TenantContext::class)->setTenant($first);

    expect(WmsScanSyncSetting::withoutGlobalScopes()->where('tenant_id', $first->id)->value('conflict_policy'))->toBe('server_wins')
        ->and(app(ScanConflictPolicyService::class)->forTenant((string) $first->id))->toBe(ConflictPolicy::ServerWins);
});

test('a scanner profile overrides the company policy for its devices only', function (): void {
    policySet(ConflictPolicy::ServerWins);

    $profile = $this->postJson('/api/v1/wms/scanner-profiles', ['code' => 'LWW', 'name' => 'Last write', 'vendor_driver' => 'keyboard_wedge', 'conflict_policy' => 'last_write_wins'])
        ->assertCreated()
        ->assertJsonPath('data.conflict_policy', 'last_write_wins')
        ->json('data');
    $this->postJson('/api/v1/wms/scanner-profiles', ['code' => 'BAD', 'name' => 'Bad', 'vendor_driver' => 'keyboard_wedge', 'conflict_policy' => 'whatever'])
        ->assertStatus(422)
        ->assertJsonValidationErrors(['conflict_policy']);
    $this->postJson('/api/v1/wms/devices/register', ['device_uid' => 'WITH-PROFILE', 'name' => 'With profile', 'vendor_driver' => 'keyboard_wedge', 'profile_id' => $profile['id']])->assertOk();
    $this->postJson('/api/v1/wms/devices/register', ['device_uid' => 'NO-PROFILE', 'name' => 'No profile', 'vendor_driver' => 'keyboard_wedge'])->assertOk();

    $policies = app(ScanConflictPolicyService::class);

    expect($policies->forDevice((string) $this->tenant->id, 'WITH-PROFILE'))->toBe(ConflictPolicy::LastWriteWins)
        ->and($policies->forDevice((string) $this->tenant->id, 'NO-PROFILE'))->toBe(ConflictPolicy::ServerWins)
        ->and($policies->forDevice((string) $this->tenant->id, 'UNKNOWN'))->toBe(ConflictPolicy::ServerWins);

    // A profile saved without a policy follows the company setting again.
    $this->putJson("/api/v1/wms/scanner-profiles/{$profile['id']}", ['conflict_policy' => null])->assertOk()->assertJsonPath('data.conflict_policy', null);
    expect($policies->forDevice((string) $this->tenant->id, 'WITH-PROFILE'))->toBe(ConflictPolicy::ServerWins);
});

test('the configured default applies when nothing is chosen', function (): void {
    config(['wms_scanning.conflict_policy' => 'server_wins']);

    expect(app(ScanConflictPolicyService::class)->forTenant((string) $this->tenant->id))->toBe(ConflictPolicy::ServerWins);

    config(['wms_scanning.conflict_policy' => 'nonsense']);

    expect(app(ScanConflictPolicyService::class)->forTenant((string) $this->tenant->id))->toBe(ConflictPolicy::Manual);
});

test('with the manual policy a refused event stays a conflict for the supervisor', function (): void {
    [$lineId, , $other] = policyPickSetUp();

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-M', 1, 'TERM-A', $lineId, $other->barcode)]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 1)
        ->assertJsonPath('data.auto_resolved', 0)
        ->assertJsonPath('data.results.0.status', 'conflict')
        ->assertJsonPath('data.results.0.auto_resolution', null);
    $this->getJson('/api/v1/wms/sync/conflicts')->assertOk()->assertJsonCount(1, 'data');
});

test('server wins drops the refused event, records the policy and keeps it out of the console', function (): void {
    [$lineId, , $other] = policyPickSetUp();
    policySet(ConflictPolicy::ServerWins);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-S', 1, 'TERM-A', $lineId, $other->barcode)]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 0)
        ->assertJsonPath('data.processed', 0)
        ->assertJsonPath('data.auto_resolved', 1)
        ->assertJsonPath('data.results.0.status', 'discarded')
        ->assertJsonPath('data.results.0.conflict', null)
        ->assertJsonPath('data.results.0.auto_resolution.policy', 'server_wins')
        ->assertJsonPath('data.results.0.auto_resolution.conflict_code', 'wrong_bin');

    $log = WmsScanSyncLog::query()->where('client_event_uuid', 'EV-S')->sole();

    expect($log->status)->toBe('discarded')
        ->and($log->resolution)->toBe('auto')
        ->and($log->auto_resolution_policy)->toBe('server_wins')
        ->and($log->conflict_code)->toBe('wrong_bin')
        ->and($log->resolution_note)->not->toBeEmpty()
        ->and($log->resolved_at)->not->toBeNull()
        ->and($log->resolved_by)->toBeNull()
        ->and($log->subject_key)->toBe("picking|line:{$lineId}")
        ->and(StockPickLine::query()->findOrFail($lineId)->status)->toBe('pending');
    $this->getJson('/api/v1/wms/sync/conflicts')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/wms/sync/logs')->assertOk()->assertJsonPath('data.0.resolution', 'auto')->assertJsonPath('data.0.auto_resolution_policy', 'server_wins');

    // The same event sent again answers with what the policy did and posts nothing.
    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-S', 1, 'TERM-A', $lineId, $other->barcode)]])
        ->assertOk()
        ->assertJsonPath('data.duplicates', 1)
        ->assertJsonPath('data.results.0.status', 'discarded')
        ->assertJsonPath('data.results.0.auto_resolution.policy', 'server_wins');
    $this->assertDatabaseCount('wms_scan_sync_logs', 1);
});

test('an online refusal is never closed by a policy', function (): void {
    [$lineId, , $other] = policyPickSetUp();
    policySet(ConflictPolicy::ServerWins);

    $this->postJson('/api/v1/wms/scanning/workflows/picking/commit', [
        'scan' => scanningLabel('L1'), 'quantity' => '1', 'device_uid' => 'TERM-A', 'client_event_uuid' => 'EV-ON',
        'context' => ['pick_line_id' => $lineId, 'bin_code' => $other->barcode],
    ])->assertStatus(422)->assertJsonPath('data.result.feedback.error_code', 'wrong_bin');
    $this->assertDatabaseCount('wms_scan_sync_logs', 0);
});

test('last write wins drops an event another terminal has overtaken by its scan time', function (): void {
    [$lineId, $bin, $other] = policyPickSetUp();
    policySet(ConflictPolicy::LastWriteWins);

    // TERM-B picked the line five minutes ago; TERM-A scanned the same line ten minutes ago, in the wrong bin.
    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-B', 1, 'TERM-B', $lineId, $bin->barcode, 5)]])
        ->assertOk()
        ->assertJsonPath('data.processed', 1);
    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-A', 1, 'TERM-A', $lineId, $other->barcode, 10)]])
        ->assertOk()
        ->assertJsonPath('data.auto_resolved', 1)
        ->assertJsonPath('data.results.0.status', 'discarded')
        ->assertJsonPath('data.results.0.auto_resolution.policy', 'last_write_wins');

    $log = WmsScanSyncLog::query()->where('client_event_uuid', 'EV-A')->sole();

    expect($log->resolution_note)->toContain('EV-B')
        ->and($log->status)->toBe('discarded');
    $this->getJson('/api/v1/wms/sync/conflicts')->assertOk()->assertJsonCount(0, 'data');
});

test('last write wins applies a refused event again with the overrides when nothing newer exists', function (): void {
    $item = scanningItem('none');
    $sourceBin = logisticsBin($this->warehouse);
    wmsReceive($sourceBin, $item, '6');
    $destination = logisticsWarehouse(['code' => 'LU', 'name' => 'Lugano']);
    $order = $this->postJson('/api/v1/inventory/transfer-orders', [
        'source_warehouse_id' => $this->warehouse->id, 'destination_warehouse_id' => $destination->id,
        'lines' => [['stock_item_id' => $item->id, 'quantity' => 6]],
    ])->assertCreated()->json();
    $this->postJson("/api/v1/inventory/transfer-orders/{$order['id']}/approve")->assertOk();
    policySet(ConflictPolicy::LastWriteWins);

    // Four of six units scanned: the shipment rule refuses it, the newest write is allowed to override.
    $event = policyEvent('EV-LWW', 1, 'TERM-A', 'transfer', ['leg' => 'ship', 'transfer_order_id' => $order['id'], 'lines' => [['stock_item_id' => $item->id, 'quantity' => 4]]]);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [$event]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 0)
        ->assertJsonPath('data.auto_resolved', 1)
        ->assertJsonPath('data.results.0.status', 'resolved')
        ->assertJsonPath('data.results.0.auto_resolution.policy', 'last_write_wins')
        ->assertJsonPath('data.results.0.auto_resolution.conflict_code', 'transfer_incomplete')
        ->assertJsonPath('data.results.0.result.feedback.code', 'transfer_shipped');

    $log = WmsScanSyncLog::query()->where('client_event_uuid', 'EV-LWW')->sole();

    expect(TransferOrder::query()->findOrFail($order['id'])->status)->toBe('in_transit')
        ->and($log->status)->toBe('resolved')
        ->and($log->resolution)->toBe('auto')
        ->and($log->auto_resolution_policy)->toBe('last_write_wins')
        ->and($log->conflict_code)->toBe('transfer_incomplete')
        ->and($log->processed_at)->not->toBeNull()
        ->and($log->result['feedback']['code'])->toBe('transfer_shipped')
        ->and(wmsOnHand($sourceBin, $item))->toBe('0.0000');
});

test('last write wins keeps the conflict for a supervisor when the second attempt is refused too', function (): void {
    [$lineId, , $other] = policyPickSetUp();
    policySet(ConflictPolicy::LastWriteWins);

    // A wrong bin is not something an override can fix.
    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-X', 1, 'TERM-A', $lineId, $other->barcode)]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 1)
        ->assertJsonPath('data.results.0.conflict.code', 'wrong_bin')
        ->assertJsonPath('data.results.0.auto_resolution', null);
    $this->getJson('/api/v1/wms/sync/conflicts')->assertOk()->assertJsonCount(1, 'data');
});

/**
 * A count session with a bin that holds five units of the item (so a count of five is no variance).
 *
 * @return array{0: string, 1: string}
 */
function policyCountSetUp(): array
{
    $item = scanningItem('none');
    $bin = logisticsBin(test()->warehouse);
    logisticsQuant($bin, $item, '5');
    $session = test()->postJson('/api/v1/inventory/counts', [
        'warehouse_id' => test()->warehouse->id, 'count_type' => 'spot_check', 'scheduled_date' => now()->toDateString(), 'is_blind' => true,
    ])->assertSuccessful()->json();

    return [(string) $session['id'], (string) $bin->barcode];
}

function policyCountEvent(string $uuid, string $device, string $sessionId, string $binBarcode, int $quantity, int $minutesAgo, int $sequence = 1): array
{
    return policyEvent($uuid, $sequence, $device, 'inventory_count', [
        'session_id' => $sessionId, 'bin_code' => $binBarcode, 'mode' => 'set', 'scans' => [['scan' => SCAN_GTIN13, 'quantity' => $quantity]],
    ], $minutesAgo, 'burst');
}

/**
 * The quantities recorded for the count of the session, in the order they were recorded (a line sent back for a recount keeps
 * every count it received).
 *
 * @return list<float>
 */
function policyCounted(string $sessionId): array
{
    return InventoryCountEntry::query()
        ->where('inventory_count_session_id', $sessionId)
        ->orderBy('counted_at')
        ->orderBy('id')
        ->pluck('counted_quantity')
        ->map(static fn (mixed $quantity): float => (float) $quantity)
        ->all();
}

test('with the manual policy an older count still replaces a newer one, as before', function (): void {
    [$session, $bin] = policyCountSetUp();

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CB', 'TERM-B', $session, $bin, 5, 5)]])->assertOk()->assertJsonPath('data.processed', 1);
    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CA', 'TERM-A', $session, $bin, 3, 10)]])->assertOk()->assertJsonPath('data.processed', 1);

    expect(policyCounted($session))->toBe([5.0, 3.0]);
});

test('merge quantities adds an out of date count to the newer one instead of replacing it', function (): void {
    [$session, $bin] = policyCountSetUp();
    policySet(ConflictPolicy::MergeQuantities);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CB', 'TERM-B', $session, $bin, 5, 5)]])->assertOk()->assertJsonPath('data.processed', 1);
    expect(policyCounted($session))->toBe([5.0]);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CA', 'TERM-A', $session, $bin, 3, 10)]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 0)
        ->assertJsonPath('data.auto_resolved', 1)
        ->assertJsonPath('data.results.0.status', 'resolved')
        ->assertJsonPath('data.results.0.auto_resolution.policy', 'merge_quantities')
        ->assertJsonPath('data.results.0.auto_resolution.conflict_code', 'stale_count');

    $log = WmsScanSyncLog::query()->where('client_event_uuid', 'EV-CA')->sole();

    expect(policyCounted($session))->toBe([5.0, 8.0])
        ->and($log->resolution)->toBe('auto')
        ->and($log->auto_resolution_policy)->toBe('merge_quantities')
        ->and($log->conflict_code)->toBe('stale_count');
});

test('a count that is the newest write is applied normally under any policy', function (): void {
    [$session, $bin] = policyCountSetUp();
    policySet(ConflictPolicy::MergeQuantities);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CA', 'TERM-A', $session, $bin, 3, 10)]])->assertOk()->assertJsonPath('data.processed', 1);
    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CB', 'TERM-B', $session, $bin, 5, 5, 2)]])->assertOk()->assertJsonPath('data.processed', 1);

    expect(policyCounted($session))->toBe([3.0, 5.0]);
});

test('last write wins and server wins drop an out of date count and keep the newer one', function (ConflictPolicy $policy): void {
    [$session, $bin] = policyCountSetUp();
    policySet($policy);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CB', 'TERM-B', $session, $bin, 5, 5)]])->assertOk();
    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyCountEvent('EV-CA', 'TERM-A', $session, $bin, 3, 10)]])
        ->assertOk()
        ->assertJsonPath('data.results.0.status', 'discarded')
        ->assertJsonPath('data.results.0.auto_resolution.policy', $policy->value)
        ->assertJsonPath('data.results.0.auto_resolution.conflict_code', 'stale_count');

    expect(policyCounted($session))->toBe([5.0]);
})->with([ConflictPolicy::LastWriteWins, ConflictPolicy::ServerWins]);

test('merge quantities leaves the conflicts of the other flows to the supervisor', function (): void {
    [$lineId, , $other] = policyPickSetUp();
    policySet(ConflictPolicy::MergeQuantities);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-MQ', 1, 'TERM-A', $lineId, $other->barcode)]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 1)
        ->assertJsonPath('data.results.0.auto_resolution', null);
});

test('a policy of another company never closes an event of this one', function (): void {
    [$lineId, , $other] = policyPickSetUp();
    $mine = $this->tenant;

    // The other company chose "server wins"; this company keeps the supervisor.
    logisticsUser(logisticsTenant('Other company'));
    policySet(ConflictPolicy::ServerWins);
    logisticsUser($mine);
    app(TenantContext::class)->setTenant($mine);

    $this->postJson('/api/v1/wms/sync/push', ['events' => [policyPick('EV-ISO', 1, 'TERM-A', $lineId, $other->barcode)]])
        ->assertOk()
        ->assertJsonPath('data.conflicts', 1)
        ->assertJsonPath('data.results.0.status', 'conflict');
});
