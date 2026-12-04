<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ReturnableTransportItems\Models\RtiSanitationCycle;
use Modules\ReturnableTransportItems\Models\RtiSerializedUnit;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    rtiSetUp($this);
    $this->ibc = rtiIbcType($this);
    $this->unit = rtiUnit($this, $this->ibc['id'], 'IBC-000001');
});

/** The unit goes out and comes back: it waits for sanitation. */
function rtiReturnedUnit(object $test): void
{
    rtiDispatch($test, [['unit' => 'IBC-000001']], [], '2026-06-01')->assertCreated();
    rtiReturn($test, [['unit' => 'IBC-000001']], [], '2026-06-05')->assertCreated();
}

test('the queue lists the units that wait for a wash or an inspection', function (): void {
    rtiReturnedUnit($this);
    rtiUnit($this, $this->ibc['id'], 'IBC-000002');
    rtiUnit($this, $this->ibc['id'], 'IBC-000003', ['next_inspection_due_at' => '2026-07-01']);

    $serials = collect($this->getJson(RTI_API.'/sanitation/queue')->assertOk()->json('data'))->pluck('serial_number')->sort()->values()->all();

    expect($serials)->toBe(['IBC-000001', 'IBC-000003']);
});

test('starting a wash puts the unit in sanitation and a passed wash releases it with the counters reset', function (): void {
    rtiReturnedUnit($this);

    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'high_temp_sanitization', 'performed_by' => 'Lavaggio Interno'])->assertCreated()->json('data');
    expect($cycle['status'])->toBe('in_progress')->and(rtiUnitStatus($this, $this->unit['id']))->toBe('in_sanitation');

    $done = $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed', 'certificate_number' => 'W-2026-77'])->assertOk()->json('data');

    expect($done['status'])->toBe('passed')->and($done['certificate_number'])->toBe('W-2026-77')->and($done['completed_at'])->not->toBeNull();

    $unit = $this->getJson(RTI_API.'/units/'.$this->unit['id'])->json('data');
    expect($unit['status'])->toBe('available_clean')
        ->and($unit['cycles_since_last_sanitation'])->toBe(0)
        ->and($unit['total_cycles_count'])->toBe(1)
        ->and($unit['last_sanitized_at'])->not->toBeNull();

    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertCreated();
});

test('a scheduled cycle does not touch the unit until it is started', function (): void {
    rtiReturnedUnit($this);

    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'standard_wash', 'start' => false])->assertCreated()->json('data');
    expect($cycle['status'])->toBe('scheduled')->and(rtiUnitStatus($this, $this->unit['id']))->toBe('returned_pending_sanitation');

    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/start')->assertOk()->assertJsonPath('data.status', 'in_progress');
    expect(rtiUnitStatus($this, $this->unit['id']))->toBe('in_sanitation');
    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/start')->assertStatus(422)->assertJsonPath('code', 'CYCLE_NOT_OPEN');
});

test('a failed cycle quarantines the unit', function (): void {
    rtiReturnedUnit($this);
    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'allergen_decontamination'])->assertCreated()->json('data');

    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'failed_quarantined', 'notes' => 'Tamponi positivi'])->assertOk()->assertJsonPath('data.status', 'failed_quarantined');

    expect(rtiUnitStatus($this, $this->unit['id']))->toBe('quarantined_incompatible');
    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_QUARANTINED_INCOMPATIBLE');
});

test('a unit has one open cycle at a time and a closed cycle cannot be closed again', function (): void {
    rtiReturnedUnit($this);
    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'standard_wash'])->assertCreated()->json('data');

    $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'standard_wash'])->assertStatus(422)->assertJsonPath('code', 'CYCLE_ALREADY_OPEN');

    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed'])->assertOk();
    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed'])->assertStatus(422)->assertJsonPath('code', 'CYCLE_NOT_OPEN');
});

test('a unit that is out cannot be washed', function (): void {
    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertCreated();

    $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'standard_wash'])->assertStatus(422)->assertJsonPath('code', 'UNIT_NOT_IN_HOUSE');
});

