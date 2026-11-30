<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;

require_once __DIR__.'/SurgeryClinicSupport.php';

uses(RefreshDatabase::class);

test('a procedure is booked with the turnover and sanitisation of the room, the recovery bed stay and the three WHO checklists', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);

    $id = (string) $this->postJson(SC_API.'/procedures', scBooking($clinic))
        ->assertCreated()
        ->assertJsonPath('data.status', 'scheduled')
        ->assertJsonPath('data.duration_minutes', 60)
        ->assertJsonPath('data.turnover_minutes', 15)
        ->assertJsonPath('data.sanitization_minutes', 20)
        ->assertJsonPath('data.patient_name', 'Mario Rossi')
        ->assertJsonPath('data.team.lead_surgeon', 'Dr. Anna Keller')
        ->json('data.id');

    $procedure = SurgicalProcedure::query()->findOrFail($id);

    expect($procedure->prep_start_at->format('H:i'))->toBe('08:45')
        ->and($procedure->surgery_end_at->format('H:i'))->toBe('10:00')
        ->and($procedure->blocked_until_at->format('H:i'))->toBe('10:35')
        ->and($procedure->recovery_start_at?->format('H:i'))->toBe('10:00')
        ->and($procedure->recovery_end_at?->format('H:i'))->toBe('11:30')
        ->and(WhoSafetyChecklist::query()->where('surgical_procedure_id', $id)->pluck('phase')->map(fn ($phase) => $phase->value)->sort()->values()->all())->toBe(['sign_in', 'sign_out', 'time_out'])
        ->and(SterileInstrumentKit::query()->findOrFail($clinic['kit'])->status->value)->toBe('reserved');
});

test('the operating room is held until the turnover and the sanitisation are over', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    scProcedure($this, $clinic);

    // The room is blocked until 10:35: a preparation that starts at 10:15 collides, one that starts at 10:35 does not.
    $this->postJson(SC_API.'/procedures', scBooking($clinic, [
        'surgery_start_at' => '2027-03-02 10:30:00', 'lead_surgeon_id' => $clinic['surgeon2'], 'scrub_nurse_id' => $clinic['scrub2'], 'assistant_surgeon_id' => null,
        'recovery_room_id' => null, 'sterile_instrument_kit_id' => $clinic['kit2'],
    ]))->assertUnprocessable()->assertJsonPath('code', 'room_not_available');

    $this->postJson(SC_API.'/procedures', scBooking($clinic, [
        'surgery_start_at' => '2027-03-02 10:50:00', 'lead_surgeon_id' => $clinic['surgeon2'], 'scrub_nurse_id' => $clinic['scrub2'], 'assistant_surgeon_id' => null,
        'recovery_room_id' => null, 'sterile_instrument_kit_id' => $clinic['kit2'],
    ]))->assertCreated();
});

test('a member of the team and the recovery bed cannot be in two places at the same time', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    scProcedure($this, $clinic);

    // Same surgeon, other room, overlapping time.
    $this->postJson(SC_API.'/procedures', scBooking($clinic, [
        'operating_room_id' => $clinic['or2'], 'recovery_room_id' => null, 'anesthesiologist_id' => $clinic['anesth'], 'scrub_nurse_id' => $clinic['scrub2'], 'sterile_instrument_kit_id' => $clinic['kit2'],
        'surgery_start_at' => '2027-03-02 09:30:00',
    ]))->assertUnprocessable()->assertJsonPath('code', 'staff_not_available');

    // Other team, other room, but the same recovery bed while it is occupied (10:00-11:30): the bed is needed from 11:00.
    $this->postJson(SC_API.'/procedures', scBooking($clinic, [
        'operating_room_id' => $clinic['or2'], 'lead_surgeon_id' => $clinic['surgeon2'], 'assistant_surgeon_id' => null, 'anesthesiologist_id' => $clinic['anesth'], 'scrub_nurse_id' => $clinic['scrub2'],
        'sterile_instrument_kit_id' => $clinic['kit2'], 'surgery_start_at' => '2027-03-02 10:30:00', 'duration_minutes' => 30, 'recovery_minutes' => 60,
    ]))->assertUnprocessable()->assertJsonPath('code', 'recovery_not_available');
});

