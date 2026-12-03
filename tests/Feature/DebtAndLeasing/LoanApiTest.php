<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;

require_once __DIR__.'/DebtSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dlSetUp($this);
});

test('a loan is created with its French amortization plan, TAEG and the dictionary lists the rules', function (): void {
    $response = $this->postJson(DL_API.'/loans', dlLoanPayload($this))->assertCreated()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->assertJsonPath('data.principal_amount', '120000.00')
        ->assertJsonPath('data.residual_principal', '120000.00')
        ->assertJsonPath('data.maturity_date', '2027-01-01')
        ->assertJsonPath('data.taeg_isc_percent', '7.164683');
    $id = (string) $response->json('data.id');

    $schedule = $this->getJson(DL_API.'/loans/'.$id.'/schedule')->assertOk()->assertJsonCount(12, 'data');
    expect($schedule->json('data.0.total_installment_amount'))->toBe('10327.97')
        ->and($schedule->json('data.0.principal_share'))->toBe('9727.97')
        ->and($schedule->json('data.0.interest_share'))->toBe('600.00')
        ->and($schedule->json('data.0.payment_status'))->toBe('scheduled')
        ->and($schedule->json('data.11.closing_principal'))->toBe('0.00');

    $this->getJson(DL_API.'/dictionary')->assertOk()
        ->assertJsonPath('data.rules.second_rank_max_amortization_months', 180)
        ->assertJsonPath('data.loan_types.3', 'swiss_saron_mortgage');
});

test('the legal rules of the jurisdiction refuse a second rank mortgage amortized over more than 15 years', function (): void {
    $payload = dlLoanPayload($this, [
        'code' => 'HYP-001', 'loan_type' => 'swiss_saron_mortgage', 'mortgage_rank' => 'second_rank', 'currency' => 'CHF',
        'interest_type' => 'floating_saron_compound', 'amortization_method' => 'swiss_direct_indirect', 'amortizing_amount' => '60000.00',
        'amortization_months' => 240, 'duration_months' => 240, 'installment_frequency' => 'quarterly', 'base_rate_percent' => '0.5',
    ]);

    $this->postJson(DL_API.'/loans', $payload)->assertStatus(422)->assertJsonPath('code', 'loan_rules_violated')
        ->assertJsonPath('context.violations.0', 'second_rank_amortization_exceeds_15_years');

    expect(FinancialLoanOrMortgage::query()->count())->toBe(0);

    $this->postJson(DL_API.'/loans', array_merge($payload, ['amortization_months' => 120]))->assertCreated()->assertJsonPath('data.jurisdiction', 'CH');
});

test('the code is unique per company and the payload is validated', function (): void {
    $this->postJson(DL_API.'/loans', dlLoanPayload($this))->assertCreated();

    $this->postJson(DL_API.'/loans', dlLoanPayload($this))->assertStatus(422)->assertJsonValidationErrors(['code']);
    $this->postJson(DL_API.'/loans', dlLoanPayload($this, ['code' => 'MUT-002', 'first_installment_date' => '2025-12-01']))->assertStatus(422)->assertJsonValidationErrors(['first_installment_date']);
    $this->postJson(DL_API.'/loans', ['code' => 'X'])->assertStatus(422);
});

