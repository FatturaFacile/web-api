<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;
use Modules\OutpatientSurgeryClinic\Models\FeeSplitRule;

require_once __DIR__.'/SurgeryClinicSupport.php';

uses(RefreshDatabase::class);

/**
 * A completed and invoiced episode of 10000.00 billed to the patient alone (one invoice), with the fee split calculated.
 *
 * @param  array<string, string>  $clinic
 * @return array{0: string, 1: SalesInvoice}
 */
function scInvoicedEpisode(object $test, array $clinic): array
{
    $patient = scCustomer($test->tenant);
    $id = (string) scProcedure($test, $clinic, ['customer_id' => (string) $patient->id])->id;
    scToSurgery($test, $id);
    scToCompleted($test, $id);
    $test->postJson(SC_API.'/procedures/'.$id.'/billing/split', ['payers' => []])->assertCreated();
    $test->postJson(SC_API.'/procedures/'.$id.'/billing/invoice', ['payer_contacts' => []])->assertCreated();
    $test->postJson(SC_API.'/procedures/'.$id.'/fees/calculate')->assertCreated();

    return [$id, SalesInvoice::query()->findOrFail(ClinicInsuranceClaim::query()->where('surgical_procedure_id', $id)->value('invoice_id'))];
}

function scPay(SalesInvoice $invoice, string $paid): void
{
    $invoice->forceFill(['total_paid' => $paid, 'payment_status' => (float) $paid >= (float) $invoice->total_gross ? 'paid' : 'partially_paid'])->save();
}

test('the fees are split between the surgical team and the clinic after the room rental and the materials', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    $response = $this->postJson(SC_API.'/procedures/'.$id.'/fees/calculate')->assertCreated()->assertJsonCount(4, 'data');
    $byRole = collect($response->json('data'))->keyBy('role');

    // Base of every doctor: 10000.00 - 1500.00 room rental - 500.00 materials = 8000.00.
    expect($byRole['lead_surgeon']['accrued_amount'])->toEqual(4800)
        ->and($byRole['assistant_surgeon']['accrued_amount'])->toEqual(1200)
        ->and($byRole['anesthesiologist']['accrued_amount'])->toEqual(1200)
        ->and($byRole['clinic']['accrued_amount'])->toEqual(2800)
        ->and($byRole['lead_surgeon']['room_rental_deduction'])->toEqual(1500)
        ->and($byRole['lead_surgeon']['materials_deduction'])->toEqual(500)
        ->and($byRole['lead_surgeon']['status'])->toBe('accrued')
        ->and($byRole['clinic']['clinic_staff_member_id'])->toBeNull();

    // A new calculation replaces the previous one.
    $this->postJson(SC_API.'/procedures/'.$id.'/fees/calculate')->assertCreated();
    expect(DoctorFeeSplit::query()->where('surgical_procedure_id', $id)->count())->toBe(4);
});

test('a fixed tariff rule of a tariff code wins over the general percentage rule and no rule means no split', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    $id = (string) scProcedure($this, $clinic)->id;

    scMaster($this, 'fee-rules', ['role' => 'anesthesiologist', 'tariff_code' => '39.0300', 'rule_type' => 'fixed', 'rule_value' => 900, 'deduct_room_rental' => false, 'deduct_materials' => false]);
    $byRole = collect($this->postJson(SC_API.'/procedures/'.$id.'/fees/calculate')->assertCreated()->json('data'))->keyBy('role');

    expect($byRole['anesthesiologist']['accrued_amount'])->toEqual(900)->and($byRole['clinic']['accrued_amount'])->toEqual(10000 - 4800 - 1200 - 900);

    FeeSplitRule::query()->delete();
    $this->postJson(SC_API.'/procedures/'.$id.'/fees/calculate')->assertUnprocessable()->assertJsonPath('code', 'no_fee_rules');
});

