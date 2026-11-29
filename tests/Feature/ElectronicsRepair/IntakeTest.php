<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Crypt;
use Modules\ElectronicsRepair\Models\DiagnosticChecklist;
use Modules\ElectronicsRepair\Models\RepairTicket;

require_once __DIR__.'/ElectronicsRepairSupport.php';

uses(RefreshDatabase::class);

test('the express intake opens a ticket with the encrypted credentials, the checklist and the labels', function (): void {
    erSetUp($this);

    $response = $this->postJson(ER_API.'/tickets', erIntakePayload(['promised_minutes' => 45]))
        ->assertCreated()
        ->assertJsonPath('data.ticket.status', 'intake')
        ->assertJsonPath('data.ticket.ticket_number', 'RP-2028-000001')
        ->assertJsonPath('data.ticket.credentials_held', true)
        ->assertJsonPath('data.ticket.imei_valid', true)
        ->assertJsonPath('data.ticket.esd_tray_number', '1')
        ->assertJsonPath('data.ticket.promised_minutes', 45)
        ->assertJsonPath('data.labels.esd_tray.tray', '1')
        ->assertJsonPath('data.labels.receipt.auto_wipe', true);

    expect((string) $response->json('data.labels.receipt.qr_url'))->toContain('/repair/track/');
    expect($response->getContent())->not->toContain('ephemeral')->not->toContain('4821');

    $ticket = RepairTicket::query()->firstOrFail();
    expect($ticket->ephemeral_encrypted_passcode)->not->toBe('4821')
        ->and(Crypt::decryptString((string) $ticket->ephemeral_encrypted_passcode))->toBe('4821')
        ->and(json_decode(Crypt::decryptString((string) $ticket->ephemeral_encrypted_pattern), true))->toBe([0, 3, 6, 7])
        ->and($ticket->estimated_completion_at?->toDateTimeString())->toBe('2028-02-01 09:45:00')
        ->and($ticket->toArray())->not->toHaveKeys(['ephemeral_encrypted_passcode', 'ephemeral_encrypted_pattern', 'customer_signature_data']);
    expect(DiagnosticChecklist::query()->where('ticket_id', $ticket->id)->where('phase', 'intake')->firstOrFail()->results)->toHaveCount(20);
});

test('the TAC of the IMEI fills the brand and the model', function (): void {
    erSetUp($this);

    $this->postJson(ER_API.'/tickets', erIntakePayload(['imei_or_serial' => erImei('35332510')]))
        ->assertCreated()
        ->assertJsonPath('data.ticket.device_brand', 'Apple')
        ->assertJsonPath('data.ticket.device_model', 'iPhone 13');
});

test('an IMEI that fails the Luhn check is refused and a plain serial number is accepted', function (): void {
    erSetUp($this);
    $imei = erImei();
    $wrong = substr($imei, 0, 14).(((int) substr($imei, 14) + 1) % 10);

    $this->postJson(ER_API.'/tickets', erIntakePayload(['imei_or_serial' => $wrong]))
        ->assertUnprocessable()
        ->assertJsonPath('code', 'invalid_imei');
    expect(RepairTicket::query()->count())->toBe(0);

    $this->postJson(ER_API.'/tickets', erIntakePayload(['imei_or_serial' => 'c02xk1abc', 'device_type' => 'LAPTOP']))
        ->assertCreated()
        ->assertJsonPath('data.ticket.imei_or_serial', 'C02XK1ABC')
        ->assertJsonPath('data.ticket.imei_valid', false);
});

test('a liquid damage needs the no-warranty waiver and the signature is required', function (): void {
    erSetUp($this);

    $this->postJson(ER_API.'/tickets', erIntakePayload(['damage_type' => 'LIQUID']))->assertUnprocessable()->assertJsonPath('code', 'liquid_waiver_required');
    $this->postJson(ER_API.'/tickets', erIntakePayload(['damage_type' => 'LIQUID', 'liquid_damage_no_warranty' => true]))
        ->assertCreated()
        ->assertJsonPath('data.ticket.liquid_damage_no_warranty', true);

    $payload = erIntakePayload();
    unset($payload['signature_image']);
    $this->postJson(ER_API.'/tickets', $payload)->assertUnprocessable()->assertJsonValidationErrors(['signature_image']);
});

test('the 20 point checklist is complete at intake unless the device is untestable', function (): void {
    erSetUp($this);
    $partial = array_slice(erChecklist(), 0, 12, true);

    $this->postJson(ER_API.'/tickets', erIntakePayload(['checklist' => $partial]))
        ->assertUnprocessable()
        ->assertJsonPath('code', 'intake_checklist_incomplete')
        ->assertJsonPath('context.missing', 8);

    $this->postJson(ER_API.'/tickets', erIntakePayload(['checklist' => $partial, 'untestable_on_intake_blank_screen' => true]))
        ->assertCreated()
        ->assertJsonPath('data.ticket.untestable_on_intake_blank_screen', true);
    expect(DiagnosticChecklist::query()->firstOrFail()->bypassed)->toBeTrue();
});