test('posting an installment splits principal and interest in the Prima Nota and keeps the order', function (): void {
    $id = dlCreateLoan($this);

    $this->postJson(DL_API.'/loans/'.$id.'/installments/post', ['installment_number' => 2])->assertStatus(422)->assertJsonPath('code', 'previous_installments_unposted');

    $row = $this->postJson(DL_API.'/loans/'.$id.'/installments/post')->assertOk()
        ->assertJsonPath('data.payment_status', 'posted_to_ledger')
        ->assertJsonPath('data.installment_number', 1);
    $rowId = (string) $row->json('data.id');

    expect(treasuryPostings('loan_installment', $rowId))->toBe([
        ['2310', '9727.97', '0.00'],
        ['6800', '600.00', '0.00'],
        ['1001', '0.00', '10327.97'],
    ]);

    $this->getJson(DL_API.'/loans/'.$id)->assertOk()->assertJsonPath('data.residual_principal', '110272.03');
    $this->postJson(DL_API.'/loans/'.$id.'/installments/post', ['installment_number' => 1])->assertStatus(422)->assertJsonPath('code', 'installment_already_posted');

    $this->postJson(DL_API.'/loans/'.$id.'/installments/1/pay', ['paid_at' => '2026-02-02'])->assertOk()
        ->assertJsonPath('data.payment_status', 'paid')->assertJsonPath('data.paid_at', '2026-02-02');
    $this->postJson(DL_API.'/loans/'.$id.'/installments/2/pay')->assertStatus(422)->assertJsonPath('code', 'installment_not_posted');
});

test('the terms of a loan are frozen once an installment is posted but the contract data stays editable', function (): void {
    $id = dlCreateLoan($this);
    $this->postJson(DL_API.'/loans/'.$id.'/installments/post')->assertOk();

    $this->putJson(DL_API.'/loans/'.$id, ['principal_amount' => '130000.00'])->assertStatus(422)->assertJsonPath('code', 'loan_terms_locked');
    $this->putJson(DL_API.'/loans/'.$id, ['description' => 'Mutuo sede centrale'])->assertOk()->assertJsonPath('data.description', 'Mutuo sede centrale');
});

test('only a draft loan can be deleted and a draft is changed with a new plan', function (): void {
    $draft = dlCreateLoan($this, ['code' => 'MUT-D'], false);
    $this->putJson(DL_API.'/loans/'.$draft, ['duration_months' => 24])->assertOk()->assertJsonPath('data.maturity_date', '2028-01-01');
    $this->getJson(DL_API.'/loans/'.$draft.'/schedule')->assertJsonCount(24, 'data');
    $this->deleteJson(DL_API.'/loans/'.$draft)->assertOk();
    $this->getJson(DL_API.'/loans/'.$draft)->assertNotFound();

    $active = dlCreateLoan($this, ['code' => 'MUT-A']);
    $this->deleteJson(DL_API.'/loans/'.$active)->assertStatus(422)->assertJsonPath('code', 'loan_not_draft');
    $this->postJson(DL_API.'/loans/'.$active.'/activate')->assertStatus(422)->assertJsonPath('code', 'loan_not_draft');
});

test('a floating loan follows the fixings: new fixings recalculate only the future installments', function (): void {
    $id = dlCreateLoan($this, ['code' => 'MUT-FL', 'interest_type' => 'floating_euribor_3m', 'base_rate_percent' => '2.00', 'spread_bps' => '100', 'day_count_convention' => 'act_360']);

    // Without fixings the manual index (2.00 %) plus the 100 bps spread applies.
    $this->getJson(DL_API.'/loans/'.$id.'/schedule')->assertJsonPath('data.0.applied_annual_rate_percent', '3.000000')->assertJsonPath('data.5.applied_annual_rate_percent', '3.000000');

    $this->postJson(DL_API.'/loans/'.$id.'/installments/post')->assertOk();

    $this->postJson(DL_API.'/reference-rates', ['rates' => [
        ['benchmark' => 'euribor_3m', 'fixing_date' => '2026-01-01', 'rate_percent' => '2.50'],
        ['benchmark' => 'euribor_3m', 'fixing_date' => '2026-04-01', 'rate_percent' => '4.00'],
    ]])->assertOk()->assertJsonPath('data.saved', 2)->assertJsonPath('data.recalculated_loans', 1);

    $schedule = $this->getJson(DL_API.'/loans/'.$id.'/schedule')->assertOk();
    expect($schedule->json('data.0.payment_status'))->toBe('posted_to_ledger')
        ->and($schedule->json('data.0.applied_annual_rate_percent'))->toBe('3.000000')
        ->and($schedule->json('data.1.applied_annual_rate_percent'))->toBe('3.500000')
        ->and($schedule->json('data.2.applied_annual_rate_percent'))->toBe('3.500000')
        ->and($schedule->json('data.3.applied_annual_rate_percent'))->toBe('5.000000')
        ->and($schedule->json('data.1.is_recalculated'))->toBeTrue()
        ->and($schedule->json('data.11.closing_principal'))->toBe('0.00');
});

