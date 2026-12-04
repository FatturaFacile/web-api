<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Models\ImplantStockLot;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;

require_once __DIR__.'/SurgeryClinicSupport.php';

uses(RefreshDatabase::class);

test('the incision cannot start without the Sign-In and the Time-Out and the phases are signed in order', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'in_surgery'])->assertUnprocessable()->assertJsonPath('code', 'invalid_transition');
    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'checked_in'])->assertOk()->assertJsonPath('data.status', 'checked_in');

    // The Time-Out cannot be signed before the Sign-In, and the incision needs the initial counts on top of the two phases.
    $items = fn (string $phase): array => array_map(fn (array $item): array => ['key' => $item['key'], 'checked' => true], collect($this->getJson(SC_API.'/procedures/'.$id.'/checklists')->json('data'))->firstWhere('phase', $phase)['items']);
    $this->postJson(SC_API.'/procedures/'.$id.'/checklists/time_out/complete', ['items' => $items('time_out')])->assertUnprocessable()->assertJsonPath('code', 'checklist_phase_out_of_order');

    $this->postJson(SC_API.'/procedures/'.$id.'/counts', ['stage' => 'initial', 'gauze_count' => 20, 'instrument_count' => 28])->assertOk();
    scSignPhase($this, $id, 'sign_in');
    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'in_surgery'])->assertUnprocessable()->assertJsonPath('code', 'invalid_transition');

    scSignPhase($this, $id, 'time_out');
    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'in_surgery'])->assertOk()->assertJsonPath('data.status', 'in_surgery');
    expect(SterileInstrumentKit::query()->findOrFail($clinic['kit'])->status->value)->toBe('in_use')
        ->and(SurgicalProcedure::query()->findOrFail($id)->incision_at)->not->toBeNull();
});

test('the incision needs the initial counts and a phase with an unticked mandatory item is not signed', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'checked_in'])->assertOk();

    $signIn = collect($this->getJson(SC_API.'/procedures/'.$id.'/checklists')->json('data'))->firstWhere('phase', 'sign_in')['items'];
    $partial = array_map(fn (array $item): array => ['key' => $item['key'], 'checked' => $item['key'] !== 'patient_identity_confirmed'], $signIn);

    $this->postJson(SC_API.'/procedures/'.$id.'/checklists/sign_in/complete', ['items' => $partial])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'checklist_mandatory_items')
        ->assertJsonPath('context.missing', 'patient_identity_confirmed');
    expect(SurgicalProcedure::query()->findOrFail($id)->status->value)->toBe('checked_in');

    $this->postJson(SC_API.'/procedures/'.$id.'/checklists/sign_in/complete', ['items' => [['key' => 'not_an_item', 'checked' => true]]])->assertUnprocessable()->assertJsonPath('code', 'checklist_item_unknown');

    scSignPhase($this, $id, 'sign_in');
    scSignPhase($this, $id, 'time_out');
    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'in_surgery'])->assertUnprocessable()->assertJsonPath('code', 'initial_counts_required');

    // The signed phase cannot be signed twice and keeps its signature.
    $this->postJson(SC_API.'/procedures/'.$id.'/checklists/sign_in/complete', ['items' => [['key' => 'patient_identity_confirmed', 'checked' => true]]])->assertUnprocessable();
    $checklist = WhoSafetyChecklist::query()->where('surgical_procedure_id', $id)->where('phase', 'sign_in')->firstOrFail();
    expect($checklist->signature_hash)->toHaveLength(64)->and((string) $checklist->signed_by)->toBe((string) $this->actor->id);
});

test('the Sign-Out and the closure are blocked while the final counts do not match the initial counts', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    scToSurgery($this, $id);

    $this->postJson(SC_API.'/procedures/'.$id.'/counts', ['stage' => 'final', 'gauze_count' => 19, 'instrument_count' => 28])
        ->assertOk()
        ->assertJsonPath('data.counts.reconciled', false)
        ->assertJsonPath('data.counts.mismatch', true);

    $signOut = collect($this->getJson(SC_API.'/procedures/'.$id.'/checklists')->json('data'))->firstWhere('phase', 'sign_out')['items'];
    $ticked = array_map(fn (array $item): array => ['key' => $item['key'], 'checked' => true], $signOut);
    $this->postJson(SC_API.'/procedures/'.$id.'/checklists/sign_out/complete', ['items' => $ticked])->assertUnprocessable()->assertJsonPath('code', 'counts_not_reconciled');

    // After the recount the Sign-Out is signed and the procedure is closed; the kit goes back to the sterilisation department.
    scToCompleted($this, $id);
    expect(SterileInstrumentKit::query()->findOrFail($clinic['kit'])->status->value)->toBe('contaminated')
        ->and(SurgicalProcedure::query()->findOrFail($id)->closed_at)->not->toBeNull();
    $this->postJson(SC_API.'/procedures/'.$id.'/cancel', [])->assertUnprocessable()->assertJsonPath('code', 'invalid_transition');
});