test('an unlock pattern that jumps over a dot or is too short is refused', function (): void {
    erSetUp($this);

    $this->postJson(ER_API.'/tickets', erIntakePayload(['pattern' => [0, 2, 5, 8]]))->assertUnprocessable()->assertJsonPath('code', 'invalid_pattern');
    $this->postJson(ER_API.'/tickets', erIntakePayload(['pattern' => [0, 1, 2]]))->assertUnprocessable()->assertJsonPath('code', 'invalid_pattern');
    $this->postJson(ER_API.'/tickets', erIntakePayload(['pattern' => null, 'passcode' => null]))
        ->assertCreated()
        ->assertJsonPath('data.ticket.credentials_held', false);
});

test('the ESD trays are handed out in order and a tray in use is refused', function (): void {
    erSetUp($this);

    erTicket($this);
    $second = $this->postJson(ER_API.'/tickets', erIntakePayload())->assertCreated()->json('data.ticket.esd_tray_number');
    expect($second)->toBe('2');

    $this->postJson(ER_API.'/tickets', erIntakePayload(['esd_tray_number' => '2']))->assertUnprocessable()->assertJsonPath('code', 'esd_tray_in_use');
    $this->postJson(ER_API.'/tickets', erIntakePayload(['esd_tray_number' => 'B7']))->assertCreated()->assertJsonPath('data.ticket.esd_tray_number', 'B7');
});

test('a loaner is lent at intake and cannot be lent twice', function (): void {
    erSetUp($this);
    $loanerId = (string) $this->postJson(ER_API.'/loaners', ['label' => 'Pixel 6 loaner', 'imei_or_serial' => 'LOAN-001', 'condition' => 'GOOD', 'deposit_amount' => 50])
        ->assertCreated()->assertJsonPath('data.available', true)->json('data.id');

    $this->postJson(ER_API.'/tickets', erIntakePayload(['loaner_device_id' => $loanerId]))
        ->assertCreated()
        ->assertJsonPath('data.ticket.loaner_device_id', $loanerId)
        ->assertJsonPath('data.ticket.loaner_label', 'Pixel 6 loaner');

    $this->postJson(ER_API.'/tickets', erIntakePayload(['loaner_device_id' => $loanerId]))->assertUnprocessable()->assertJsonPath('code', 'loaner_unavailable');
    $this->deleteJson(ER_API.'/loaners/'.$loanerId)->assertUnprocessable()->assertJsonPath('code', 'loaner_on_loan');
    $this->getJson(ER_API.'/loaners')->assertOk()->assertJsonPath('data.0.available', false);
});

test('the IMEI lookup resolves the model and lists the part quality tiers with the live stock', function (): void {
    erSetUp($this);
    erVariant($this);
    erVariant($this, ['sku' => 'OEM-IP13', 'barcode' => '111', 'quality_tier' => 'OEM_ServicePack', 'retail_price' => 149, 'stock_quantity' => 0]);

    $this->getJson(ER_API.'/lookup?imei='.erImei('35332510'))
        ->assertOk()
        ->assertJsonPath('data.valid', true)
        ->assertJsonPath('data.tac', '35332510')
        ->assertJsonPath('data.brand', 'Apple')
        ->assertJsonPath('data.model', 'iPhone 13')
        ->assertJsonCount(2, 'data.tiers')
        ->assertJsonPath('data.tiers.0.quality_tier', 'OEM_ServicePack')
        ->assertJsonPath('data.tiers.0.stock_quantity', 0)
        ->assertJsonPath('data.tiers.1.quality_tier', 'SoftOLED')
        ->assertJsonPath('data.tiers.1.stock_quantity', 3);

    $this->getJson(ER_API.'/lookup?imei=490154203237519')->assertOk()->assertJsonPath('data.valid', false)->assertJsonPath('data.model', null);
});

test('a shop code wins over the shared TAC catalogue and stays inside the company', function (): void {
    erSetUp($this);

    $this->postJson(ER_API.'/tacs', ['tac' => '35332510', 'brand' => 'Apple', 'model' => 'iPhone 13 (shop)', 'device_type' => 'SMARTPHONE'])->assertCreated();
    $this->postJson(ER_API.'/tacs', ['tac' => '35332510', 'brand' => 'X', 'model' => 'Y'])->assertUnprocessable()->assertJsonValidationErrors(['tac']);
    $this->getJson(ER_API.'/lookup?imei='.erImei('35332510'))->assertJsonPath('data.model', 'iPhone 13 (shop)');

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);
    $this->getJson(ER_API.'/lookup?imei='.erImei('35332510'))->assertJsonPath('data.model', 'iPhone 13');
});

test('a ticket of another company is not found and a read-only member cannot open one', function (): void {
    erSetUp($this);
    $ticket = erTicket($this);

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);
    $this->getJson(ER_API.'/tickets/'.$ticket->id)->assertNotFound();
    $this->getJson(ER_API.'/tickets')->assertOk()->assertJsonCount(0, 'data');

    treasuryActAs($this, treasuryActor($this, 'accountant_readonly'), $this->tenant);
    $this->postJson(ER_API.'/tickets', erIntakePayload())->assertForbidden();
    $this->getJson(ER_API.'/tickets/'.$ticket->id)->assertOk()->assertJsonPath('data.ticket_number', 'RP-2028-000001');
});

test('the ticket numbers count up inside the year', function (): void {
    erSetUp($this);

    erTicket($this);
    erTicket($this);

    expect(RepairTicket::query()->orderBy('ticket_number')->pluck('ticket_number')->all())->toBe(['RP-2028-000001', 'RP-2028-000002']);
});