test('a SARON mortgage compounds the daily fixings with the spread and the floor', function (): void {
    $rates = [];
    for ($day = new DateTimeImmutable('2025-12-01'); $day <= new DateTimeImmutable('2026-07-31'); $day = $day->modify('+1 day')) {
        if ((int) $day->format('N') < 6) {
            $rates[] = ['benchmark' => 'saron', 'fixing_date' => $day->format('Y-m-d'), 'rate_percent' => '1.00'];
        }
    }
    foreach (array_chunk($rates, 200) as $chunk) {
        $this->postJson(DL_API.'/reference-rates', ['rates' => $chunk])->assertOk();
    }

    $id = dlCreateLoan($this, [
        'code' => 'HYP-S', 'loan_type' => 'swiss_saron_mortgage', 'mortgage_rank' => 'first_rank', 'currency' => 'CHF',
        'interest_type' => 'floating_saron_compound', 'base_rate_percent' => '0.5', 'spread_bps' => '95', 'floor_rate_percent' => '0',
        'saron_lookback_days' => 5, 'amortization_method' => 'swiss_direct_indirect', 'day_count_convention' => 'act_360', 'duration_months' => 12,
    ]);

    $first = $this->getJson(DL_API.'/loans/'.$id.'/schedule')->assertOk()->json('data.0');

    // Compounded SARON over February is about 1.000365 %, plus 0.95 %.
    expect($first['applied_annual_rate_percent'])->toStartWith('1.95')
        ->and($first['principal_share'])->toBe('0.00');
});

test('the simulator shows the early payoff and a renegotiation without changing anything', function (): void {
    $id = dlCreateLoan($this);
    foreach ([1, 2, 3] as $number) {
        $this->postJson(DL_API.'/loans/'.$id.'/installments/post', ['installment_number' => $number])->assertOk();
    }

    $response = $this->postJson(DL_API.'/loans/'.$id.'/simulate', ['target_date' => '2026-04-01', 'new_rate_percent' => '3.00', 'renegotiation_cost' => '200.00'])->assertOk();

    expect($response->json('data.early_settlement'))->toMatchArray([
        'last_paid_installment' => 3, 'remaining_installments' => 9, 'residual_principal' => '90669.93',
        'accrued_interest' => '0.00', 'penalty_amount' => '906.70', 'total_payoff' => '91576.63',
    ])
        ->and($response->json('data.renegotiation.current.next_installment'))->toBe('10327.97')
        ->and($response->json('data.renegotiation.renegotiated.next_installment'))->toBe('10200.79')
        ->and($response->json('data.renegotiation.interest_delta'))->toBe('-1144.69')
        ->and($response->json('data.renegotiation.renegotiation_cost'))->toBe('200.00')
        ->and($response->json('data.renegotiation.break_even_installments'))->toBe(2);

    $this->getJson(DL_API.'/loans/'.$id)->assertJsonPath('data.status', 'active')->assertJsonPath('data.residual_principal', '90669.93');

    // A rate shift of +100 bps is turned into the new rate of the next installment.
    $shift = $this->postJson(DL_API.'/loans/'.$id.'/simulate', ['target_date' => '2026-04-01', 'rate_shift_bps' => '100'])->assertOk();
    expect($shift->json('data.renegotiation.new_rate_percent'))->toBe('7.000000');
});

