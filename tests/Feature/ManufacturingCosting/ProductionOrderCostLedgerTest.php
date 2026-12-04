<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Manufacturing\Models\MfgProductionOrder;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Models\ProductionCostLedgerEntry;
use Modules\ManufacturingCosting\Models\ProductionOrderCostLedger;

require_once __DIR__.'/ManufacturingCostingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mfgSetUp($this);
    $this->product = mfgProductSetUp($this);
});

test('a material issue is posted into the WIP ledger of the order in real time', function (): void {
    $order = mfcReleasedOrder($this);
    $id = $order['id'];

    $this->postJson("/api/v1/manufacturing/production-orders/{$id}/issues", ['lines' => [['line_id' => $order['steel_line'], 'quantity' => '20']]])->assertCreated();

    $entries = $this->getJson(MFC_API."/orders/{$id}/entries")->assertOk()->assertJsonCount(1, 'data');
    expect($entries->json('data.0.entry_type'))->toBe('material_issue')
        ->and($entries->json('data.0.actual_amount'))->toBe(200.0)
        ->and($entries->json('data.0.quantity'))->toBe(20.0)
        ->and($entries->json('data.0.wip_delta'))->toBe(200.0)
        ->and($entries->json('data.0.wip_balance_after'))->toBe(200.0)
        ->and($entries->json('data.0.journal_entry_id'))->toBeNull();

    $this->getJson(MFC_API."/orders/{$id}")->assertOk()
        ->assertJsonPath('data.ledger.status', 'wip_active')
        ->assertJsonPath('data.wip_balance', 200.0)
        ->assertJsonPath('data.buckets.0.key', 'material')
        ->assertJsonPath('data.buckets.0.planned', 220.0)
        ->assertJsonPath('data.buckets.0.actual', 200.0)
        ->assertJsonPath('data.buckets.0.variance', -20.0);
});

test('an operation confirmation posts labor, overhead and the backflushed material and moves the WIP balance', function (): void {
    $order = mfcReleasedOrder($this);
    $id = $order['id'];

    // 96 labor minutes at 60 / h = 96, 96 minutes of machine time at 30 / h overhead = 48, seal backflushed for 10 units = 20.
    $this->postJson("/api/v1/manufacturing/production-orders/{$id}/operations/{$order['op10']}/confirmations", ['setup_minutes' => '30', 'run_minutes' => '66', 'good_quantity' => '10', 'is_final' => true])->assertCreated();

    $types = collect($this->getJson(MFC_API."/orders/{$id}/entries")->assertOk()->json('data'))->groupBy('entry_type');

    expect($types->keys()->sort()->values()->all())->toBe(['labor_time', 'material_issue', 'overhead_absorption'])
        ->and($types['labor_time'][0]['actual_amount'])->toBe(96.0)
        ->and($types['labor_time'][0]['quantity'])->toBe(96.0)
        ->and($types['labor_time'][0]['standard_rate'])->toBe(60.0)
        ->and($types['labor_time'][0]['actual_rate'])->toBe(60.0)
        ->and($types['overhead_absorption'][0]['actual_amount'])->toBe(48.0)
        ->and($types['material_issue'][0]['actual_amount'])->toBe(20.0)
        ->and($types['labor_time'][0]['journal_entry_id'])->not->toBeNull();

    $this->getJson(MFC_API."/orders/{$id}")->assertOk()->assertJsonPath('data.wip_balance', 164.0);
});

test('machine setup and run time are posted at the machine hour rates and absorbed into the overhead of the order', function (): void {
    mfcMachineRates($this->product['wc'], '120', '60');
    $order = mfcReleasedOrder($this);
    $id = $order['id'];

    $this->postJson("/api/v1/manufacturing/production-orders/{$id}/operations/{$order['op10']}/confirmations", ['setup_minutes' => '30', 'run_minutes' => '66', 'good_quantity' => '10', 'is_final' => true])->assertCreated();

    // 30 min setup at 120 / h = 60 plus 66 min run at 60 / h = 66.
    $machine = collect($this->getJson(MFC_API."/orders/{$id}/entries?entry_type=machine_time")->assertOk()->json('data'))->first();
    expect($machine['actual_amount'])->toBe(126.0)->and($machine['quantity'])->toBe(96.0)->and($machine['journal_entry_id'])->not->toBeNull();

    $ledger = ProductionOrderCostLedger::query()->where('production_order_id', $id)->firstOrFail();
    $order = MfgProductionOrder::query()->findOrFail($id);
    expect($ledger->actual_machine_cost)->toBe('126.0000')
        ->and($ledger->applied_overhead_cost)->toBe('48.0000')
        ->and($order->actual_overhead_cost)->toBe('174.0000')
        ->and(mfgLedgerBalance((string) $this->tenant->id, '5820'))->toBe('-174.00');

    $this->getJson(MFC_API."/orders/{$id}")->assertOk()->assertJsonPath('data.buckets.2.key', 'machine')->assertJsonPath('data.buckets.2.actual', 126.0);
});

