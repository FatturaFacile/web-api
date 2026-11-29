<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\NotaryVertical\Models\EscrowDeposit;
use Modules\NotaryVertical\Models\LedgerMovement;

require_once __DIR__.'/NotarySupport.php';

uses(RefreshDatabase::class);

test('the MUI is generated only after the stipulation and carries the liquidation of the taxes', function (): void {
    ntSetUp($this);
    $draft = ntDossier($this);
    $this->postJson(NT_API.'/dossiers/'.$draft->id.'/mui')->assertUnprocessable()->assertJsonPath('code', 'dossier_not_stipulated');

    $dossier = ntStipulated($this);

    // 250,000 x 2 % = 5,000.00 + mortgage 50.00 + cadastral 50.00 + stamp duty 230.00 + mortgage fee 35.00
    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/mui')
        ->assertCreated()
        ->assertJsonPath('data.status', 'generated')
        ->assertJsonPath('data.taxes.registration_tax', '5000.00')
        ->assertJsonPath('data.taxes.mortgage_tax', '50.00')
        ->assertJsonPath('data.taxes.cadastral_tax', '50.00')
        ->assertJsonPath('data.taxes.stamp_duty', '230.00')
        ->assertJsonPath('data.taxes.mortgage_fee', '35.00')
        ->assertJsonPath('data.taxes.total', '5365.00')
        ->assertJsonPath('data.has_xml', true);
});

test('the XML payload is well formed and carries the repertory, the parties and the taxes', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);

    $xml = $this->get(NT_API.'/mui/'.$muiId.'/xml')->assertOk()->assertHeader('Content-Type', 'application/xml; charset=UTF-8')->getContent();
    $document = simplexml_load_string((string) $xml);

    expect($document)->not->toBeFalse()
        ->and($document->getName())->toBe('AdempimentoUnico')
        ->and((string) $document->Header->DossierCode)->toBe((string) $dossier->dossier_code)
        ->and((string) $document->Deed->Repertory['number'])->toBe('1')
        ->and((string) $document->Taxes->RegistrationTax)->toBe('5000.00')
        ->and($document->Parties->Party)->toHaveCount(2)
        ->and((string) $document->Assets->Asset->Foglio)->toBe('12');
});

test('a Swiss deed is notified to the land registry with the cantonal fees and the capital gains tax', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this, [
        'jurisdiction' => 'CH', 'canton' => 'TI', 'property_scenario' => null, 'declared_value' => 850000,
        'acquisition_price' => 500000, 'investments' => 40000, 'holding_years' => 12,
    ]);

    // land registry 850.00 + transfer duty 12,750.00 + stamp emolument 100.00 + gain tax 76,260.00
    $response = $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/mui')
        ->assertCreated()
        ->assertJsonPath('data.currency', 'CHF')
        ->assertJsonPath('data.taxes.land_registry_fee', '850.00')
        ->assertJsonPath('data.taxes.transfer_duty', '12750.00')
        ->assertJsonPath('data.taxes.stamp_emolument', '100.00')
        ->assertJsonPath('data.taxes.real_estate_gain_tax', '76260.00')
        ->assertJsonPath('data.taxes.total', '89960.00');

    $xml = $this->get(NT_API.'/mui/'.$response->json('data.id').'/xml')->assertOk()->getContent();
    expect(simplexml_load_string((string) $xml)->getName())->toBe('GrundbuchNotification');
});