test('an implanted device scanned from its UDI is logged for the patient and deducted from the stock', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $lot = ImplantStockLot::query()->create(['tenant_id' => $this->tenant->id, 'gtin' => '07612345000121', 'lot_number' => 'LOT2026A', 'expiry_date' => '2030-12-31', 'device_name' => 'Hernia mesh', 'manufacturer' => 'MedSurg AG', 'quantity_on_hand' => 3, 'unit_cost' => 180]);

    // Implants are logged during the surgery only.
    $this->postJson(SC_API.'/procedures/'.$id.'/implants', ['udi_barcode' => '(01)07612345000121(17)301231(10)LOT2026A'])->assertUnprocessable()->assertJsonPath('code', 'procedure_not_in_surgery');

    scToSurgery($this, $id);

    $this->postJson(SC_API.'/procedures/'.$id.'/implants', ['udi_barcode' => '(01)07612345000121(17)301231(10)LOT2026A'])
        ->assertCreated()
        ->assertJsonPath('data.gtin', '07612345000121')
        ->assertJsonPath('data.lot_number', 'LOT2026A')
        ->assertJsonPath('data.device_name', 'Hernia mesh')
        ->assertJsonPath('data.expiry_date', '2030-12-31');

    expect($lot->refresh()->quantity_on_hand)->toBe(2)
        ->and(DB::table('implantable_prosthesis_logs')->value('patient_name'))->not->toBe('Mario Rossi');

    $this->getJson(SC_API.'/procedures/'.$id.'/implants')->assertOk()->assertJsonCount(1, 'data');
});

test('an expired, unknown, wrongly scanned or already implanted device is refused and consignment stock is entered on first use', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    ImplantStockLot::query()->create(['tenant_id' => $this->tenant->id, 'gtin' => '07612345000299', 'lot_number' => 'L9', 'serial_number' => 'SN1', 'expiry_date' => '2030-01-31', 'device_name' => 'Lens', 'manufacturer' => 'OptiLens', 'quantity_on_hand' => 1]);
    scToSurgery($this, $id);
    $url = SC_API.'/procedures/'.$id.'/implants';

    $this->postJson($url, ['udi_barcode' => '(01)07612345000121(17)260131(10)OLD'])->assertUnprocessable()->assertJsonPath('code', 'udi_expired');
    $this->postJson($url, ['udi_barcode' => '(01)07612345000122(10)A'])->assertUnprocessable()->assertJsonPath('code', 'udi_gtin_checksum');
    $this->postJson($url, ['udi_barcode' => '(01)07612345000121(17)301231(10)UNKNOWN'])->assertUnprocessable()->assertJsonPath('code', 'udi_stock_unavailable');

    $this->postJson($url, ['udi_barcode' => '(01)07612345000299(17)300131(10)L9(21)SN1'])->assertCreated();
    $this->postJson($url, ['udi_barcode' => '(01)07612345000299(17)300131(10)L9(21)SN1'])->assertUnprocessable()->assertJsonPath('code', 'udi_already_implanted');

    // Consignment device unknown to the stock list: entered by the operator who names it, then consumed.
    $this->postJson($url, ['udi_barcode' => '(01)07612345000367(17)310630(10)CONS1', 'device_name' => 'Screw 4.5', 'manufacturer' => 'OrthoMed'])
        ->assertCreated()
        ->assertJsonPath('data.is_consignment', true);
    expect(ImplantStockLot::query()->where('lot_number', 'CONS1')->firstOrFail()->quantity_on_hand)->toBe(0);
});

test('a narcotic needs a witness other than the person who gives it and gets the next number of the gapless register', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $url = SC_API.'/procedures/'.$id.'/drugs';
    $fentanyl = ['drug_name' => 'Fentanyl', 'atc_code' => 'N01AH01', 'quantity' => 0.1, 'unit' => 'mg', 'route' => 'iv', 'is_narcotic' => true, 'administered_by_id' => $clinic['anesth']];

    // Drugs are given after the Sign-In.
    $this->postJson($url, $fentanyl + ['witness_id' => $clinic['scrub']])->assertUnprocessable()->assertJsonPath('code', 'drug_not_allowed_now');

    scToSurgery($this, $id);

    $this->postJson($url, $fentanyl)->assertUnprocessable()->assertJsonPath('code', 'narcotic_witness_required');
    $this->postJson($url, $fentanyl + ['witness_id' => $clinic['anesth']])->assertUnprocessable()->assertJsonPath('code', 'witness_must_differ');
    $this->postJson($url, $fentanyl + ['witness_id' => $clinic['scrub']])->assertCreated()->assertJsonPath('data.register_number', 1)->assertJsonPath('data.witness', 'Giulia Conti');
    $this->postJson($url, array_merge($fentanyl, ['quantity' => 0.05, 'witness_id' => $clinic['scrub']]))->assertCreated()->assertJsonPath('data.register_number', 2);

    // A normal drug takes no register number and no witness.
    $this->postJson($url, ['drug_name' => 'Cefazolin', 'quantity' => 2, 'unit' => 'g', 'route' => 'iv', 'administered_by_id' => $clinic['anesth']])->assertCreated()->assertJsonPath('data.register_number', null);

    $this->getJson(SC_API.'/narcotics-register')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.1.register_number', 2);
    $this->getJson(SC_API.'/procedures/'.$id.'/drugs')->assertOk()->assertJsonCount(3, 'data');
});

test('the anaesthesia chart is saved encrypted and read back, and a completed procedure is closed to changes', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $chart = ['asa_class' => 2, 'technique' => 'general', 'airway' => 'LMA', 'notes' => 'Uneventful', 'vitals' => [['at' => '2027-03-02 09:05:00', 'heart_rate' => 72, 'systolic' => 120, 'diastolic' => 80, 'spo2' => 99]]];

    $this->putJson(SC_API.'/procedures/'.$id.'/anesthesia', $chart)->assertOk()->assertJsonPath('data.anesthesia_record.technique', 'general')->assertJsonPath('data.anesthesia_record.vitals.0.heart_rate', 72);
    expect((string) DB::table('surgical_procedures')->where('id', $id)->value('anesthesia_record'))->not->toContain('general');

    scToSurgery($this, $id);
    scToCompleted($this, $id);

    $this->putJson(SC_API.'/procedures/'.$id.'/anesthesia', $chart)->assertUnprocessable()->assertJsonPath('code', 'procedure_locked');
});