test('a passed ADR inspection needs the certificate and renews the validity by the interval of the type', function (): void {
    $expired = rtiUnit($this, $this->ibc['id'], 'IBC-000009', ['next_inspection_due_at' => '2026-05-01']);
    expect(rtiUnitStatus($this, $expired['id']))->toBe('inspection_expired');

    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $expired['id'], 'cycle_type' => 'adr_periodic_inspection_2_5y', 'performed_by' => 'Ente Notificato SA'])->assertCreated()->json('data');
    expect(rtiUnitStatus($this, $expired['id']))->toBe('in_sanitation');

    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed'])->assertStatus(422)->assertJsonPath('code', 'CERTIFICATE_REQUIRED');
    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed', 'certificate_number' => 'ADR-5521', 'completed_at' => '2026-06-15'])->assertOk()
        ->assertJsonPath('data.next_inspection_valid_until', '2028-12-15');

    $unit = $this->getJson(RTI_API.'/units/'.$expired['id'])->json('data');
    expect($unit['status'])->toBe('available_clean')->and($unit['next_inspection_due_at'])->toBe('2028-12-15')->and($unit['inspection_expired'])->toBeFalse();
});

test('the inspection date can be given by the notified body', function (): void {
    $expired = rtiUnit($this, $this->ibc['id'], 'IBC-000009', ['next_inspection_due_at' => '2026-05-01']);
    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $expired['id'], 'cycle_type' => 'adr_periodic_inspection_5y'])->assertCreated()->json('data');

    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed', 'certificate_number' => 'ADR-9', 'next_inspection_valid_until' => '2031-06-30'])->assertOk();

    expect($this->getJson(RTI_API.'/units/'.$expired['id'])->json('data.next_inspection_due_at'))->toBe('2031-06-30');
});

test('a wash does not release a unit whose ADR inspection is still expired', function (): void {
    $expired = rtiUnit($this, $this->ibc['id'], 'IBC-000009', ['next_inspection_due_at' => '2026-05-01']);
    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $expired['id'], 'cycle_type' => 'standard_wash'])->assertCreated()->json('data');

    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed'])->assertOk();

    expect(rtiUnitStatus($this, $expired['id']))->toBe('inspection_expired');
});

test('the compliance command flags the units whose inspection ran out while they were in the house', function (): void {
    expect(rtiUnitStatus($this, $this->unit['id']))->toBe('available_clean');

    $this->travelTo('2027-07-01 09:00:00');
    $this->artisan('rti:refresh-compliance', ['--tenant' => (string) $this->tenant->id])->assertSuccessful();

    expect(RtiSerializedUnit::query()->findOrFail($this->unit['id'])->status->value)->toBe('inspection_expired');
});

test('the cycles list filters by unit and status', function (): void {
    rtiReturnedUnit($this);
    $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'standard_wash'])->assertCreated();

    $this->getJson(RTI_API.'/sanitation/cycles?status=in_progress&rti_serialized_unit_id='.$this->unit['id'])->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.unit.serial_number', 'IBC-000001');
    expect(RtiSanitationCycle::query()->count())->toBe(1);
});

test('the timeline shows the cycles with their certificates', function (): void {
    rtiReturnedUnit($this);
    $cycle = $this->postJson(RTI_API.'/sanitation/cycles', ['rti_serialized_unit_id' => $this->unit['id'], 'cycle_type' => 'chemical_neutralization', 'previous_hazard_or_allergen' => 'ADR_8'])->assertCreated()->json('data');
    $this->postJson(RTI_API.'/sanitation/cycles/'.$cycle['id'].'/complete', ['outcome' => 'passed', 'certificate_number' => 'CN-7'])->assertOk();

    $events = $this->getJson(RTI_API.'/units/'.$this->unit['id'].'/timeline')->assertOk()->json('data.events');
    $cycleEvent = collect($events)->firstWhere('kind', 'cycle');

    expect($cycleEvent['type'])->toBe('chemical_neutralization')->and($cycleEvent['certificate_number'])->toBe('CN-7')->and($cycleEvent['previous_hazard_or_allergen'])->toBe('ADR_8');
});