test('the submission travels from generated to transcribed and moves the dossier with it', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);

    $this->postJson(NT_API.'/mui/'.$muiId.'/register', ['registration_number' => 'REG-1', 'registration_date' => '2027-01-20'])
        ->assertUnprocessable()->assertJsonPath('code', 'invalid_mui_transition');

    $this->postJson(NT_API.'/mui/'.$muiId.'/transmit')->assertOk()->assertJsonPath('data.status', 'transmitted');
    $this->postJson(NT_API.'/mui/'.$muiId.'/register', ['registration_number' => 'REG-1', 'registration_date' => '2027-01-20'])
        ->assertOk()->assertJsonPath('data.status', 'registered')->assertJsonPath('data.registration_number', 'REG-1');
    $this->getJson(NT_API.'/dossiers/'.$dossier->id)->assertOk()->assertJsonPath('data.status', 'registered_mui');

    $this->postJson(NT_API.'/mui/'.$muiId.'/transcribe', ['transcription_note_number' => 'TR-1', 'transcription_date' => '2027-01-25', 'conservatoria' => 'Milano 1', 'clean' => true])
        ->assertOk()->assertJsonPath('data.status', 'transcribed_clean')->assertJsonPath('data.transcription_clean', true);
    $this->postJson(NT_API.'/mui/'.$muiId.'/voltura', ['reference' => 'VOLT-9'])->assertOk()->assertJsonPath('data.cadastral_transfer_reference', 'VOLT-9');
    $this->getJson(NT_API.'/dossiers/'.$dossier->id)->assertOk()->assertJsonPath('data.status', 'transcribed');
    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/mui')->assertUnprocessable()->assertJsonPath('code', 'mui_locked');
});

test('a rejected submission is generated again', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);
    $this->postJson(NT_API.'/mui/'.$muiId.'/transmit')->assertOk();

    $this->postJson(NT_API.'/mui/'.$muiId.'/reject', ['reason' => 'Cadastral data mismatch'])->assertOk()->assertJsonPath('data.status', 'rejected')->assertJsonPath('data.rejection_reason', 'Cadastral data mismatch');
    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/mui')->assertCreated()->assertJsonPath('data.id', $muiId)->assertJsonPath('data.status', 'generated');
});

test('the payment is split cent for cent between the dedicated and the ordinary account', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this);

    $this->postJson(NT_API.'/ledger/payments', [
        'dossier_id' => (string) $dossier->id, 'amount' => 10000, 'tax_advance' => 5365, 'price_escrow' => 4000, 'fees' => 600,
        'value_date' => '2027-01-18', 'escrow_beneficiary' => 'Marco Bianchi',
    ])->assertUnprocessable()->assertJsonPath('code', 'payment_split_mismatch');

    $this->postJson(NT_API.'/ledger/payments', [
        'dossier_id' => (string) $dossier->id, 'amount' => 10000, 'tax_advance' => 5365, 'price_escrow' => 4000, 'fees' => 635, 'value_date' => '2027-01-18',
    ])->assertUnprocessable()->assertJsonPath('code', 'escrow_beneficiary_required');

    ntPay($this, $dossier);

    $accounts = LedgerMovement::query()->get()->groupBy(fn (LedgerMovement $movement): string => $movement->bucket->value)->map(fn ($rows): array => [
        $rows->first()->account->value, (string) $rows->first()->amount,
    ]);
    expect($accounts->all())->toBe([
        'tax_advance' => ['dedicated_l147', '5365.00'],
        'price_escrow' => ['dedicated_l147', '4000.00'],
        'fees' => ['ordinary', '635.00'],
    ])->and(EscrowDeposit::query()->count())->toBe(1);
});

test('a Swiss payment goes to the Klientengeldkonto', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this, ['jurisdiction' => 'CH', 'canton' => 'GE', 'property_scenario' => null, 'declared_value' => 850000]);

    ntPay($this, $dossier);

    expect(LedgerMovement::query()->where('bucket', 'tax_advance')->firstOrFail()->account->value)->toBe('klientengeld');
});

test('the reconciliation shows the held balances per dossier and per client and quadrates to the cent', function (): void {
    ntSetUp($this);
    $client = ntClient($this, 'Immobiliare Aurora Srl');
    $dossier = ntStipulated($this, ['client_contact_id' => (string) $client->id]);
    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/mui')->assertCreated();
    ntPay($this, $dossier);

    $this->getJson(NT_API.'/ledger/reconciliation')
        ->assertOk()
        ->assertJsonPath('data.dossiers.0.tax_received', '5365.00')
        ->assertJsonPath('data.dossiers.0.tax_held', '5365.00')
        ->assertJsonPath('data.dossiers.0.mui_due', '5365.00')
        ->assertJsonPath('data.dossiers.0.mui_to_debit', '5365.00')
        ->assertJsonPath('data.dossiers.0.tax_shortfall', '0.00')
        ->assertJsonPath('data.dossiers.0.escrow_held', '4000.00')
        ->assertJsonPath('data.dossiers.0.held_total', '9365.00')
        ->assertJsonPath('data.clients.0.client_name', 'Immobiliare Aurora Srl')
        ->assertJsonPath('data.clients.0.held_total', '9365.00')
        // The 635.00 of fees went to the ordinary account: they are not held on the dedicated one.
        ->assertJsonPath('data.totals.dedicated_account_balance', '9365.00')
        ->assertJsonPath('data.totals.sum_of_dossiers', '9365.00')
        ->assertJsonPath('data.totals.difference', '0.00')
        ->assertJsonPath('data.totals.reconciled', true)
        ->assertJsonPath('data.totals.unreleased_escrows', 1);
});

