<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    rtiSetUp($this);
    $this->ibc = rtiIbcType($this);
    $this->unit = rtiUnit($this, $this->ibc['id'], 'IBC-000001');
});

test('dispatching a unit sends it to the customer and freezes the terms of the custody', function (): void {
    $response = rtiDispatch($this, [['unit' => 'IBC-000001']], ['hazard_class' => 'adr_3', 'notes' => 'Lotto 42'])->assertCreated();
    $movement = $response->json('data.0');

    expect($movement['movement_type'])->toBe('outbound_to_customer')
        ->and($movement['movement_number'])->toStartWith('RTI-MOV-2026-')
        ->and($movement['quantity'])->toEqual(1)
        ->and($movement['free_days_applied'])->toBe(30)
        ->and($movement['daily_demurrage_rate_applied'])->toEqual(2)
        ->and($movement['free_until_date'])->toBe('2026-07-15')
        ->and($movement['replacement_unit_price_applied'])->toEqual(900)
        ->and($movement['remaining_open_quantity'])->toEqual(1)
        ->and($movement['hazard_class'])->toBe('ADR_3')
        ->and($movement['serial_number'])->toBe('IBC-000001');

    $unit = $this->getJson(RTI_API.'/units/'.$this->unit['id'])->assertOk()->json('data');
    expect($unit['status'])->toBe('at_customer')->and($unit['current_holder_type'])->toBe('customer')->and($unit['current_holder_id'])->toBe((string) $this->customer->id)->and($unit['last_contained_hazard_class'])->toBe('ADR_3');
});

test('the terms of a later rule do not change a custody that is already open', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertCreated();
    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $this->ibc['id'], 'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'free_days' => 5, 'daily_demurrage_rate' => 9])->assertCreated();

    $movement = RtiCustodyMovement::query()->firstOrFail();
    expect($movement->free_days_applied)->toBe(30)->and($movement->daily_demurrage_rate_applied)->toBe(2.0);
});

test('a unit that is already at a customer cannot be dispatched again', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertCreated();

    rtiDispatch($this, [['unit' => 'IBC-000001']], ['counterparty_id' => (string) $this->secondCustomer->id])
        ->assertStatus(422)->assertJsonPath('code', 'UNIT_ALREADY_OUT')->assertJsonPath('context.serial_number', 'IBC-000001');

    expect(RtiCustodyMovement::query()->count())->toBe(1);
});

test('a dispatch with several lines is all or nothing', function (): void {
    rtiUnit($this, $this->ibc['id'], 'IBC-000002', ['next_inspection_due_at' => '2026-05-01']);

    rtiDispatch($this, [['unit' => 'IBC-000001'], ['unit' => 'IBC-000002']])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_INSPECTION_EXPIRED');

    expect(RtiCustodyMovement::query()->count())->toBe(0)->and(rtiUnitStatus($this, $this->unit['id']))->toBe('available_clean');
});

test('an unknown code is refused with the code that was scanned', function (): void {
    rtiDispatch($this, [['unit' => 'NOPE']])->assertNotFound()->assertJsonPath('code', 'UNIT_NOT_FOUND')->assertJsonPath('context.code', 'NOPE');
});

test('returning a unit closes the custody, stores the days held and sends a unit that must be cleaned to the sanitation queue', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']], [], '2026-05-01')->assertCreated();

    $returned = rtiReturn($this, [['unit' => 'IBC-000001']], [], '2026-06-10')->assertCreated()->json('data.0');

    expect($returned['movement_type'])->toBe('return_from_customer');

    $unit = $this->getJson(RTI_API.'/units/'.$this->unit['id'])->json('data');
    expect($unit['status'])->toBe('returned_pending_sanitation')
        ->and($unit['current_holder_type'])->toBe('warehouse')
        ->and($unit['current_holder_id'])->toBeNull()
        ->and($unit['current_warehouse_id'])->toBe((string) $this->warehouse->id)
        ->and($unit['total_cycles_count'])->toBe(1)
        ->and($unit['cycles_since_last_sanitation'])->toBe(1);

    $allocation = RtiMovementAllocation::query()->firstOrFail();
    expect($allocation->days_held)->toBe(40)->and($allocation->quantity)->toBe(1.0);
    expect(RtiCustodyMovement::query()->where('movement_type', 'outbound_to_customer')->firstOrFail()->is_fully_closed)->toBeTrue();
});

test('a unit that does not need cleaning goes back to available after the return', function (): void {
    $type = rtiType($this, ['code' => 'REEL', 'category' => 'cable_reel', 'tracking_mode' => 'serialized', 'requires_sanitation_on_return' => false, 'max_uses_before_sanitation' => 3]);
    rtiUnit($this, $type['id'], 'REEL-1');

    rtiDispatch($this, [['unit' => 'REEL-1']])->assertCreated();
    rtiReturn($this, [['unit' => 'REEL-1']])->assertCreated();

    $this->getJson(RTI_API.'/units/scan/REEL-1')->assertOk()->assertJsonPath('data.unit.status', 'available_clean')->assertJsonPath('data.can_dispatch', true);
});

