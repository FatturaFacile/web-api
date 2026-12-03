<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;

require_once __DIR__.'/DebtSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dlSetUp($this);
});

test('a lease gets its implicit rate, contract days and the 48 installments with the exact-day maxicanone quota', function (): void {
    $response = $this->postJson(DL_API.'/leasing', dlLeasePayload($this))->assertCreated()
        ->assertJsonPath('data.implicit_interest_rate_tir', '5.647721')
        ->assertJsonPath('data.total_contract_days', 1461)
        ->assertJsonPath('data.end_date', '2030-06-30')
        ->assertJsonPath('data.status', 'active');
    $id = (string) $response->json('data.id');

    $schedule = $this->getJson(DL_API.'/leasing/'.$id.'/schedule')->assertOk()->assertJsonCount(48, 'data');
    $quota = '0.00';
    foreach ($schedule->json('data') as $row) {
        $quota = bcadd($quota, $row['maxicanone_deferral_quota'], 2);
    }

    expect($schedule->json('data.0.opening_principal'))->toBe('90000.00')
        ->and($schedule->json('data.0.interest_share'))->toBe('412.99')
        ->and($schedule->json('data.0.total_installment_amount'))->toBe('2000.00')
        ->and($schedule->json('data.47.total_installment_amount'))->toBe('7000.00')
        ->and($schedule->json('data.47.closing_principal'))->toBe('0.00')
        ->and($quota)->toBe('10000.00');
});

test('the lease payload is validated', function (): void {
    $this->postJson(DL_API.'/leasing', dlLeasePayload($this, ['initial_down_payment_maxicanone' => '100000.00']))->assertStatus(422)->assertJsonValidationErrors(['initial_down_payment_maxicanone']);
    $this->postJson(DL_API.'/leasing', dlLeasePayload($this, ['accounting_method' => 'other']))->assertStatus(422)->assertJsonValidationErrors(['accounting_method']);

    $this->postJson(DL_API.'/leasing', dlLeasePayload($this))->assertCreated();
    $this->postJson(DL_API.'/leasing', dlLeasePayload($this))->assertStatus(422)->assertJsonValidationErrors(['contract_number']);
});

test('the maxicanone risconto attivo is shown by fiscal year on the exact days', function (): void {
    $id = dlCreateLease($this);

    $response = $this->getJson(DL_API.'/leasing/'.$id.'/maxicanone')->assertOk()->assertJsonPath('data.applicable', true)->assertJsonCount(5, 'data.rows');

    expect(array_column($response->json('data.rows'), 'days'))->toBe([184, 365, 366, 365, 181])
        ->and(array_column($response->json('data.rows'), 'competence_amount'))->toBe(['1259.41', '2498.29', '2505.13', '2498.29', '1238.88'])
        ->and($response->json('data.rows.0.deferred_asset_end_of_year'))->toBe('8740.59')
        ->and($response->json('data.rows.0.posted'))->toBeFalse();
});

test('an OIC 12 installment is a rental cost against the bank', function (): void {
    $id = dlCreateLease($this);

    $row = $this->postJson(DL_API.'/leasing/'.$id.'/installments/post')->assertOk()->assertJsonPath('data.installment.installment_number', 1);

    expect(treasuryPostings('leasing_installment', (string) $row->json('data.installment.id')))->toBe([
        ['6320', '2000.00', '0.00'],
        ['1001', '0.00', '2000.00'],
    ]);
});

test('the yearly maxicanone deferral is booked once, in order, and moves the risconto attivo', function (): void {
    $id = dlCreateLease($this);

    $this->postJson(DL_API.'/leasing/'.$id.'/installments/post', ['post_installment' => false, 'post_maxicanone_deferral' => true, 'fiscal_year' => 2028])
        ->assertStatus(422)->assertJsonPath('code', 'maxicanone_previous_year_missing');
    $this->postJson(DL_API.'/leasing/'.$id.'/installments/post', ['post_installment' => false, 'post_maxicanone_deferral' => true, 'fiscal_year' => 2035])
        ->assertStatus(422)->assertJsonPath('code', 'fiscal_year_outside_contract');

    $response = $this->postJson(DL_API.'/leasing/'.$id.'/installments/post', ['post_installment' => false, 'post_maxicanone_deferral' => true, 'fiscal_year' => 2026])->assertOk()
        ->assertJsonPath('data.installment', null)
        ->assertJsonPath('data.maxicanone.fiscal_year', 2026)
        ->assertJsonPath('data.maxicanone.movement_amount', '8740.59');

    expect(treasuryPostings('leasing_maxicanone', $id.':2026'))->toBe([
        ['1850', '8740.59', '0.00'],
        ['6320', '0.00', '8740.59'],
    ]);

    $this->postJson(DL_API.'/leasing/'.$id.'/installments/post', ['post_installment' => false, 'post_maxicanone_deferral' => true, 'fiscal_year' => 2026])
        ->assertStatus(422)->assertJsonPath('code', 'maxicanone_already_posted');

    // The next year has no open fiscal period in this company.
    $this->postJson(DL_API.'/leasing/'.$id.'/installments/post', ['post_installment' => false, 'post_maxicanone_deferral' => true, 'fiscal_year' => 2027])
        ->assertStatus(422)->assertJsonPath('code', 'fiscal_period');

    $this->getJson(DL_API.'/leasing/'.$id.'/maxicanone')->assertJsonPath('data.rows.0.posted', true)->assertJsonPath('data.rows.1.posted', false);
    expect($response->json('data.maxicanone.journal_entry_id'))->not->toBeNull();
});

