<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;

require_once __DIR__.'/SurgeryClinicSupport.php';

uses(RefreshDatabase::class);

test('the preview splits the episode between LAMal, the supplementary LCA and the patient with the deductible and the co-pay', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    $response = $this->postJson(SC_API.'/procedures/'.$id.'/billing/preview', ['payers' => [['convention_code' => 'LAMAL'], ['convention_code' => 'LCA']]])
        ->assertOk()
        ->assertJsonPath('data.total', 10000)
        ->assertJsonPath('data.insurer_total', 10000)
        ->assertJsonPath('data.patient_total', 0)
        ->assertJsonCount(3, 'data.claims');

    // 10000.00 - 300.00 deductible = 9700.00; 10% co-pay = 970.00; LAMal pays 8730.00; the LCA covers the 1270.00 the patient would owe.
    expect($response->json('data.claims.0'))->toMatchArray(['payer_type' => 'lamal', 'covered_amount' => 8730, 'deductible_amount' => 300, 'copay_amount' => 970, 'patient_amount' => 1270])
        ->and($response->json('data.claims.1'))->toMatchArray(['payer_type' => 'lca', 'covered_amount' => 1270, 'patient_amount' => 0])
        ->and($response->json('data.claims.2'))->toMatchArray(['payer_type' => 'self_pay', 'patient_amount' => 0]);
    expect(ClinicInsuranceClaim::query()->count())->toBe(0);
});

test('the remaining deductible and ceiling of the policy can be overridden and the excess over the ceiling stays with the patient', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    $response = $this->postJson(SC_API.'/procedures/'.$id.'/billing/preview', ['payers' => [['convention_code' => 'UNISALUTE', 'deductible_remaining' => 0, 'ceiling_remaining' => 4000]]])->assertOk();

    // No deductible: 10% co-pay = 1000.00, base cover 9000.00, ceiling 4000.00 -> excess 5000.00; the patient owes co-pay and excess.
    expect($response->json('data.claims.0'))->toMatchArray(['covered_amount' => 4000, 'copay_amount' => 1000, 'excess_amount' => 5000, 'patient_amount' => 6000])
        ->and($response->json('data.patient_total'))->toEqual(6000)
        ->and($response->json('data.claims.1.patient_amount'))->toEqual(6000);
});

test('the split is saved as draft claims, replaced by a new split and refused for an unknown convention or without an amount', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => [['convention_code' => 'LAMAL']]])->assertCreated()->assertJsonCount(2, 'data.claims');
    expect(ClinicInsuranceClaim::query()->where('surgical_procedure_id', $id)->count())->toBe(2);

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => []])->assertCreated();
    expect(ClinicInsuranceClaim::query()->where('surgical_procedure_id', $id)->count())->toBe(1);

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => [['convention_code' => 'NOPE']]])->assertUnprocessable()->assertJsonPath('code', 'payer_convention_unknown');

    $free = (string) scProcedure($this, $clinic, ['billable_amount' => 0, 'tariff_system' => null, 'tariff_code' => null, 'surgery_start_at' => '2027-03-04 09:00:00', 'sterile_instrument_kit_id' => $clinic['kit2']])->id;
    $this->postJson(SC_API.'/procedures/'.$free.'/billing/preview', ['payers' => []])->assertUnprocessable()->assertJsonPath('code', 'no_billable_amount');
});

test('the invoices of the claims are created only for a completed episode, with a contact for every insurer, and never again for the same claims', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $patient = scCustomer($this->tenant);
    $insurer = scCustomer($this->tenant, 'LAMal Insurer');
    $supplementary = scCustomer($this->tenant, 'LCA Insurer');
    $id = (string) scProcedure($this, $clinic, ['customer_id' => (string) $patient->id])->id;

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => [['convention_code' => 'LAMAL', 'deductible_remaining' => 300]]])->assertCreated();
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/invoice', ['payer_contacts' => [1 => (string) $insurer->id]])->assertUnprocessable()->assertJsonPath('code', 'procedure_not_completed');

    scToSurgery($this, $id);
    scToCompleted($this, $id);

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/invoice', ['payer_contacts' => []])->assertUnprocessable()->assertJsonPath('code', 'payer_contact_required');
    expect(ClinicInsuranceClaim::query()->whereNotNull('invoice_id')->count())->toBe(0);

    // 1270.00 stays with the patient after LAMal; the patient is invoiced for it, LAMal for 8730.00.
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/invoice', ['payer_contacts' => [1 => (string) $insurer->id, 2 => (string) $supplementary->id]])->assertCreated();

    $claims = ClinicInsuranceClaim::query()->where('surgical_procedure_id', $id)->orderBy('sequence')->get();
    expect($claims)->toHaveCount(2)
        ->and($claims->every(fn (ClinicInsuranceClaim $claim): bool => $claim->status->value === 'invoiced' && $claim->invoice_id !== null))->toBeTrue()
        ->and((float) SalesInvoice::query()->findOrFail($claims[0]->invoice_id)->total_gross)->toBe(8730.0)
        ->and((float) SalesInvoice::query()->findOrFail($claims[1]->invoice_id)->total_gross)->toBe(1270.0);

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/invoice', ['payer_contacts' => [1 => (string) $insurer->id]])->assertUnprocessable()->assertJsonPath('code', 'claims_not_split');
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => []])->assertUnprocessable()->assertJsonPath('code', 'claims_already_invoiced');
});