test('the use limit of the type sends the unit to sanitation after the last allowed use', function (): void {
    $type = rtiType($this, ['code' => 'RACK', 'category' => 'glass_rack', 'tracking_mode' => 'serialized', 'requires_sanitation_on_return' => false, 'max_uses_before_sanitation' => 2]);
    rtiUnit($this, $type['id'], 'RACK-1');

    rtiDispatch($this, [['unit' => 'RACK-1']], [], '2026-06-01')->assertCreated();
    rtiReturn($this, [['unit' => 'RACK-1']], [], '2026-06-05')->assertCreated();
    expect($this->getJson(RTI_API.'/units/scan/RACK-1')->json('data.unit.status'))->toBe('available_clean');

    rtiDispatch($this, [['unit' => 'RACK-1']], [], '2026-06-06')->assertCreated();
    rtiReturn($this, [['unit' => 'RACK-1']], [], '2026-06-09')->assertCreated();
    expect($this->getJson(RTI_API.'/units/scan/RACK-1')->json('data.unit.status'))->toBe('returned_pending_sanitation');
});

test('a unit that is waiting for sanitation cannot be dispatched and the refusal says why', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']], [], '2026-06-01')->assertCreated();
    rtiReturn($this, [['unit' => 'IBC-000001']], [], '2026-06-05')->assertCreated();

    $this->getJson(RTI_API.'/units/scan/IBC-000001')->assertOk()->assertJsonPath('data.can_dispatch', false)->assertJsonPath('data.block', 'returned_pending_sanitation');

    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertStatus(422)
        ->assertJsonPath('code', 'BLOCKED_RETURNED_PENDING_SANITATION')
        ->assertJsonPath('context.serial_number', 'IBC-000001')
        ->assertJsonPath('context.status', 'returned_pending_sanitation')
        ->assertHeader('Content-Type', 'application/problem+json');
});

test('an IBC past its ADR inspection date cannot be dispatched', function (): void {
    rtiUnit($this, $this->ibc['id'], 'IBC-000009', ['next_inspection_due_at' => '2026-06-14']);

    rtiDispatch($this, [['unit' => 'IBC-000009']])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_INSPECTION_EXPIRED');
});

test('the residue of the last load must be compatible with the new product until a decontamination cycle is completed', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']], ['hazard_class' => 'ADR_8'], '2026-06-01')->assertCreated();
    rtiReturn($this, [['unit' => 'IBC-000001']], [], '2026-06-05')->assertCreated();

    // Standard wash: the unit is clean again but an acid residue stays compatible with acid only.
    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'standard_wash'])->assertCreated()->json('data');
    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed'])->assertOk();
    expect(rtiUnitStatus($this, $this->unit['id']))->toBe('available_clean');

    rtiDispatch($this, [['unit' => 'IBC-000001']], ['hazard_class' => 'ADR_3'])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_INCOMPATIBLE_RESIDUE')->assertJsonPath('context.reason', 'HAZARD_CLASS_INCOMPATIBLE');
    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_INCOMPATIBLE_RESIDUE');

    $decontamination = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'chemical_neutralization'])->assertCreated()->json('data');
    $this->postJson(RTI_API.'/sanitation/cycles/'.$decontamination['id'].'/complete', ['outcome' => 'passed', 'certificate_number' => 'CN-1'])->assertOk();

    rtiDispatch($this, [['unit' => 'IBC-000001']], ['hazard_class' => 'ADR_3'])->assertCreated();
});

test('a product that does not declare the allergens left in the container is refused', function (): void {
    $type = rtiType($this, ['code' => 'FOODIBC', 'category' => 'ibc_tank', 'tracking_mode' => 'serialized', 'requires_sanitation_on_return' => false, 'max_uses_before_sanitation' => 5]);
    rtiUnit($this, $type['id'], 'FOOD-1');

    rtiDispatch($this, [['unit' => 'FOOD-1']], ['hazard_class' => 'FOOD', 'allergen_flags' => ['milk', 'soy']], '2026-06-01')->assertCreated();
    rtiReturn($this, [['unit' => 'FOOD-1']], [], '2026-06-03')->assertCreated();

    rtiDispatch($this, [['unit' => 'FOOD-1']], ['hazard_class' => 'FOOD', 'allergen_flags' => ['milk']])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_INCOMPATIBLE_RESIDUE')->assertJsonPath('context.reason', 'ALLERGEN_RESIDUE');
    rtiDispatch($this, [['unit' => 'FOOD-1']], ['hazard_class' => 'FOOD', 'allergen_flags' => ['milk', 'soy', 'nuts']])->assertCreated();
});