test('the same sterile kit cannot be booked again before it is sterilised, and a kit that is not sterile is refused', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    scProcedure($this, $clinic);

    $other = [
        'operating_room_id' => $clinic['or2'], 'recovery_room_id' => null, 'lead_surgeon_id' => $clinic['surgeon2'], 'assistant_surgeon_id' => null,
        'anesthesiologist_id' => $clinic['anesth'], 'scrub_nurse_id' => $clinic['scrub2'], 'sterile_instrument_kit_id' => $clinic['kit'],
    ];

    // The first booking ends at 10:35, the kit needs 90 more minutes: 12:05. A prep at 11:00 is too early.
    $this->postJson(SC_API.'/procedures', scBooking($clinic, $other + ['surgery_start_at' => '2027-03-02 11:15:00']))->assertUnprocessable()->assertJsonPath('code', 'kit_not_available');
    $this->postJson(SC_API.'/procedures', scBooking($clinic, $other + ['surgery_start_at' => '2027-03-02 13:00:00']))->assertCreated();

    $unsterile = scMaster($this, 'kits', ['code' => 'KIT-3', 'name' => 'Not sterilised', 'instrument_count' => 10]);
    $this->postJson(SC_API.'/procedures', scBooking($clinic, array_merge($other, ['sterile_instrument_kit_id' => $unsterile, 'surgery_start_at' => '2027-03-03 09:00:00'])))
        ->assertUnprocessable()->assertJsonPath('code', 'kit_not_sterile');
});

test('the roles of the team are checked and the availability preview reports the conflicts without saving', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    scProcedure($this, $clinic);

    $this->postJson(SC_API.'/procedures', scBooking($clinic, ['scrub_nurse_id' => $clinic['surgeon2'], 'surgery_start_at' => '2027-03-03 09:00:00']))
        ->assertUnprocessable()->assertJsonPath('code', 'staff_role_mismatch');

    $preview = $this->postJson(SC_API.'/procedures/availability', scBooking($clinic, ['surgery_start_at' => '2027-03-02 09:30:00']))
        ->assertOk()
        ->assertJsonPath('data.available', false);

    expect(collect($preview->json('data.conflicts'))->pluck('code')->unique()->sort()->values()->all())->toContain('room_not_available', 'staff_not_available');
    expect(SurgicalProcedure::query()->count())->toBe(1);

    $this->postJson(SC_API.'/procedures/availability', scBooking($clinic, ['surgery_start_at' => '2027-03-04 09:00:00']))->assertOk()->assertJsonPath('data.available', true);
});

test('a booking can be moved and does not collide with itself, and cancelling releases the sterile kit', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $procedure = scProcedure($this, $clinic);

    $this->putJson(SC_API.'/procedures/'.$procedure->id, ['surgery_start_at' => '2027-03-02 09:15:00', 'duration_minutes' => 45])
        ->assertOk()
        ->assertJsonPath('data.duration_minutes', 45);

    expect($procedure->refresh()->surgery_start_at->format('H:i'))->toBe('09:15')->and($procedure->surgery_end_at->format('H:i'))->toBe('10:00');

    $this->postJson(SC_API.'/procedures/'.$procedure->id.'/cancel', ['reason' => 'Patient fever'])->assertOk()->assertJsonPath('data.status', 'cancelled');
    expect(SterileInstrumentKit::query()->findOrFail($clinic['kit'])->status->value)->toBe('sterile');

    // The cancelled booking frees the room: the same slot can be booked again.
    $this->postJson(SC_API.'/procedures', scBooking($clinic))->assertCreated();
});

test('the synoptic board shows the preparation, surgery, turnover and sanitisation blocks of the room and the recovery stay of the bed', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    scProcedure($this, $clinic);

    $board = $this->getJson(SC_API.'/board?date=2027-03-02')->assertOk()->json('data');
    $rooms = collect($board['rooms'])->keyBy('code');

    expect(collect($rooms['OR1']['blocks'])->pluck('kind')->all())->toBe(['prep', 'surgery', 'turnover', 'sanitization'])
        ->and(collect($rooms['REC1']['blocks'])->pluck('kind')->all())->toBe(['recovery'])
        ->and($rooms['OR2']['blocks'])->toBe([])
        ->and($rooms['OR1']['blocks'][0]['patient_reference'])->toStartWith('PT-');
});

test('a company never sees or uses the procedures and resources of another company', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $procedure = scProcedure($this, $clinic);

    $other = treasuryActor($this, 'accountant', $this->otherTenant);
    treasuryActAs($this, $other, $this->otherTenant);

    $this->getJson(SC_API.'/procedures/'.$procedure->id)->assertNotFound();
    $this->getJson(SC_API.'/procedures')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson(SC_API.'/procedures', scBooking($clinic))->assertUnprocessable();
    $this->getJson(SC_API.'/master/rooms')->assertOk()->assertJsonCount(0, 'data');
});

test('a patient name is required and a member without a clinic role cannot reach the clinic', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);

    $this->postJson(SC_API.'/procedures', scBooking($clinic, ['patient_name' => '']))->assertUnprocessable()->assertJsonValidationErrors(['patient_name']);

    $member = treasuryActor($this, 'member');
    treasuryActAs($this, $member);
    $this->getJson(SC_API.'/procedures')->assertForbidden();
});