test('an early settlement is confirmed against the Prima Nota and closes the plan', function (): void {
    $id = dlCreateLoan($this);
    foreach ([1, 2, 3] as $number) {
        $this->postJson(DL_API.'/loans/'.$id.'/installments/post', ['installment_number' => $number])->assertOk();
    }

    $this->postJson(DL_API.'/loans/'.$id.'/early-settlement', ['target_date' => '2026-05-01'])->assertStatus(422)->assertJsonPath('code', 'unposted_installments_before_date');

    $this->postJson(DL_API.'/loans/'.$id.'/early-settlement', ['target_date' => '2026-04-01'])->assertOk()
        ->assertJsonPath('data.loan.status', 'early_settled')
        ->assertJsonPath('data.loan.residual_principal', '0.00')
        ->assertJsonPath('data.payoff.total_payoff', '91576.63');

    expect(treasuryPostings('loan_payoff', $id))->toBe([
        ['2310', '90669.93', '0.00'],
        ['6840', '906.70', '0.00'],
        ['1001', '0.00', '91576.63'],
    ]);
    $this->getJson(DL_API.'/loans/'.$id.'/schedule')->assertJsonCount(3, 'data');
    $this->postJson(DL_API.'/loans/'.$id.'/installments/post')->assertStatus(422)->assertJsonPath('code', 'loan_not_active');
});

test('a renegotiation re-rates the remaining plan and keeps the posted installments', function (): void {
    $id = dlCreateLoan($this);
    foreach ([1, 2, 3] as $number) {
        $this->postJson(DL_API.'/loans/'.$id.'/installments/post', ['installment_number' => $number])->assertOk();
    }

    $this->postJson(DL_API.'/loans/'.$id.'/renegotiate', ['target_date' => '2026-04-01', 'new_rate_percent' => '3.00'])->assertOk()
        ->assertJsonPath('data.loan.status', 'renegotiated')
        ->assertJsonPath('data.loan.interest_type', 'fixed')
        ->assertJsonPath('data.loan.base_rate_percent', '3.000000');

    $schedule = $this->getJson(DL_API.'/loans/'.$id.'/schedule')->assertOk()->assertJsonCount(12, 'data');
    expect($schedule->json('data.2.applied_annual_rate_percent'))->toBe('6.000000')
        ->and($schedule->json('data.2.payment_status'))->toBe('posted_to_ledger')
        ->and($schedule->json('data.3.applied_annual_rate_percent'))->toBe('3.000000')
        ->and($schedule->json('data.3.total_installment_amount'))->toBe('10200.79')
        ->and($schedule->json('data.3.due_date'))->toBe('2026-05-01')
        ->and($schedule->json('data.11.closing_principal'))->toBe('0.00');
});

test('the compliance endpoint reports the usury threshold of an Italian loan', function (): void {
    $this->postJson(DL_API.'/reference-rates', ['rates' => [['benchmark' => 'tegm_it', 'category' => 'loan', 'fixing_date' => '2025-10-01', 'rate_percent' => '2.00']]])->assertOk();
    $id = dlCreateLoan($this, ['code' => 'MUT-U', 'base_rate_percent' => '9.00'], false);

    $response = $this->getJson(DL_API.'/loans/'.$id.'/compliance')->assertOk();
    expect($response->json('data.usury_threshold_percent'))->toBe('6.500000')
        ->and($response->json('data.findings.0.code'))->toBe('usury_threshold_exceeded')
        ->and($response->json('data.violations'))->toBe([]);

    $this->getJson(DL_API.'/loans/'.$id)->assertJsonPath('data.usury_exceeded', true);
});

test('a loan of another company is not reachable and a member without a finance role is refused', function (): void {
    $id = dlCreateLoan($this);

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(DL_API.'/loans/'.$id)->assertNotFound();
    $this->postJson(DL_API.'/loans/'.$id.'/installments/post')->assertNotFound();
    $this->getJson(DL_API.'/loans')->assertOk()->assertJsonCount(0, 'data');

    treasuryActor($this, 'member');
    $this->getJson(DL_API.'/loans')->assertForbidden();
});