test('a food product is never loaded into a container that carried a hazardous good', function (): void {
    $type = rtiType($this, ['code' => 'MIX', 'category' => 'ibc_tank', 'tracking_mode' => 'serialized', 'requires_sanitation_on_return' => false, 'max_uses_before_sanitation' => 5]);
    rtiUnit($this, $type['id'], 'MIX-1');

    rtiDispatch($this, [['unit' => 'MIX-1']], ['hazard_class' => 'ADR_3'], '2026-06-01')->assertCreated();
    rtiReturn($this, [['unit' => 'MIX-1']], [], '2026-06-02')->assertCreated();

    rtiDispatch($this, [['unit' => 'MIX-1']], ['hazard_class' => 'ADR_3', 'food_contact' => true])->assertStatus(422)->assertJsonPath('context.reason', 'FOOD_AFTER_NON_FOOD');
});

test('a returned unit found damaged goes to quarantine and cannot be dispatched', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']], [], '2026-06-01')->assertCreated();
    rtiReturn($this, [['unit' => 'IBC-000001', 'quarantine' => true, 'notes' => 'Crepa sul rubinetto']], [], '2026-06-02')->assertCreated();

    expect(rtiUnitStatus($this, $this->unit['id']))->toBe('quarantined_incompatible');
    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_QUARANTINED_INCOMPATIBLE');
});

test('a unit can only be returned by the counterparty that holds it', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertCreated();

    rtiReturn($this, [['unit' => 'IBC-000001']], ['counterparty_id' => (string) $this->secondCustomer->id])->assertStatus(422)->assertJsonPath('code', 'UNIT_NOT_HELD_BY_COUNTERPARTY');
});

test('a unit in the house cannot be returned and a return cannot precede the dispatch', function (): void {
    rtiReturn($this, [['unit' => 'IBC-000001']])->assertStatus(422)->assertJsonPath('code', 'UNIT_NOT_OUT');

    rtiDispatch($this, [['unit' => 'IBC-000001']], [], '2026-06-10')->assertCreated();
    rtiReturn($this, [['unit' => 'IBC-000001']], [], '2026-06-01')->assertStatus(422)->assertJsonPath('code', 'RETURN_BEFORE_OUTBOUND');
});

test('a dispatch to a supplier is a supplier movement and the unit goes to the supplier', function (): void {
    $supplier = tfrCustomer((string) $this->tenant->id, 'Fornitore Gamma');

    $movement = rtiDispatch($this, [['unit' => 'IBC-000001']], ['counterparty_type' => 'supplier', 'counterparty_id' => (string) $supplier->id])->assertCreated()->json('data.0');

    expect($movement['movement_type'])->toBe('outbound_to_supplier')->and(rtiUnitStatus($this, $this->unit['id']))->toBe('at_supplier');

    rtiReturn($this, [['unit' => 'IBC-000001']], ['counterparty_type' => 'supplier', 'counterparty_id' => (string) $supplier->id])->assertCreated()->assertJsonPath('data.0.movement_type', 'return_from_supplier');
});

test('the balance of the customer follows the units that are out', function (): void {
    rtiUnit($this, $this->ibc['id'], 'IBC-000002');
    rtiDispatch($this, [['unit' => 'IBC-000001'], ['unit' => 'IBC-000002']], [], '2026-06-01')->assertCreated();

    $balance = RtiCustodyBalance::query()->where('counterparty_id', $this->customer->id)->firstOrFail();
    expect($balance->quantity_in_custody)->toBe(2.0)->and($balance->serialized_units_count)->toBe(2)->and($balance->overdue_quantity)->toBe(0.0);

    rtiReturn($this, [['unit' => 'IBC-000001']], [], '2026-06-05')->assertCreated();
    $balance->refresh();
    expect($balance->quantity_in_custody)->toBe(1.0)->and($balance->serialized_units_count)->toBe(1);
});

test('the timeline of a unit lists its custody and cycles in order with the demurrage of the open custody', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']], ['hazard_class' => 'ADR_3'], '2026-04-20')->assertCreated();

    $timeline = $this->getJson(RTI_API.'/units/'.$this->unit['id'].'/timeline')->assertOk()->json('data');

    expect($timeline['events'])->toHaveCount(1)
        ->and($timeline['events'][0]['kind'])->toBe('movement')
        ->and($timeline['events'][0]['hazard_class'])->toBe('ADR_3')
        ->and($timeline['demurrage']['days_held'])->toBe(56)
        ->and($timeline['demurrage']['free_days'])->toBe(30)
        ->and($timeline['demurrage']['overdue_days'])->toBe(26)
        ->and($timeline['demurrage']['accrued'])->toEqual(52);
});

test('a movement of another company is invisible', function (): void {
    $movement = rtiDispatch($this, [['unit' => 'IBC-000001']])->assertCreated()->json('data.0');
    $other = Tenant::create(['name' => 'Rti Beta', 'legal_name' => 'Rti Beta SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    logisticsUser($other, 'admin');
    app(TenantContext::class)->setTenant($other);

    $this->getJson(RTI_API.'/movements/'.$movement['id'])->assertNotFound();
    $this->getJson(RTI_API.'/movements')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(RTI_API.'/units/scan/IBC-000001')->assertNotFound();
});