test('a payment that does not cover the taxes of the liquidation shows the shortfall', function (): void {
    ntSetUp($this);
    [$dossier] = ntWithMui($this);
    ntPay($this, $dossier, ['amount' => 3000, 'tax_advance' => 3000, 'price_escrow' => 0, 'fees' => 0, 'escrow_beneficiary' => null]);

    $this->getJson(NT_API.'/ledger/reconciliation')->assertOk()->assertJsonPath('data.dossiers.0.tax_shortfall', '2365.00');
});

test('the MUI debit is matched against the tax advances and never exceeds them or the liquidation', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);
    ntPay($this, $dossier, ['amount' => 6000, 'tax_advance' => 6000, 'price_escrow' => 0, 'fees' => 0, 'escrow_beneficiary' => null]);
    $debit = ['dossier_id' => (string) $dossier->id, 'mui_submission_id' => $muiId, 'value_date' => '2027-01-20', 'bank_reference' => 'F24-1'];

    $this->postJson(NT_API.'/ledger/mui-debits', $debit + ['amount' => 5365.01])->assertUnprocessable()->assertJsonPath('code', 'mui_debit_exceeds_liquidation');
    $this->postJson(NT_API.'/ledger/mui-debits', $debit + ['amount' => 5365])->assertCreated()->assertJsonPath('data.movement_type', 'mui_debit')->assertJsonPath('data.direction', 'out');
    // 635.00 is still held, but the liquidation is already paid in full.
    $this->postJson(NT_API.'/ledger/mui-debits', $debit + ['amount' => 600])->assertUnprocessable()->assertJsonPath('code', 'mui_debit_exceeds_liquidation');
    $this->postJson(NT_API.'/ledger/mui-debits', $debit + ['amount' => 1000])->assertUnprocessable()->assertJsonPath('code', 'insufficient_tax_balance');

    $this->getJson(NT_API.'/ledger/reconciliation')->assertOk()->assertJsonPath('data.dossiers.0.tax_debited', '5365.00')->assertJsonPath('data.dossiers.0.tax_held', '635.00')->assertJsonPath('data.dossiers.0.mui_to_debit', '0.00');
});

test('the debit is refused when the advances held are not enough', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);
    ntPay($this, $dossier, ['amount' => 1000, 'tax_advance' => 1000, 'price_escrow' => 0, 'fees' => 0, 'escrow_beneficiary' => null]);

    $this->postJson(NT_API.'/ledger/mui-debits', ['dossier_id' => (string) $dossier->id, 'mui_submission_id' => $muiId, 'amount' => 2000, 'value_date' => '2027-01-20'])
        ->assertUnprocessable()->assertJsonPath('code', 'insufficient_tax_balance');
});

test('the price deposit cannot be released before the transcription is verified clean', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);
    ntPay($this, $dossier);
    $escrow = EscrowDeposit::query()->firstOrFail();
    $release = ['value_date' => '2027-02-01', 'bank_reference' => 'SEPA-1'];

    $this->postJson(NT_API.'/ledger/escrows/'.$escrow->id.'/release', $release)->assertUnprocessable()->assertJsonPath('code', 'escrow_release_blocked');

    ntRegister($this, $muiId);
    $this->postJson(NT_API.'/ledger/escrows/'.$escrow->id.'/release', $release)->assertUnprocessable()->assertJsonPath('code', 'escrow_release_blocked');

    // A transcription with prejudicial formalities keeps the deposit blocked.
    $this->postJson(NT_API.'/mui/'.$muiId.'/transcribe', ['transcription_note_number' => 'TR-1', 'transcription_date' => '2027-01-25', 'clean' => false])
        ->assertOk()->assertJsonPath('data.status', 'registered')->assertJsonPath('data.transcription_clean', false);
    $this->postJson(NT_API.'/ledger/escrows/'.$escrow->id.'/release', $release)->assertUnprocessable()->assertJsonPath('code', 'escrow_release_blocked');
    expect($escrow->refresh()->status->value)->toBe('held');
});

