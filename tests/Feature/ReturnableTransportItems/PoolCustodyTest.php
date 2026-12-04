<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    rtiSetUp($this);
    $this->klt = rtiKltType($this);
});

/**
 * Lots of the customer: 100 KLT out on 1 May, 50 on 10 May, 30 on 20 May (10 free days, 0.50 per day).
 */
function rtiThreeLots(object $test): void
{
    rtiDispatch($test, [['container_type_id' => $test->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    rtiDispatch($test, [['container_type_id' => $test->klt['id'], 'quantity' => 50]], [], '2026-05-10')->assertCreated();
    rtiDispatch($test, [['container_type_id' => $test->klt['id'], 'quantity' => 30]], [], '2026-05-20')->assertCreated();
}

test('a pool dispatch opens a custody with the terms of the type frozen on the movement', function (): void {
    $movement = rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated()->json('data.0');

    expect($movement['quantity'])->toEqual(100)
        ->and($movement['remaining_open_quantity'])->toEqual(100)
        ->and($movement['free_days_applied'])->toBe(10)
        ->and($movement['daily_demurrage_rate_applied'])->toBe(0.5)
        ->and($movement['free_until_date'])->toBe('2026-05-11')
        ->and($movement['rti_serialized_unit_id'])->toBeNull();

    $balance = RtiCustodyBalance::query()->where('counterparty_id', $this->customer->id)->firstOrFail();
    expect($balance->quantity_in_custody)->toBe(100.0);
});

test('a pool type is dispatched by quantity, never by serial, and the quantity must be positive', function (): void {
    $ibc = rtiIbcType($this);

    rtiDispatch($this, [['container_type_id' => $ibc['id'], 'quantity' => 2]])->assertStatus(422)->assertJsonPath('code', 'TYPE_IS_SERIALIZED');
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 0]])->assertStatus(422)->assertJsonValidationErrors(['items.0.quantity']);
});

test('a return closes the oldest outbound movements first (FIFO) and stores the slices', function (): void {
    rtiThreeLots($this);

    rtiReturn($this, [['container_type_id' => $this->klt['id'], 'quantity' => 120]], [], '2026-06-05')->assertCreated();

    $lots = RtiCustodyMovement::query()->where('movement_type', 'outbound_to_customer')->orderBy('movement_date')->get();
    expect($lots[0]->remaining_open_quantity)->toBe(0.0)->and($lots[0]->is_fully_closed)->toBeTrue()
        ->and($lots[1]->remaining_open_quantity)->toBe(30.0)->and($lots[1]->is_fully_closed)->toBeFalse()
        ->and($lots[2]->remaining_open_quantity)->toBe(30.0);

    $slices = RtiMovementAllocation::query()->orderBy('outbound_at')->get();
    expect($slices)->toHaveCount(2)
        ->and($slices[0]->quantity)->toBe(100.0)->and($slices[0]->days_held)->toBe(35)
        ->and($slices[1]->quantity)->toBe(20.0)->and($slices[1]->days_held)->toBe(26);

    expect(RtiCustodyBalance::query()->where('counterparty_id', $this->customer->id)->firstOrFail()->quantity_in_custody)->toBe(60.0);
});

test('a return larger than what the customer holds is refused and nothing is closed', function (): void {
    rtiThreeLots($this);

    rtiReturn($this, [['container_type_id' => $this->klt['id'], 'quantity' => 181]])->assertStatus(422)
        ->assertJsonPath('code', 'RETURN_EXCEEDS_CUSTODY')->assertJsonPath('context.in_custody', 180);

    expect(RtiMovementAllocation::query()->count())->toBe(0)->and((float) RtiCustodyMovement::query()->where('movement_type', 'outbound_to_customer')->sum('remaining_open_quantity'))->toBe(180.0);
});

test('the custody of one customer is never matched against the returns of another', function (): void {
    rtiThreeLots($this);

    rtiReturn($this, [['container_type_id' => $this->klt['id'], 'quantity' => 1]], ['counterparty_id' => (string) $this->secondCustomer->id])->assertStatus(422)->assertJsonPath('code', 'RETURN_EXCEEDS_CUSTODY');
});

test('a pool return needs the counterparty', function (): void {
    rtiThreeLots($this);

    $this->postJson(RTI_API.'/movements/return', ['items' => [['container_type_id' => $this->klt['id'], 'quantity' => 1]]])->assertStatus(422)->assertJsonPath('code', 'COUNTERPARTY_REQUIRED');
});

