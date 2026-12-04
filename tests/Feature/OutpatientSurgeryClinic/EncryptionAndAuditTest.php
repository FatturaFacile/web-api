<?php

declare(strict_types=1);

use App\Services\Security\FieldEncryptionService;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

require_once __DIR__.'/SurgeryClinicSupport.php';

uses(RefreshDatabase::class);

test('the patient identity and the clinical text are AES-256-GCM ciphertext at rest and clear text through the API', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    $row = (array) DB::table('surgical_procedures')->where('id', $id)->first();

    foreach (['patient_name' => 'Mario Rossi', 'patient_birth_date' => '1975-04-12', 'patient_insurance_number' => '756.1234.5678.97', 'clinical_notes' => 'Inguinal hernia, no allergies'] as $column => $clear) {
        expect((string) $row[$column])->not->toContain($clear)
            ->and(FieldEncryptionService::isCiphertext((string) $row[$column]))->toBeTrue("{$column} is not ciphertext");
    }

    $this->getJson(SC_API.'/procedures/'.$id)->assertOk()
        ->assertJsonPath('data.patient_name', 'Mario Rossi')
        ->assertJsonPath('data.patient_birth_date', '1975-04-12')
        ->assertJsonPath('data.patient_insurance_number', '756.1234.5678.97')
        ->assertJsonPath('data.clinical_notes', 'Inguinal hernia, no allergies');

    // The list does not carry the clinical text.
    expect($this->getJson(SC_API.'/procedures')->assertOk()->json('data.0'))->not->toHaveKey('clinical_notes')->not->toHaveKey('patient_birth_date');
});

test('a ciphertext copied to another row does not decrypt: it is bound to the tenant, the table, the row and the field', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $first = scProcedure($this, $clinic);
    $second = scProcedure($this, $clinic, ['patient_name' => 'Laura Verdi', 'surgery_start_at' => '2027-03-03 09:00:00', 'sterile_instrument_kit_id' => $clinic['kit2']]);

    $stolen = (string) DB::table('surgical_procedures')->where('id', $first->id)->value('patient_name');
    DB::table('surgical_procedures')->where('id', $second->id)->update(['patient_name' => $stolen]);

    expect(fn () => SurgicalProcedure::query()->findOrFail($second->id)->patient_name)->toThrow(RuntimeException::class);
});

test('the clinical records never put the clear identity of the patient in the audit ledger', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'checked_in'])->assertOk();

    $payloads = DB::table('enterprise_audit_ledger')->where('resource_id', $id)->get(['payload_before', 'payload_after'])->map(fn (object $row): string => (string) $row->payload_before.(string) $row->payload_after)->implode('');

    expect($payloads)->not->toBe('')->not->toContain('Mario Rossi')->not->toContain('Inguinal hernia, no allergies')->not->toContain('756.1234.5678.97');
});

test('every read of a surgical record, every state transition and every narcotic is appended to the audit ledger', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $actions = fn (): array => DB::table('enterprise_audit_ledger')->where('module_code', 'outpatient_surgery_clinic')->where('resource_id', $id)->pluck('action')->all();

    expect($actions())->not->toContain('STATE_TRANSITION')->not->toContain('NARCOTIC_ADMINISTERED');

    $this->getJson(SC_API.'/procedures/'.$id)->assertOk();
    $this->getJson(SC_API.'/procedures/'.$id.'/checklists')->assertOk();
    scToSurgery($this, $id);
    $this->postJson(SC_API.'/procedures/'.$id.'/drugs', ['drug_name' => 'Fentanyl', 'quantity' => 0.1, 'unit' => 'mg', 'route' => 'iv', 'is_narcotic' => true, 'administered_by_id' => $clinic['anesth'], 'witness_id' => $clinic['scrub']])->assertCreated();
    scToCompleted($this, $id);

    $recorded = array_count_values($actions());

    // checked_in, signed_in, timed_out, in_surgery, signed_out, completed.
    expect($recorded['VIEWED'])->toBeGreaterThanOrEqual(2)
        ->and($recorded['STATE_TRANSITION'])->toBe(6)
        ->and($recorded['NARCOTIC_ADMINISTERED'])->toBe(1)
        ->and($recorded['COUNTS_RECONCILED'])->toBe(1);

    $transitions = DB::table('enterprise_audit_ledger')->where('resource_id', $id)->where('action', 'STATE_TRANSITION')->orderBy('event_timestamp')->get()
        ->map(fn (object $row): string => (string) json_decode((string) $row->payload_after, true)['status'])->all();

    expect($transitions)->toContain('checked_in', 'in_surgery', 'completed');
});

test('the audit ledger of the clinical records is a verifiable hash chain', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $this->getJson(SC_API.'/procedures/'.$id)->assertOk();
    $this->postJson(SC_API.'/procedures/'.$id.'/advance', ['target' => 'checked_in'])->assertOk();

    expect(DB::table('enterprise_audit_ledger')->where('tenant_id', $this->tenant->id)->where('module_code', 'outpatient_surgery_clinic')->count())->toBeGreaterThan(2);

    $this->artisan('audit-ledger:verify', ['--tenant' => (string) $this->tenant->id])->assertExitCode(0);
});

test('a clinical record of a procedure of another company is invisible to the audit readers and to the API', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    $other = treasuryActor($this, 'owner', $this->otherTenant);
    treasuryActAs($this, $other, $this->otherTenant);

    $this->getJson(SC_API.'/procedures/'.$id.'/checklists')->assertNotFound();
    $this->getJson(SC_API.'/procedures/'.$id.'/drugs')->assertNotFound();
    $this->getJson(SC_API.'/narcotics-register')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(SC_API.'/fees/splits')->assertOk()->assertJsonCount(0, 'data');
});
