<?php

declare(strict_types=1);

use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Enums\ScanWorkflow;
use Modules\Wms\Scanning\Enums\SyncStatus;
use Modules\Wms\Scanning\Support\AutoResolution;
use Modules\Wms\Scanning\Support\ScanFeedback;
use Modules\Wms\Scanning\Support\ScanOutcome;
use Modules\Wms\Scanning\Support\ScanSubjectKey;

test('the policies are the four the console offers, manual first', function (): void {
    expect(ConflictPolicy::values())->toBe(['manual', 'server_wins', 'last_write_wins', 'merge_quantities']);
});

test('a stored policy is read back and anything unknown is the supervisor', function (): void {
    expect(ConflictPolicy::fromStored('merge_quantities'))->toBe(ConflictPolicy::MergeQuantities)
        ->and(ConflictPolicy::fromStored('server_wins'))->toBe(ConflictPolicy::ServerWins)
        ->and(ConflictPolicy::fromStored(null))->toBe(ConflictPolicy::Manual)
        ->and(ConflictPolicy::fromStored(''))->toBe(ConflictPolicy::Manual)
        ->and(ConflictPolicy::fromStored('coin_toss'))->toBe(ConflictPolicy::Manual);
});

test('an event is named by what it writes to', function (): void {
    expect(ScanSubjectKey::for(ScanWorkflow::Picking, ['pick_line_id' => 'L-1', 'bin_code' => 'B1']))->toBe('picking|line:L-1')
        ->and(ScanSubjectKey::for(ScanWorkflow::Transfer, ['transfer_order_id' => 'T-1']))->toBe('transfer|transfer:T-1')
        ->and(ScanSubjectKey::for(ScanWorkflow::Receiving, ['purchase_order_id' => 'PO-1']))->toBe('receiving|order:PO-1')
        ->and(ScanSubjectKey::for(ScanWorkflow::Putaway, ['load_unit_id' => 'U-1']))->toBe('putaway|unit:U-1')
        ->and(ScanSubjectKey::for(ScanWorkflow::InventoryCount, ['session_id' => 'S-1', 'bin_code' => 'B1']))->toBe('inventory_count|session:S-1@B1')
        ->and(ScanSubjectKey::for(ScanWorkflow::InventoryCount, ['session_id' => 'S-1']))->toBe('inventory_count|session:S-1')
        ->and(ScanSubjectKey::for(ScanWorkflow::Putaway, ['stock_item_id' => 'I-1', 'source_bin_code' => 'B2']))->toBe('putaway|item:I-1@B2')
        ->and(ScanSubjectKey::for(ScanWorkflow::Packing, ['scan' => 'x']))->toBeNull();
});

test('two events of the same bin share a subject and a different bin does not', function (): void {
    $first = ScanSubjectKey::for(ScanWorkflow::InventoryCount, ['session_id' => 'S-1', 'bin_code' => 'B1']);

    expect(ScanSubjectKey::for(ScanWorkflow::InventoryCount, ['session_id' => 'S-1', 'bin_code' => 'B1']))->toBe($first)
        ->and(ScanSubjectKey::for(ScanWorkflow::InventoryCount, ['session_id' => 'S-1', 'bin_code' => 'B2']))->not->toBe($first);
});

test('a very long subject is shortened to a hash that still fits the column', function (): void {
    $key = ScanSubjectKey::for(ScanWorkflow::InventoryCount, ['session_id' => 'S-1', 'bin_code' => str_repeat('B', 120)]);

    expect(strlen((string) $key))->toBeLessThanOrEqual(160)
        ->and($key)->toStartWith('inventory_count|h:');
});

test('an automatic resolution knows whether the event was applied again', function (): void {
    $dropped = new AutoResolution(ConflictPolicy::ServerWins, SyncStatus::Discarded, 'dropped');
    $applied = new AutoResolution(ConflictPolicy::LastWriteWins, SyncStatus::Resolved, 'applied', new ScanOutcome(ScanFeedback::success('processed')));

    expect($dropped->applied())->toBeFalse()
        ->and($applied->applied())->toBeTrue()
        ->and($applied->status)->toBe(SyncStatus::Resolved);
});