test('a positive adjustment adds custody that ages from its date and a negative one removes the oldest slices', function (): void {
    rtiThreeLots($this);

    $this->postJson(RTI_API.'/movements/adjust', ['counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'container_type_id' => $this->klt['id'], 'delta' => 10, 'movement_date' => '2026-06-01', 'notes' => 'Trovati in magazzino cliente'])
        ->assertCreated()->assertJsonPath('data.0.movement_type', 'pool_adjustment')->assertJsonPath('data.0.remaining_open_quantity', 10);
    expect(RtiCustodyBalance::query()->where('counterparty_id', $this->customer->id)->firstOrFail()->quantity_in_custody)->toBe(190.0);

    $this->postJson(RTI_API.'/movements/adjust', ['counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'container_type_id' => $this->klt['id'], 'delta' => -105, 'movement_date' => '2026-06-05', 'notes' => 'Riconteggio'])
        ->assertCreated()->assertJsonPath('data.0.quantity', -105);

    $lots = RtiCustodyMovement::query()->where('movement_type', 'outbound_to_customer')->orderBy('movement_date')->get();
    expect($lots[0]->remaining_open_quantity)->toBe(0.0)->and($lots[1]->remaining_open_quantity)->toBe(45.0);
    expect(RtiCustodyBalance::query()->where('counterparty_id', $this->customer->id)->firstOrFail()->quantity_in_custody)->toBe(85.0);
});

test('waiving the demurrage of a negative adjustment leaves nothing to bill for the removed slices', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 10]], [], '2026-04-01')->assertCreated();

    $this->postJson(RTI_API.'/movements/adjust', ['counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'container_type_id' => $this->klt['id'], 'delta' => -10, 'waive_demurrage' => true, 'movement_date' => '2026-06-01', 'notes' => 'Reso già avvenuto, errore di registrazione'])->assertCreated();

    $preview = $this->postJson(RTI_API.'/billings/preview', ['period_start' => '2026-06-01', 'period_end' => '2026-06-30'])->assertOk()->json('data');
    expect($preview['groups'])->toBe([]);
});

test('a pool balance can only be adjusted for a pool type and an adjustment needs a reason', function (): void {
    $ibc = rtiIbcType($this);

    $this->postJson(RTI_API.'/movements/adjust', ['counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'container_type_id' => $ibc['id'], 'delta' => 1, 'notes' => 'x'])->assertStatus(422)->assertJsonPath('code', 'TYPE_IS_SERIALIZED');
    $this->postJson(RTI_API.'/movements/adjust', ['counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'container_type_id' => $this->klt['id'], 'delta' => 1])->assertStatus(422)->assertJsonValidationErrors(['notes']);
});

test('the balances list shows the current account per customer and type with overdue quantities', function (): void {
    rtiThreeLots($this);
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 5]], ['counterparty_id' => (string) $this->secondCustomer->id], '2026-06-14')->assertCreated();

    $rows = $this->getJson(RTI_API.'/balances')->assertOk()->json('data');
    $alfa = collect($rows)->firstWhere('counterparty_id', (string) $this->customer->id);
    $beta = collect($rows)->firstWhere('counterparty_id', (string) $this->secondCustomer->id);

    expect($alfa['quantity_in_custody'])->toEqual(180)->and($alfa['overdue_quantity'])->toEqual(180)->and($alfa['counterparty_name'])->toBe('Cliente Alfa')->and($alfa['container_type_code'])->toBe('KLT4328')
        ->and($beta['quantity_in_custody'])->toEqual(5)->and($beta['overdue_quantity'])->toEqual(0);

    $this->getJson(RTI_API.'/balances?overdue_only=1')->assertOk()->assertJsonCount(1, 'data');
});

test('an internal transfer moves a unit between warehouses without touching the custody', function (): void {
    $ibc = rtiIbcType($this);
    $unit = rtiUnit($this, $ibc['id'], 'IBC-000001');
    $second = tfrWarehouse((string) $this->tenant->id, 'SEC');

    $this->postJson(RTI_API.'/movements/transfer', ['warehouse_id' => (string) $second->id, 'items' => [['unit' => 'IBC-000001']]])->assertCreated()->assertJsonPath('data.0.movement_type', 'internal_transfer');

    expect($this->getJson(RTI_API.'/units/'.$unit['id'])->json('data.current_warehouse_id'))->toBe((string) $second->id);
    expect(RtiCustodyBalance::query()->count())->toBe(0);
});

test('the ledger filters by type, counterparty and open custody', function (): void {
    rtiThreeLots($this);
    rtiReturn($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-06-05')->assertCreated();

    $this->getJson(RTI_API.'/movements?movement_type=return_from_customer')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(RTI_API.'/movements?open_only=1&counterparty_id='.$this->customer->id)->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(RTI_API.'/movements?counterparty_id='.$this->secondCustomer->id)->assertOk()->assertJsonCount(0, 'data');
});