test('the maxicanone deferral is refused for a lease booked with the patrimonial IFRS 16 / FER 13 method', function (): void {
    $id = dlCreateLease($this, ['contract_number' => 'LSG-FER', 'accounting_method' => 'patrimonial_ifrs16_swiss_gaap']);

    $this->postJson(DL_API.'/leasing/'.$id.'/installments/post', ['post_installment' => false, 'post_maxicanone_deferral' => true, 'fiscal_year' => 2026])
        ->assertStatus(422)->assertJsonPath('code', 'maxicanone_not_applicable');
    $this->getJson(DL_API.'/leasing/'.$id.'/maxicanone')->assertJsonPath('data.applicable', false);
});

test('an IFRS 16 / FER 13 installment reduces the lease liability and books the financial interest', function (): void {
    $id = dlCreateLease($this, ['contract_number' => 'LSG-FER', 'accounting_method' => 'patrimonial_ifrs16_swiss_gaap', 'start_date' => '2026-02-01']);

    $row = $this->postJson(DL_API.'/leasing/'.$id.'/installments/post')->assertOk();

    expect(treasuryPostings('leasing_installment', (string) $row->json('data.installment.id')))->toBe([
        ['2470', '1587.01', '0.00'],
        ['6850', '412.99', '0.00'],
        ['1001', '0.00', '2000.00'],
    ]);
});

test('once an installment is posted the financial terms and the plan are frozen', function (): void {
    $id = dlCreateLease($this);
    $this->postJson(DL_API.'/leasing/'.$id.'/installments/post')->assertOk();

    $this->putJson(DL_API.'/leasing/'.$id, ['asset_value' => '120000.00'])->assertStatus(422)->assertJsonPath('code', 'schedule_locked');
    $this->postJson(DL_API.'/leasing/'.$id.'/schedule/generate')->assertStatus(422)->assertJsonPath('code', 'schedule_locked');
    $this->deleteJson(DL_API.'/leasing/'.$id)->assertStatus(422)->assertJsonPath('code', 'schedule_locked');
    $this->putJson(DL_API.'/leasing/'.$id, ['description' => 'Leasing macchinario CNC'])->assertOk()->assertJsonPath('data.description', 'Leasing macchinario CNC');
});

test('a lease without postings can be changed (the plan is rebuilt), closed and deleted', function (): void {
    $id = dlCreateLease($this);

    $this->putJson(DL_API.'/leasing/'.$id, ['monthly_installments_count' => 36, 'periodic_installment_amount' => '2600.00'])->assertOk()
        ->assertJsonPath('data.end_date', '2029-06-30')->assertJsonPath('data.total_contract_days', 1096);
    $this->getJson(DL_API.'/leasing/'.$id.'/schedule')->assertJsonCount(36, 'data');

    $this->postJson(DL_API.'/leasing/'.$id.'/close', ['status' => 'terminated'])->assertOk()->assertJsonPath('data.status', 'terminated');
    $this->postJson(DL_API.'/leasing/'.$id.'/close', ['status' => 'active'])->assertStatus(422);
    $this->postJson(DL_API.'/leasing/'.$id.'/installments/post')->assertStatus(422)->assertJsonPath('code', 'lease_not_active');

    $this->deleteJson(DL_API.'/leasing/'.$id)->assertOk();
    expect(AmortizationInstallment::query()->where('owner_id', $id)->count())->toBe(0);
});

test('the Nota Integrativa table (art. 2427 n. 22 c.c.) compares the patrimonial and the financial method', function (): void {
    $id = dlCreateLease($this);
    dlCreateLease($this, ['contract_number' => 'LSG-FER', 'accounting_method' => 'patrimonial_ifrs16_swiss_gaap']);

    $one = $this->getJson(DL_API.'/leasing/'.$id.'/nota-integrativa')->assertOk()->assertJsonCount(5, 'data.contracts.0.rows');
    expect($one->json('data.contracts.0.rows.0'))->toMatchArray([
        'fiscal_year' => 2026, 'net_book_value' => '87405.89', 'implicit_liability' => '82368.06', 'financial_charges' => '2368.06',
        'pre_tax_result_delta' => '-3702.76', 'equity_effect_gross' => '-3702.76', 'tax_effect' => '-888.66', 'equity_effect_net' => '-2814.10',
    ]);

    // Every OIC 12 lease of the company, one fiscal year; the FER 13 lease is on the balance sheet and is not part of the note.
    $all = $this->getJson(DL_API.'/nota-integrativa?fiscal_year=2026')->assertOk()->assertJsonCount(1, 'data.contracts')->assertJsonCount(1, 'data.totals');
    expect($all->json('data.totals.0.equity_effect_net'))->toBe('-2814.10');

    $fer = (string) $this->getJson(DL_API.'/leasing?accounting_method=patrimonial_ifrs16_swiss_gaap')->json('data.0.id');
    $this->getJson(DL_API.'/leasing/'.$fer.'/nota-integrativa')->assertNotFound()->assertJsonPath('code', 'lease_not_oic12');
});

test('a lease of another company is not reachable', function (): void {
    $id = dlCreateLease($this);

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(DL_API.'/leasing/'.$id)->assertNotFound();
    $this->getJson(DL_API.'/leasing')->assertOk()->assertJsonCount(0, 'data');
});
