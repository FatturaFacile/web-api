<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Models\TransferOrder;
use Modules\MultiEchelonInventory\Models\InterBranchTransferSuggestion;
use Modules\MultiEchelonInventory\Models\SafetyStockCalculation;

require_once __DIR__.'/MultiEchelonSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    meioSetUp($this);
    meioRecalculate($this);
});

it('suggests covering the branch from the excess stock of the hub instead of buying', function (): void {
    $pending = meioTransfers($this);

    // FAST: needed = max(EOQ 245, ROP 154.05 + SS 108.02 - 5) = 257.06 -> 258 units, the hub has 600 above its (zero) demand.
    // SLOW: needed = max(EOQ 29, ...) = 29, the hub only has 20.
    expect($pending)->toHaveCount(2)
        ->and($pending['FAST-1']['status'])->toBe('PENDING')
        ->and($pending['FAST-1']['source_warehouse_id'])->toBe($this->hub->id)
        ->and($pending['FAST-1']['destination_warehouse_id'])->toBe($this->branch->id)
        ->and($pending['FAST-1']['source_warehouse_name'])->toBe('Warehouse HUB')
        ->and($pending['FAST-1']['suggested_qty'])->toEqual(258)
        ->and($pending['FAST-1']['source_available_qty'])->toEqual(600)
        ->and($pending['FAST-1']['source_excess_qty'])->toEqual(600)
        ->and($pending['FAST-1']['destination_current_qty'])->toEqual(5)
        ->and($pending['FAST-1']['destination_rop'])->toEqualWithDelta(154.05, 0.01)
        ->and($pending['FAST-1']['estimated_transfer_cost'])->toEqual(38.3)
        ->and($pending['FAST-1']['estimated_po_savings'])->toBeGreaterThan($pending['FAST-1']['estimated_transfer_cost'])
        ->and($pending['FAST-1']['generated_transfer_order_id'])->toBeNull()
        ->and($pending['SLOW-1']['suggested_qty'])->toEqual(20)
        ->and($pending['SLOW-1']['source_excess_qty'])->toEqual(20);

    // What the transfer does not cover stays on the purchase order suggestion.
    $slow = meioParameter($this, 'SLOW-1', $this->branch->id);
    expect($slow['needed_qty'])->toEqual(29)
        ->and($slow['suggested_po_qty'])->toEqual(9)
        ->and($slow['suggested_action'])->toBe('INTERNAL_TRANSFER');

    $fast = meioParameter($this, 'FAST-1', $this->branch->id);
    expect($fast['suggested_po_qty'])->toEqual(0);
});

it('filters the suggestions by status, warehouse and item', function (): void {
    $count = fn (string $query): int => (int) $this->getJson(MEIO_API.'/transfers?'.$query)->assertOk()->json('meta.total');

    expect($count(''))->toBe(2)
        ->and($count('status=PENDING'))->toBe(2)
        ->and($count('status=APPROVED'))->toBe(0)
        ->and($count('warehouse_id='.$this->hub->id))->toBe(2)
        ->and($count('warehouse_id='.$this->branch->id))->toBe(2)
        ->and($count('search=slow'))->toBe(1);

    $this->getJson(MEIO_API.'/transfers?status=DONE')->assertUnprocessable()->assertJsonValidationErrors('status');
});

it('approves a suggestion by creating and approving a real transfer order', function (): void {
    $id = meioTransfers($this)['FAST-1']['id'];

    $approved = $this->postJson(MEIO_API.'/transfers/'.$id.'/approve')->assertOk()
        ->assertJsonPath('data.status', 'APPROVED')
        ->json('data');

    $order = meioIn($this, fn () => TransferOrder::query()->with('lines')->findOrFail($approved['generated_transfer_order_id']));

    expect($approved['generated_transfer_number'])->toBe($order->transfer_number)
        ->and($approved['approved_at'])->not->toBeNull()
        ->and($order->status)->toBe('approved')
        ->and($order->source_warehouse_id)->toBe($this->hub->id)
        ->and($order->destination_warehouse_id)->toBe($this->branch->id)
        ->and($order->lines)->toHaveCount(1)
        ->and($order->lines->first()->stock_item_id)->toBe($this->fast->id)
        ->and((float) $order->lines->first()->quantity)->toBe(258.0)
        ->and(meioIn($this, fn () => InterBranchTransferSuggestion::query()->findOrFail($id)->approved_by))->toBe($this->admin->id);
});