test('after a clean transcription the deposit is authorised and released once', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);
    ntPay($this, $dossier);
    $escrow = EscrowDeposit::query()->firstOrFail();

    ntRegister($this, $muiId, true);
    expect($escrow->refresh()->status->value)->toBe('release_authorized')
        ->and($escrow->clean_transcription_verified_at)->not->toBeNull();

    $this->postJson(NT_API.'/ledger/escrows/'.$escrow->id.'/release', ['value_date' => '2027-02-01', 'bank_reference' => 'SEPA-1'])
        ->assertOk()->assertJsonPath('data.status', 'released');
    $this->postJson(NT_API.'/ledger/escrows/'.$escrow->id.'/release', ['value_date' => '2027-02-01'])->assertUnprocessable()->assertJsonPath('code', 'escrow_already_released');

    $this->getJson(NT_API.'/ledger/reconciliation')->assertOk()->assertJsonPath('data.dossiers.0.escrow_held', '0.00')->assertJsonPath('data.dossiers.0.escrow_released', '4000.00')->assertJsonPath('data.totals.unreleased_escrows', 0);
    expect(LedgerMovement::query()->where('movement_type', 'escrow_release')->firstOrFail()->counterparty)->toBe('Marco Bianchi');
});

test('a deposit paid after the clean transcription is authorised at once', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);
    ntRegister($this, $muiId, true);

    ntPay($this, $dossier);

    expect(EscrowDeposit::query()->firstOrFail()->status->value)->toBe('release_authorized');
});

test('the dossier cannot be archived while a price deposit is still held', function (): void {
    ntSetUp($this);
    [$dossier, $muiId] = ntWithMui($this);
    ntPay($this, $dossier);
    ntRegister($this, $muiId, true);

    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/transition', ['status' => 'archived'])->assertUnprocessable()->assertJsonPath('code', 'escrow_still_held');

    $escrow = EscrowDeposit::query()->firstOrFail();
    $this->postJson(NT_API.'/ledger/escrows/'.$escrow->id.'/release', ['value_date' => '2027-02-01'])->assertOk();
    $this->postJson(NT_API.'/dossiers/'.$dossier->id.'/transition', ['status' => 'archived'])->assertOk()->assertJsonPath('data.status', 'archived');
});

test('the interest accrued is remitted to the State up to what is held', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this);
    ntPay($this, $dossier);
    $interest = ['dossier_id' => (string) $dossier->id, 'value_date' => '2027-02-28'];

    $this->postJson(NT_API.'/ledger/interest', $interest + ['amount' => 12.34])->assertCreated()->assertJsonPath('data.bucket', 'interest');
    $this->postJson(NT_API.'/ledger/interest/remit', $interest + ['amount' => 20])->assertUnprocessable()->assertJsonPath('code', 'insufficient_interest_balance');
    $this->postJson(NT_API.'/ledger/interest/remit', $interest + ['amount' => 12.34, 'bank_reference' => 'FONDO-1'])->assertCreated()->assertJsonPath('data.counterparty', 'FONDO_PMI');

    $this->getJson(NT_API.'/ledger/reconciliation')->assertOk()->assertJsonPath('data.dossiers.0.interest_accrued', '12.34')->assertJsonPath('data.dossiers.0.interest_remitted', '12.34')->assertJsonPath('data.dossiers.0.interest_held', '0.00');
});

test('the movements and the escrows are listed', function (): void {
    ntSetUp($this);
    $dossier = ntStipulated($this);
    ntPay($this, $dossier);

    $this->getJson(NT_API.'/ledger/movements?bucket=tax_advance')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(NT_API.'/ledger/movements?dossier_id='.$dossier->id)->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(NT_API.'/ledger/escrows?status=held')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.beneficiary', 'Marco Bianchi');
    $this->getJson(NT_API.'/ledger/escrows?status=released')->assertOk()->assertJsonCount(0, 'data');
});