test('a manual labor posting adds to the actual cost of the order and to the General Ledger', function (): void {
    $order = mfcReleasedOrder($this);
    $id = $order['id'];

    $this->postJson(MFC_API."/orders/{$id}/entries", ['entry_type' => 'labor_time', 'amount' => 25, 'minutes' => 30, 'quantity' => 30, 'description' => 'Rework'])
        ->assertCreated()
        ->assertJsonPath('data.entry_type', 'labor_time')
        ->assertJsonPath('data.actual_amount', 25.0);

    expect(MfgProductionOrder::query()->findOrFail($id)->actual_labor_cost)->toBe('25.0000');
    $this->getJson(MFC_API."/orders/{$id}")->assertOk()->assertJsonPath('data.wip_balance', 25.0)->assertJsonPath('data.buckets.1.actual', 25.0);
});

test('material and subcontracting cannot be posted by hand and the amount must be positive', function (): void {
    $order = mfcReleasedOrder($this);

    $this->postJson(MFC_API."/orders/{$order['id']}/entries", ['entry_type' => 'material_issue', 'amount' => 10])->assertUnprocessable()->assertJsonValidationErrors(['entry_type']);
    $this->postJson(MFC_API."/orders/{$order['id']}/entries", ['entry_type' => 'labor_time', 'amount' => 0])->assertUnprocessable()->assertJsonValidationErrors(['amount']);
    $this->postJson(MFC_API."/orders/{$order['id']}/entries", ['entry_type' => 'by_product_recovery', 'amount' => 5])->assertUnprocessable()->assertJsonValidationErrors(['quantity', 'mfg_item_id']);
});

test('a by-product recovered from the WIP is received into stock and credited to the order', function (): void {
    $scrap = mfgItem($this, 'BY-SWARF', 'raw_material');
    $order = mfcReleasedOrder($this);
    $id = $order['id'];
    $this->postJson("/api/v1/manufacturing/production-orders/{$id}/issues", ['lines' => [['line_id' => $order['steel_line'], 'quantity' => '20']]])->assertCreated();

    $this->postJson(MFC_API."/orders/{$id}/entries", ['entry_type' => 'by_product_recovery', 'amount' => 30, 'quantity' => 10, 'mfg_item_id' => $scrap->id])->assertCreated();

    expect(mfgQuantities($scrap, $this->warehouse)['on_hand'])->toBe('10.0000')
        ->and(MfgProductionOrder::query()->findOrFail($id)->received_value)->toBe('30.0000');
    $this->getJson(MFC_API."/orders/{$id}")->assertOk()->assertJsonPath('data.wip_balance', 170.0)->assertJsonPath('data.ledger.by_product_scrap_credit', 30.0);
});

test('the ledger entries are immutable: they are never updated nor deleted', function (): void {
    $order = mfcReleasedOrder($this);
    $this->postJson(MFC_API."/orders/{$order['id']}/entries", ['entry_type' => 'labor_time', 'amount' => 10, 'minutes' => 10, 'quantity' => 10])->assertCreated();

    $entry = ProductionCostLedgerEntry::query()->firstOrFail();

    expect(fn () => $entry->update(['actual_amount' => '1.0000']))->toThrow(ManufacturingCostingException::class)
        ->and(fn () => $entry->delete())->toThrow(ManufacturingCostingException::class);
});

test('the valuation method of an order ledger can be chosen until the order is settled', function (): void {
    $order = mfcReleasedOrder($this);

    $this->patchJson(MFC_API."/orders/{$order['id']}/ledger", ['valuation_method' => 'actual_cost', 'post_to_gl' => true])
        ->assertOk()->assertJsonPath('data.valuation_method', 'actual_cost')->assertJsonPath('data.status', 'open');

    $this->patchJson(MFC_API."/orders/{$order['id']}/ledger", ['valuation_method' => 'unknown'])->assertUnprocessable()->assertJsonValidationErrors(['valuation_method']);
});

test('a ledger posts nothing to the General Ledger when it is switched to ledger-only', function (): void {
    $order = mfcReleasedOrder($this);
    $this->patchJson(MFC_API."/orders/{$order['id']}/ledger", ['valuation_method' => 'standard_cost', 'post_to_gl' => false])->assertOk();

    $this->postJson(MFC_API."/orders/{$order['id']}/entries", ['entry_type' => 'labor_time', 'amount' => 10, 'minutes' => 10, 'quantity' => 10])->assertCreated()->assertJsonPath('data.journal_entry_id', null);

    expect(MfgProductionOrder::query()->findOrFail($order['id'])->actual_labor_cost)->toBe('0.0000');
});

test('the cost ledgers of a company are invisible to another company', function (): void {
    $order = mfcReleasedOrder($this);
    $this->postJson(MFC_API."/orders/{$order['id']}/entries", ['entry_type' => 'labor_time', 'amount' => 10, 'minutes' => 10, 'quantity' => 10])->assertCreated();

    mfgActAs($this, mfgUser($this, 'owner', $this->otherTenant), $this->otherTenant);

    $this->getJson(MFC_API.'/orders')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(MFC_API."/orders/{$order['id']}")->assertNotFound();
    $this->postJson(MFC_API."/orders/{$order['id']}/entries", ['entry_type' => 'labor_time', 'amount' => 10])->assertNotFound();
});