it('does not decide a suggestion twice', function (): void {
    $id = meioTransfers($this)['FAST-1']['id'];

    $this->postJson(MEIO_API.'/transfers/'.$id.'/approve')->assertOk();

    $this->postJson(MEIO_API.'/transfers/'.$id.'/approve')->assertStatus(409)->assertJsonPath('code', 'transfer_not_pending');
    $this->postJson(MEIO_API.'/transfers/'.$id.'/reject')->assertStatus(409)->assertJsonPath('code', 'transfer_not_pending');
    expect(meioIn($this, fn () => TransferOrder::query()->count()))->toBe(1);
});

it('rejects a suggestion and hands its quantity back to the purchase order suggestion', function (): void {
    $id = meioTransfers($this)['SLOW-1']['id'];

    $this->postJson(MEIO_API.'/transfers/'.$id.'/reject', ['reason' => 'The hub keeps this for a customer project'])->assertOk()
        ->assertJsonPath('data.status', 'REJECTED')
        ->assertJsonPath('data.rejection_reason', 'The hub keeps this for a customer project');

    $slow = meioParameter($this, 'SLOW-1', $this->branch->id);

    expect($slow['suggested_action'])->toBe('EXTERNAL_PO')
        ->and($slow['suggested_po_qty'])->toEqual(29)
        ->and(meioIn($this, fn () => TransferOrder::query()->count()))->toBe(0)
        ->and(meioTransfers($this, 'REJECTED'))->toHaveCount(1)
        ->and(meioTransfers($this))->toHaveCount(1);

    $this->postJson(MEIO_API.'/transfers/'.meioTransfers($this)['FAST-1']['id'].'/reject', ['reason' => str_repeat('x', 501)])->assertUnprocessable()->assertJsonValidationErrors('reason');
});

it('approves several suggestions at once with one transfer order per pair of warehouses', function (): void {
    $pending = meioTransfers($this);

    $result = $this->postJson(MEIO_API.'/transfers/bulk-approve', ['ids' => [$pending['FAST-1']['id'], $pending['SLOW-1']['id']]])->assertOk()
        ->assertJsonPath('data.approved', 2)
        ->assertJsonPath('data.failed', [])
        ->json('data');

    $orders = meioIn($this, fn () => TransferOrder::query()->with('lines')->get());

    expect($result['approved'])->toBe(2)
        ->and($orders)->toHaveCount(1)
        ->and($orders->first()->lines)->toHaveCount(2)
        ->and(meioTransfers($this, 'APPROVED'))->toHaveCount(2)
        ->and(meioTransfers($this, 'APPROVED')['FAST-1']['generated_transfer_order_id'])->toBe(meioTransfers($this, 'APPROVED')['SLOW-1']['generated_transfer_order_id']);
});

it('reports the suggestions a bulk approval could not take', function (): void {
    $pending = meioTransfers($this);
    $this->postJson(MEIO_API.'/transfers/'.$pending['SLOW-1']['id'].'/reject')->assertOk();
    $unknown = (string) Str::uuid();

    $result = $this->postJson(MEIO_API.'/transfers/bulk-approve', ['ids' => [$pending['FAST-1']['id'], $pending['SLOW-1']['id'], $unknown]])->assertOk()->json('data');

    expect($result['approved'])->toBe(1)
        ->and(collect($result['failed'])->pluck('reason', 'id')->all())->toBe([$pending['SLOW-1']['id'] => 'transfer_not_pending', $unknown => 'transfer_suggestion_unknown']);

    $this->postJson(MEIO_API.'/transfers/bulk-approve', ['ids' => []])->assertUnprocessable()->assertJsonValidationErrors('ids');
    $this->postJson(MEIO_API.'/transfers/bulk-approve', ['ids' => ['not-a-uuid']])->assertUnprocessable()->assertJsonValidationErrors('ids.0');
});