test('a share is payable only for the cash collected on the invoice and a payout never runs ahead of it', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    [$id, $invoice] = scInvoicedEpisode($this, $clinic);

    // Invoiced but nothing collected: nothing to settle.
    $this->postJson(SC_API.'/fees/reconcile')->assertOk();
    $this->postJson(SC_API.'/fees/settle/'.$clinic['surgeon'])->assertUnprocessable()->assertJsonPath('code', 'nothing_to_settle');

    // A quarter of the invoice is collected: a quarter of every share becomes payable.
    scPay($invoice, '2500.00');
    $this->postJson(SC_API.'/fees/reconcile')->assertOk()->assertJsonPath('data.changed', 4);

    $splits = collect($this->getJson(SC_API.'/fees/splits?staff_member_id='.$clinic['surgeon'])->assertOk()->json('data'));
    expect($splits)->toHaveCount(1)
        ->and($splits[0]['collected_amount'])->toEqual(1200)
        ->and($splits[0]['liquidatable_amount'])->toEqual(1200)
        ->and($splits[0]['status'])->toBe('partially_collected');

    $this->postJson(SC_API.'/fees/settle/'.$clinic['surgeon'])->assertCreated()->assertJsonPath('data.total_amount', 1200)->assertJsonPath('data.statement_number', 'FEE-2027-0001');
    $this->postJson(SC_API.'/fees/settle/'.$clinic['surgeon'])->assertUnprocessable()->assertJsonPath('code', 'nothing_to_settle');

    // The rest is collected: the missing three quarters become payable and the share is settled.
    scPay($invoice->refresh(), '10000.00');
    $this->postJson(SC_API.'/fees/settle/'.$clinic['surgeon'])->assertCreated()->assertJsonPath('data.total_amount', 3600)->assertJsonPath('data.statement_number', 'FEE-2027-0002');

    $split = DoctorFeeSplit::query()->where('clinic_staff_member_id', $clinic['surgeon'])->firstOrFail();
    expect((float) $split->settled_amount)->toBe(4800.0)->and($split->status->value)->toBe('settled');

    $this->getJson(SC_API.'/fees/settlements?staff_member_id='.$clinic['surgeon'])->assertOk()->assertJsonCount(2, 'data');
    $this->postJson(SC_API.'/procedures/'.$id.'/fees/calculate')->assertUnprocessable()->assertJsonPath('code', 'fee_split_locked');
});

test('the overview totals what is accrued, collected, paid out and still waiting for the cash by party', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    [, $invoice] = scInvoicedEpisode($this, $clinic);
    scPay($invoice, '5000.00');
    $this->postJson(SC_API.'/fees/reconcile')->assertOk();
    $this->postJson(SC_API.'/fees/settle/'.$clinic['anesth'])->assertCreated();

    $overview = collect($this->getJson(SC_API.'/fees/overview')->assertOk()->json('data'))->keyBy('role');

    expect($overview['lead_surgeon'])->toMatchArray(['accrued' => 4800, 'collected' => 2400, 'settled' => 0, 'liquidatable' => 2400, 'pending_collection' => 2400])
        ->and($overview['anesthesiologist'])->toMatchArray(['accrued' => 1200, 'collected' => 600, 'settled' => 600, 'liquidatable' => 0, 'pending_collection' => 600])
        ->and($overview['clinic']['accrued'])->toEqual(2800);

    $this->getJson(SC_API.'/dashboard')->assertOk()->assertJsonPath('data.liquidatable_fees', 3000);
});

test('the doctor portal shows a doctor only the own surgeries and fees', function (): void {
    scSetUp($this);
    $clinic = scClinic($this);
    [, $invoice] = scInvoicedEpisode($this, $clinic);
    scPay($invoice, '10000.00');
    $this->postJson(SC_API.'/fees/reconcile')->assertOk();

    $doctor = treasuryActor($this, 'member');
    treasuryActAs($this, $this->actor);
    $this->putJson(SC_API.'/master/staff/'.$clinic['surgeon'], ['user_id' => (string) $doctor->id])->assertOk();
    $this->postJson(SC_API.'/fees/settle/'.$clinic['surgeon'])->assertCreated();

    treasuryActAs($this, $doctor);

    $portal = $this->getJson(SC_API.'/doctor-portal')->assertOk()->assertJsonPath('data.staff_member.name', 'Dr. Anna Keller')->json('data');
    expect($portal['fees'])->toMatchArray(['accrued' => 4800, 'collected' => 4800, 'pending_collection' => 0, 'liquidatable' => 0, 'settled' => 4800])
        ->and($portal['upcoming'])->toHaveCount(1)
        ->and($portal['past'])->toHaveCount(0)
        ->and($portal['settlements'])->toHaveCount(1)
        ->and($portal['splits'])->toHaveCount(1);

    // The doctor cannot read the portal of a colleague, nor the clinic management.
    $this->getJson(SC_API.'/doctor-portal?staff_member_id='.$clinic['anesth'])->assertForbidden();
    $this->getJson(SC_API.'/procedures')->assertForbidden();
    $this->postJson(SC_API.'/fees/settle/'.$clinic['surgeon'])->assertForbidden();
});

test('a member who is not linked to a doctor finds no portal', function (): void {
    scSetUp($this);
    scClinic($this);

    $member = treasuryActor($this, 'member');
    treasuryActAs($this, $member);

    $this->getJson(SC_API.'/doctor-portal')->assertNotFound();
});