test('the MediData payload needs the ZSR and the GLN of the structure and carries the TARMED service and the payers of the split', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => [['convention_code' => 'LAMAL'], ['convention_code' => 'LCA']]])->assertCreated();

    // Not completed yet.
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'medidata'])->assertUnprocessable()->assertJsonPath('code', 'procedure_not_completed');

    scToSurgery($this, $id);
    scToCompleted($this, $id);

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'medidata'])->assertUnprocessable()->assertJsonPath('code', 'billing_profile_incomplete');
    $this->putJson(SC_API.'/billing/profile', ['zsr_number' => 'Z123456', 'gln' => '7601000000001', 'canton' => 'TI'])->assertOk()->assertJsonPath('data.zsr_number', 'Z123456');

    $files = $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'medidata'])->assertOk()->assertJsonCount(3, 'data')->json('data');
    $document = new DOMDocument;

    expect($document->loadXML($files[0]['payload']))->toBeTrue()
        ->and($files[0]['flow'])->toBe('medidata')
        ->and($files[0]['checksum'])->toBe(hash('sha256', $files[0]['payload']))
        ->and($files[0]['payload'])->toContain('zsr="Z123456"')->toContain('record_tarmed')->toContain('code="39.0300"')->toContain('type="lca"');

    $stored = ClinicInsuranceClaim::query()->where('surgical_procedure_id', $id)->orderBy('sequence')->firstOrFail();
    // The payload carries the identity of the patient: ciphertext at rest, clear text through the download.
    expect((string) DB::table('clinic_insurance_claims')->where('id', $stored->id)->value('xml_payload'))->not->toContain('Mario Rossi')->not->toContain('<request');
    $this->get(SC_API.'/claims/'.$stored->id.'/payload')->assertOk()->assertSee('Mario Rossi', false);
    $this->get(SC_API.'/claims/'.$stored->id.'/payload')->assertOk()->assertHeader('Content-Type', 'application/xml; charset=UTF-8');
});

test('the SwissDRG episode is billed with the cost weight times the base rate in the MediData payload', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic, ['care_setting' => 'stationary', 'tariff_system' => 'swissdrg', 'tariff_code' => 'H08B', 'billable_amount' => null])->id;

    // The amount comes from the tariff: 0.87 * 10500.00 = 9135.00.
    $this->getJson(SC_API.'/procedures/'.$id)->assertOk()->assertJsonPath('data.billable_amount', 9135);
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => [['convention_code' => 'LAMAL']]])->assertCreated();
    $this->putJson(SC_API.'/billing/profile', ['zsr_number' => 'Z1', 'gln' => '7601000000001'])->assertOk();
    scToSurgery($this, $id);
    scToCompleted($this, $id);

    $files = $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'medidata'])->assertOk()->json('data');

    expect($files[0]['payload'])->toContain('code="H08B"')->toContain('cost_weight="0.870"')->toContain('amount="9135.00"')->toContain('place="hospital"');
});

test('the Italian flows: the Sistema TS expense of the patient and the SDO / ASA flow of the period, and no MediData for an Italian episode', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic, ['jurisdiction' => 'IT', 'tariff_system' => 'it_nomenclature', 'tariff_code' => '53.00', 'billable_amount' => null, 'patient_insurance_number' => 'BNCLRA85M41F205Z'])->id;

    $this->getJson(SC_API.'/procedures/'.$id)->assertOk()->assertJsonPath('data.billable_amount', 1250)->assertJsonPath('data.currency', 'EUR');
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => [['convention_code' => 'FASI']]])->assertCreated();
    scToSurgery($this, $id);
    scToCompleted($this, $id);

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'medidata'])->assertUnprocessable()->assertJsonPath('code', 'export_not_supported');

    // FASI covers 80%: 1000.00; the patient pays 250.00, reported as a health expense.
    $ts = $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'sistema_ts', 'payment_traceable' => true, 'payment_date' => '2027-03-05'])->assertOk()->assertJsonCount(1, 'data')->json('data.0');
    expect($ts['payload'])->toContain('<cfCittadino>BNCLRA85M41F205Z</cfCittadino>')->toContain('<tipoSpesa>SR</tipoSpesa>')->toContain('<importo>250.00</importo>')->toContain('<pagamentoTracciato>SI</pagamentoTracciato>');

    $opposed = $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'sistema_ts', 'patient_opposition' => true])->assertOk()->json('data.0');
    expect($opposed['payload'])->not->toContain('cfCittadino')->toContain('<opposizione>1</opposizione>');

    $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'sdo_asa'])->assertUnprocessable()->assertJsonPath('code', 'billing_profile_incomplete');
    $this->putJson(SC_API.'/billing/profile', ['structure_code' => '030123'])->assertOk();

    $flow = $this->postJson(SC_API.'/procedures/'.$id.'/billing/export', ['flow' => 'sdo_asa', 'period' => '2027-03', 'private_practice' => true])->assertOk()->json('data.0');
    $lines = explode("\n", trim($flow['payload']));

    expect($lines[0])->toBe('H|030123|ASA|2027-03')
        ->and($lines[1])->toContain('|53.00|')->toContain('|1250.00|LP|FASI')
        ->and(end($lines))->toBe('T|1|1250.00')
        ->and($flow['claim_id'])->toBeNull();
});

test('the claims of another company are not reachable', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => [['convention_code' => 'LAMAL']]])->assertCreated();
    $claim = ClinicInsuranceClaim::query()->firstOrFail();

    $other = treasuryActor($this, 'accountant', $this->otherTenant);
    treasuryActAs($this, $other, $this->otherTenant);

    $this->getJson(SC_API.'/procedures/'.$id.'/claims')->assertNotFound();
    $this->get(SC_API.'/claims/'.$claim->id.'/payload')->assertNotFound();
    $this->postJson(SC_API.'/procedures/'.$id.'/billing/preview', ['payers' => []])->assertNotFound();
});