it('refuses an approval when the source warehouse no longer has the stock', function (): void {
    $id = meioTransfers($this)['FAST-1']['id'];
    DB::table('stock_quants')->where('stock_item_id', $this->fast->id)->where('warehouse_bin_id', $this->hubBin->id)->update(['quantity_on_hand' => 100]);

    $this->postJson(MEIO_API.'/transfers/'.$id.'/approve')->assertStatus(409)->assertJsonPath('code', 'source_stock_insufficient');

    expect(meioIn($this, fn () => InterBranchTransferSuggestion::query()->findOrFail($id)->status))->toBe('PENDING')
        ->and(meioIn($this, fn () => TransferOrder::query()->count()))->toBe(0);
});

it('does not count the stock reserved at the source as available for a transfer', function (): void {
    $id = meioTransfers($this)['FAST-1']['id'];
    DB::table('stock_quants')->where('stock_item_id', $this->fast->id)->where('warehouse_bin_id', $this->hubBin->id)->update(['quantity_on_hand' => 600, 'quantity_reserved' => 500]);

    $this->postJson(MEIO_API.'/transfers/'.$id.'/approve')->assertStatus(409)->assertJsonPath('code', 'source_stock_insufficient');
});

it('marks an approved suggestion as executed once its transfer order is received', function (): void {
    $id = meioTransfers($this)['FAST-1']['id'];
    $orderId = $this->postJson(MEIO_API.'/transfers/'.$id.'/approve')->assertOk()->json('data.generated_transfer_order_id');

    expect(meioTransfers($this, 'EXECUTED'))->toBe([]);

    meioIn($this, fn () => TransferOrder::query()->whereKey($orderId)->update(['status' => 'received']));

    expect(meioTransfers($this, 'EXECUTED'))->toHaveCount(1)
        ->and(meioTransfers($this, 'APPROVED'))->toBe([]);
});

it('supersedes the suggestions nobody decided on and counts the approved ones as stock in transit', function (): void {
    $pending = meioTransfers($this);
    $this->postJson(MEIO_API.'/transfers/'.$pending['FAST-1']['id'].'/approve')->assertOk();

    $this->travelTo('2026-06-16 07:00:00');
    meioRecalculate($this);

    // FAST: the 258 units on the way lift the branch over its reorder point (5 + 258 > 154): no new need. SLOW is suggested again, once.
    expect(meioTransfers($this)['SLOW-1']['id'])->not->toBe($pending['SLOW-1']['id'])
        ->and(meioTransfers($this))->toHaveCount(1)
        ->and(meioTransfers($this, 'APPROVED'))->toHaveCount(1)
        ->and(meioIn($this, fn () => InterBranchTransferSuggestion::query()->count()))->toBe(2)
        ->and(meioIn($this, fn () => InterBranchTransferSuggestion::query()->withTrashed()->count()))->toBe(3);

    $fast = meioParameter($this, 'FAST-1', $this->branch->id);
    expect($fast['below_rop'])->toBeFalse()
        ->and($fast['suggested_action'])->toBe('OK');
});

it('lets only an inventory manager decide', function (): void {
    $id = meioTransfers($this)['FAST-1']['id'];
    billingActAs($this, $this->accountant);

    $this->getJson(MEIO_API.'/transfers')->assertOk();
    $this->postJson(MEIO_API.'/transfers/'.$id.'/approve')->assertForbidden();
    $this->postJson(MEIO_API.'/transfers/'.$id.'/reject')->assertForbidden();
    $this->postJson(MEIO_API.'/transfers/bulk-approve', ['ids' => [$id]])->assertForbidden();

    expect(meioIn($this, fn () => InterBranchTransferSuggestion::query()->findOrFail($id)->status))->toBe('PENDING')
        ->and(meioIn($this, fn () => SafetyStockCalculation::query()->count()))->toBe(4);
});

it('returns 404 for a suggestion that does not exist', function (): void {
    $this->postJson(MEIO_API.'/transfers/'.Str::uuid().'/approve')->assertNotFound();
    $this->postJson(MEIO_API.'/transfers/'.Str::uuid().'/reject')->assertNotFound();
});
