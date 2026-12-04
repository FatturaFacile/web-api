<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\FxHedgingTreasury\Models\AccountMapping;

require_once __DIR__.'/FxHedgingSupport.php';

uses(RefreshDatabase::class);

const FXH_POOL = FXH_API.'/cash-pools';

/**
 * A Swiss group: the holding (CH) with the master account (CHF 0.00), an Italian subsidiary A with CHF 100,000.00 and a Swiss subsidiary B with CHF -20,000.00,
 * the ESTV safe harbour of 2027 for CHF (an advance to a related party at least 1.00%, a loan from one at most 3.00%), a lending rate of 1.25% and a borrowing
 * rate of 2.50%, a pool in zero balancing. The pool is a draft; the participants have an intercompany ledger account unless asked otherwise.
 *
 * @return array{pool: string, a: string, b: string, holding: string, master: string, accountA: string, accountB: string, companyA: string, companyB: string, ledgerA: string|null, ledgerB: string|null}
 */
function fxhPool(object $test, bool $ledgerAccounts = true, array $poolOverrides = []): array
{
    $holding = fxhCompany($test->tenant, 'HOLD', 'CH');
    $companyA = fxhCompany($test->tenant, 'SUBA', 'IT');
    $companyB = fxhCompany($test->tenant, 'SUBB', 'CH');
    $master = fxhBank($test, 'CH9300762011623852957', 'CHF', '0.00');
    $accountA = fxhBank($test, 'IT60X0542811101000000123456', 'CHF', '100000.00');
    $accountB = fxhBank($test, 'CH5604835012345678009', 'CHF', '-20000.00');
    $ledgerA = $ledgerAccounts ? (string) fxhLedger($test->tenant, '8001', 'IC SUBA')->id : null;
    $ledgerB = $ledgerAccounts ? (string) fxhLedger($test->tenant, '8002', 'IC SUBB')->id : null;

    $test->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'CHF', 'direction' => 'advance_to_related', 'min_lending_rate' => '1.0', 'circular_reference' => 'ESTV circular 2027'])->assertCreated();
    $test->postJson(FXH_API.'/safe-harbour-rates', ['fiscal_year' => 2027, 'currency' => 'CHF', 'direction' => 'loan_from_related', 'max_borrowing_rate' => '3.0', 'circular_reference' => 'ESTV circular 2027'])->assertCreated();

    $pool = (string) $test->postJson(FXH_POOL, array_merge([
        'pool_name' => 'Group pool CHF', 'group_holding_company_id' => $holding, 'currency' => 'CHF', 'header_master_account_id' => (string) $master->id, 'pooling_type' => 'physical_zero_balancing',
        'day_count_convention' => 'act_360',
        'intercompany_lending_rate_rule' => ['reference_rate' => 'SARON', 'reference_rate_percent' => '1.0', 'spread_bps' => 25],
        'intercompany_borrowing_rate_rule' => ['reference_rate' => 'SARON', 'reference_rate_percent' => '2.0', 'spread_bps' => 50],
    ], $poolOverrides))->assertCreated()->json('data.id');

    $a = (string) $test->postJson(FXH_POOL.'/'.$pool.'/participants', ['subsidiary_company_id' => $companyA, 'subsidiary_bank_account_id' => (string) $accountA->id, 'intercompany_current_account_id' => $ledgerA])->assertCreated()->json('data.id');
    $b = (string) $test->postJson(FXH_POOL.'/'.$pool.'/participants', ['subsidiary_company_id' => $companyB, 'subsidiary_bank_account_id' => (string) $accountB->id, 'intercompany_current_account_id' => $ledgerB])->assertCreated()->json('data.id');

    return [
        'pool' => $pool, 'a' => $a, 'b' => $b, 'holding' => $holding, 'master' => (string) $master->id, 'accountA' => (string) $accountA->id, 'accountB' => (string) $accountB->id,
        'companyA' => $companyA, 'companyB' => $companyB, 'ledgerA' => $ledgerA, 'ledgerB' => $ledgerB,
    ];
}

function fxhBalance(string $accountId): float
{
    return (float) DB::table('bank_accounts')->where('id', $accountId)->value('current_balance');
}

/**
 * @return array<string, mixed>
 */
function fxhTransfer(TestResponse $response, string $participantId): array
{
    return collect($response->json('data.transfers'))->firstWhere('participant_id', $participantId);
}

/** A lending rate of 4.00% is above the 3.00% a Swiss company may deduct on a loan from a related party. */
const FXH_BREACH = ['intercompany_lending_rate_rule' => ['reference_rate' => 'FIXED', 'reference_rate_percent' => '3.5', 'spread_bps' => 50]];

test('a pool is created with its effective rates and refuses a master account in another currency', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);

    $this->getJson(FXH_POOL.'/'.$fixture['pool'])->assertOk()
        ->assertJsonPath('data.pool.status', 'draft')
        ->assertJsonPath('data.pool.pool_code', 'POOL-0001')
        ->assertJsonPath('data.pool.lending_rate', '1.2500')
        ->assertJsonPath('data.pool.borrowing_rate', '2.5000')
        ->assertJsonPath('data.pool.safe_harbour_enforcement', 'warn')
        ->assertJsonCount(2, 'data.participants');

    $eur = fxhBank($this, 'DE89370400440532013000', 'EUR', '0.00');
    $this->postJson(FXH_POOL, [
        'pool_name' => 'Wrong', 'group_holding_company_id' => $fixture['holding'], 'currency' => 'CHF', 'header_master_account_id' => (string) $eur->id, 'pooling_type' => 'physical_zero_balancing',
        'intercompany_lending_rate_rule' => ['reference_rate_percent' => '1'], 'intercompany_borrowing_rate_rule' => ['reference_rate_percent' => '2'],
    ])->assertUnprocessable()->assertJsonPath('code', 'header_currency_mismatch');

    $this->postJson(FXH_POOL, [
        'pool_name' => 'No target', 'group_holding_company_id' => $fixture['holding'], 'currency' => 'CHF', 'header_master_account_id' => $fixture['master'], 'pooling_type' => 'target_balancing',
        'intercompany_lending_rate_rule' => ['reference_rate_percent' => '1'], 'intercompany_borrowing_rate_rule' => ['reference_rate_percent' => '2'],
    ])->assertUnprocessable();
});

test('the holding must be of a supported jurisdiction', function (): void {
    fxhSetUp($this);
    $holding = fxhCompany($this->tenant, 'HOLDDE', 'DE');
    $master = fxhBank($this, 'CH9300762011623852957', 'CHF', '0.00');

    $this->postJson(FXH_POOL, [
        'pool_name' => 'German holding', 'group_holding_company_id' => $holding, 'currency' => 'CHF', 'header_master_account_id' => (string) $master->id, 'pooling_type' => 'physical_zero_balancing',
        'intercompany_lending_rate_rule' => ['reference_rate_percent' => '1'], 'intercompany_borrowing_rate_rule' => ['reference_rate_percent' => '2'],
    ])->assertUnprocessable()->assertJsonPath('code', 'unsupported_jurisdiction');
});

test('the participants are validated', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $company = fxhCompany($this->tenant, 'SUBC', 'IT');
    $eur = fxhBank($this, 'DE89370400440532013000', 'EUR', '0.00');
    $chf = fxhBank($this, 'LI21088100002324013AA', 'CHF', '10.00');
    $url = FXH_POOL.'/'.$fixture['pool'].'/participants';

    $this->postJson($url, ['subsidiary_company_id' => $company, 'subsidiary_bank_account_id' => (string) $eur->id])->assertUnprocessable()->assertJsonPath('code', 'participant_currency_mismatch');
    $this->postJson($url, ['subsidiary_company_id' => $company, 'subsidiary_bank_account_id' => $fixture['master']])->assertUnprocessable()->assertJsonPath('code', 'participant_is_master_account');
    $this->postJson($url, ['subsidiary_company_id' => $company, 'subsidiary_bank_account_id' => $fixture['accountA']])->assertConflict()->assertJsonPath('code', 'participant_already_in_pool');
    $this->postJson($url, ['subsidiary_company_id' => (string) Str::uuid(), 'subsidiary_bank_account_id' => (string) $chf->id])->assertNotFound()->assertJsonPath('code', 'company_not_found');
    $this->postJson($url, ['subsidiary_company_id' => $company, 'subsidiary_bank_account_id' => (string) $chf->id, 'target_floor' => '500', 'target_ceiling' => '100'])->assertUnprocessable()->assertJsonPath('code', 'participant_band_invalid');

    $this->postJson($url, ['subsidiary_company_id' => $company, 'subsidiary_bank_account_id' => (string) $chf->id])->assertCreated()
        ->assertJsonPath('data.jurisdiction', 'IT')
        ->assertJsonPath('data.is_active', true);
});

test('a pool needs a participant to be activated and rates inside the safe harbour', function (): void {
    fxhSetUp($this);
    $holding = fxhCompany($this->tenant, 'HOLDX', 'CH');
    $master = fxhBank($this, 'DE89370400440532013000', 'CHF', '0.00');
    $pool = (string) $this->postJson(FXH_POOL, [
        'pool_name' => 'Empty', 'group_holding_company_id' => $holding, 'currency' => 'CHF', 'header_master_account_id' => (string) $master->id, 'pooling_type' => 'physical_zero_balancing',
        'intercompany_lending_rate_rule' => ['reference_rate_percent' => '1'], 'intercompany_borrowing_rate_rule' => ['reference_rate_percent' => '2'],
    ])->assertCreated()->json('data.id');

    $this->postJson(FXH_POOL.'/'.$pool.'/activate')->assertUnprocessable()->assertJsonPath('code', 'pool_without_participants');

    $fixture = fxhPool($this);
    $response = $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk()->assertJsonPath('data.pool.status', 'active');

    expect($response->json('data.compliance.'.$fixture['a'].'.status'))->toBe('compliant')
        ->and($response->json('data.compliance.'.$fixture['b'].'.status'))->toBe('compliant');
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertUnprocessable()->assertJsonPath('code', 'pool_not_activatable');
});

test('a safe harbour breach blocks the activation of a blocking pool and is written to the audit trail', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this, poolOverrides: FXH_BREACH + ['safe_harbour_enforcement' => 'block']);

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertUnprocessable()->assertJsonPath('code', 'safe_harbour_breach_blocked');

    $this->getJson(FXH_API.'/compliance/findings')->assertOk()
        ->assertJsonPath('data.0.blocked', true)
        ->assertJsonPath('data.0.status', 'breach')
        ->assertJsonPath('data.0.rule', 'estv_safe_harbour')
        ->assertJsonPath('data.0.subject_type', 'cash_pool_participant')
        ->assertJsonPath('data.0.subject_id', $fixture['a']);
    $this->getJson(FXH_POOL.'/'.$fixture['pool'])->assertJsonPath('data.pool.status', 'draft');
});

test('a safe harbour breach only warns a warning pool and shows on the hierarchy tree', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this, poolOverrides: FXH_BREACH);

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk()->assertJsonPath('data.pool.status', 'active')->assertJsonPath('data.compliance.'.$fixture['a'].'.status', 'breach');

    $tree = $this->getJson(FXH_POOL.'/'.$fixture['pool'].'/tree?as_of=2027-01-18')->assertOk()
        ->assertJsonPath('data.root.company_id', $fixture['holding'])
        ->assertJsonPath('data.root.balance', '0.00')
        ->assertJsonPath('data.pool.pooling_type', 'physical_zero_balancing')
        ->assertJsonPath('data.pool.lending_rate', '4.0000')
        ->assertJsonPath('data.totals.safe_harbour_breaches', 1)
        ->assertJsonPath('data.totals.participants_balance', '80000.00')
        ->assertJsonCount(2, 'data.root.children');

    $a = collect($tree->json('data.root.children'))->firstWhere('participant_id', $fixture['a']);
    $b = collect($tree->json('data.root.children'))->firstWhere('participant_id', $fixture['b']);

    expect($a['safe_harbour']['status'])->toBe('breach')
        ->and($a['safe_harbour']['lending']['withholding_tax_rate'])->toBe('35.00')
        ->and($a['jurisdiction'])->toBe('IT')
        ->and($a['balance'])->toBe('100000.00')
        ->and($b['safe_harbour']['status'])->toBe('compliant')
        ->and($b['balance'])->toBe('-20000.00');

    $this->getJson(FXH_API.'/compliance/findings?status=breach')->assertOk()->assertJsonPath('data.0.blocked', false);
});

test('the zero balancing sweep empties the participant accounts into the master account and feeds the scalar ledger', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();

    $response = $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk()
        ->assertJsonPath('data.simulated', false)
        ->assertJsonPath('data.status', 'executed')
        ->assertJsonPath('data.totals.upstream_total', '100000.00')
        ->assertJsonPath('data.totals.downstream_total', '20000.00')
        ->assertJsonPath('data.totals.net_to_master', '80000.00')
        ->assertJsonPath('data.totals.master_balance_after', '80000.00')
        // 100,000 x 1.25% / 360 = 3.47 and -20,000 x 2.50% / 360 = -1.39
        ->assertJsonPath('data.totals.daily_interest_net', '2.08');

    $a = fxhTransfer($response, $fixture['a']);
    $b = fxhTransfer($response, $fixture['b']);

    expect($a)->toMatchArray(['transfer_amount' => '100000.00', 'balance_after' => '0.00', 'direction' => 'upstream', 'intercompany_balance_after' => '100000.00', 'applied_rate' => '1.2500', 'daily_interest' => '3.47', 'safe_harbour_status' => 'compliant'])
        ->and($b)->toMatchArray(['transfer_amount' => '-20000.00', 'balance_after' => '0.00', 'direction' => 'downstream', 'intercompany_balance_after' => '-20000.00', 'applied_rate' => '2.5000', 'daily_interest' => '-1.39'])
        ->and(fxhBalance($fixture['accountA']))->toBe(0.0)
        ->and(fxhBalance($fixture['accountB']))->toBe(0.0)
        ->and(fxhBalance($fixture['master']))->toBe(80000.0)
        ->and(DB::table('fxh_cash_pool_scalar_entries')->count())->toBe(2)
        ->and(DB::table('fxh_cash_pool_sweeps')->where('status', 'executed')->count())->toBe(2);

    $this->getJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps?date=2027-01-18')->assertOk()->assertJsonPath('meta.total', 2);
});

test('a sweep runs once a day and never before the last movement', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertConflict()->assertJsonPath('code', 'sweep_already_executed');
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-10'])->assertUnprocessable()->assertJsonPath('code', 'sweep_date_before_last_movement');
});

test('a simulated sweep computes everything and writes nothing', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18', 'simulate' => true])->assertOk()
        ->assertJsonPath('data.simulated', true)
        ->assertJsonPath('data.status', 'simulated')
        ->assertJsonPath('data.run_id', null)
        ->assertJsonPath('data.totals.net_to_master', '80000.00');

    expect(fxhBalance($fixture['accountA']))->toBe(100000.0)
        ->and(DB::table('fxh_cash_pool_sweeps')->count())->toBe(0)
        ->and(DB::table('fxh_cash_pool_scalar_entries')->count())->toBe(0);
});

test('target balancing leaves the target on every account', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->putJson(FXH_POOL.'/'.$fixture['pool'], ['pooling_type' => 'target_balancing', 'target_balance_amount' => '5000'])->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();

    $response = $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk()->assertJsonPath('data.totals.net_to_master', '70000.00');

    expect(fxhTransfer($response, $fixture['a']))->toMatchArray(['transfer_amount' => '95000.00', 'balance_after' => '5000.00'])
        ->and(fxhTransfer($response, $fixture['b']))->toMatchArray(['transfer_amount' => '-25000.00', 'balance_after' => '5000.00'])
        ->and(fxhBalance($fixture['accountA']))->toBe(5000.0)
        ->and(fxhBalance($fixture['accountB']))->toBe(5000.0);
});

test('notional pooling moves no cash and records the virtual offset on the intercompany account', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->putJson(FXH_POOL.'/'.$fixture['pool'], ['pooling_type' => 'notional_pooling'])->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();

    $response = $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();

    expect(fxhTransfer($response, $fixture['a']))->toMatchArray(['direction' => 'virtual', 'is_virtual' => true, 'balance_after' => '100000.00', 'intercompany_movement' => '100000.00'])
        ->and(fxhBalance($fixture['accountA']))->toBe(100000.0)
        ->and(fxhBalance($fixture['accountB']))->toBe(-20000.0)
        ->and(fxhBalance($fixture['master']))->toBe(0.0);
});

test('a blocking pool refuses a sweep with a rate outside the safe harbour and moves nothing', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->putJson(FXH_POOL.'/'.$fixture['pool'], FXH_BREACH + ['safe_harbour_enforcement' => 'block'])->assertOk();

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertUnprocessable()->assertJsonPath('code', 'safe_harbour_breach_blocked');

    expect(fxhBalance($fixture['accountA']))->toBe(100000.0)->and(DB::table('fxh_cash_pool_sweeps')->count())->toBe(0);

    // a simulation of the same sweep only reports the breach
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18', 'simulate' => true])->assertOk()->assertJsonPath('data.safe_harbour_breaches', 1);

    $this->getJson(FXH_API.'/compliance/findings?subject_id='.$fixture['a'])->assertOk()->assertJsonPath('data.0.blocked', true)->assertJsonPath('data.0.detail.event', 'daily_sweep');
});

test('a warning pool sweeps with a breach and records the finding', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->putJson(FXH_POOL.'/'.$fixture['pool'], FXH_BREACH)->assertOk();

    $response = $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk()->assertJsonPath('data.safe_harbour_breaches', 1);

    expect(fxhTransfer($response, $fixture['a'])['safe_harbour_status'])->toBe('breach')
        ->and(fxhTransfer($response, $fixture['a'])['safe_harbour']['withholding_tax_rate'])->toBe('35.00')
        ->and(DB::table('fxh_compliance_findings')->where('blocked', false)->where('status', 'breach')->count())->toBe(1);
});

test('the Hamburg scalar statement gives the credit and debit numbers and the interest', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();

    // 18 to 31 January = 14 days: 100,000 x 14 / 100 = 14,000 credit numbers x 1.25 / 360 = 48.61
    $this->getJson(FXH_POOL.'/'.$fixture['pool'].'/scalar-statement?from=2027-01-18&to=2027-01-31&participant_id='.$fixture['a'])->assertOk()
        ->assertJsonPath('data.0.creditor_numbers', '14000.0000')
        ->assertJsonPath('data.0.debtor_numbers', '0.0000')
        ->assertJsonPath('data.0.credit_interest', '48.61')
        ->assertJsonPath('data.0.closing_balance', '100000.00')
        ->assertJsonPath('data.0.day_count_convention', 'act_360')
        ->assertJsonPath('data.0.movements.0.movement_amount', '100000.00');

    $all = $this->getJson(FXH_POOL.'/'.$fixture['pool'].'/scalar-statement?from=2027-01-18&to=2027-01-31')->assertOk()->assertJsonCount(2, 'data');
    $b = collect($all->json('data'))->firstWhere('participant_id', $fixture['b']);
    // 20,000 x 14 / 100 = 2,800 debit numbers x 2.50 / 360 = 19.44
    expect($b['debtor_numbers'])->toBe('2800.0000')->and($b['debit_interest'])->toBe('19.44');

    $this->getJson(FXH_POOL.'/'.$fixture['pool'].'/scalar-statement?from=2027-02-01&to=2027-01-01')->assertUnprocessable();
});

test('the quarterly liquidation simulation computes the notes and writes nothing', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();

    // 18 January to 31 March = 73 days: A 73,000 credit numbers x 1.25 / 360 = 253.47; B 14,600 debit numbers x 2.50 / 360 = 101.39
    $response = $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1, 'simulate' => true])->assertOk()
        ->assertJsonPath('data.simulated', true)
        ->assertJsonPath('data.status', 'simulated')
        ->assertJsonPath('data.liquidation_id', null)
        ->assertJsonPath('data.period_start', '2027-01-01')
        ->assertJsonPath('data.period_end', '2027-03-31')
        ->assertJsonPath('data.totals.credit_interest', '253.47')
        ->assertJsonPath('data.totals.debit_interest', '101.39')
        ->assertJsonPath('data.totals.net_interest', '152.08')
        ->assertJsonCount(2, 'data.lines');

    $a = collect($response->json('data.lines'))->firstWhere('participant_id', $fixture['a']);
    $b = collect($response->json('data.lines'))->firstWhere('participant_id', $fixture['b']);

    expect($a)->toMatchArray(['note_type' => 'credit_note', 'creditor_numbers' => '73000.0000', 'credit_interest' => '253.47', 'net_interest' => '253.47', 'safe_harbour_status' => 'compliant'])
        ->and($a['note_number'])->toStartWith('ICN-POOL-0001-2027Q1-')
        ->and($a['withholding_tax']['amount'])->toBe('0.00')
        ->and($b)->toMatchArray(['note_type' => 'debit_note', 'debtor_numbers' => '14600.0000', 'debit_interest' => '101.39', 'net_interest' => '-101.39'])
        ->and(DB::table('fxh_cash_pool_liquidations')->count())->toBe(0)
        ->and(DB::table('fxh_cash_pool_scalar_entries')->count())->toBe(2);

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 5])->assertUnprocessable();
});

test('the posted liquidation books the interest, capitalises it and can only be made once', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();

    $response = $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1])->assertOk()
        ->assertJsonPath('data.simulated', false)
        ->assertJsonPath('data.status', 'posted')
        ->assertJsonPath('data.totals.net_interest', '152.08');

    $liquidationId = (string) $response->json('data.liquidation_id');
    [$debit, $credit, $lines] = fxhJournalTotals('fx_cash_pool_liquidation', $liquidationId);

    expect($response->json('data.journal_entry_id'))->not->toBeNull()
        ->and($debit)->toBe($credit)->and($lines)->toBe(4)
        ->and($debit)->toBe('354.86')
        // the net interest is capitalised on the intercompany account from the first day of the next quarter
        ->and((float) DB::table('fxh_cash_pool_scalar_entries')->where('participant_id', $fixture['a'])->where('entry_type', 'liquidation')->value('balance_after'))->toBe(100253.47)
        ->and((float) DB::table('fxh_cash_pool_scalar_entries')->where('participant_id', $fixture['b'])->where('entry_type', 'liquidation')->value('balance_after'))->toBe(-20101.39);

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1])->assertConflict()->assertJsonPath('code', 'liquidation_already_posted');

    $this->getJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonCount(2, 'data.0.lines')
        ->assertJsonPath('data.0.status', 'posted')
        ->assertJsonPath('data.0.total_credit_interest', '253.47');
});

test('the liquidation needs the intercompany ledger accounts and the account mapping', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this, ledgerAccounts: false);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1])->assertUnprocessable()->assertJsonPath('code', 'intercompany_account_missing');

    $ledger = (string) fxhLedger($this->tenant, '8001', 'IC SUBA')->id;
    $ledgerB = (string) fxhLedger($this->tenant, '8002', 'IC SUBB')->id;
    $this->putJson(FXH_POOL.'/'.$fixture['pool'].'/participants/'.$fixture['a'], ['intercompany_current_account_id' => $ledger])->assertOk();
    $this->putJson(FXH_POOL.'/'.$fixture['pool'].'/participants/'.$fixture['b'], ['intercompany_current_account_id' => $ledgerB])->assertOk();
    AccountMapping::query()->delete();

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1])->assertUnprocessable()->assertJsonPath('code', 'account_mapping_missing');
    expect(DB::table('fxh_cash_pool_liquidations')->count())->toBe(0);
});

test('a liquidation without movement has nothing to settle', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1, 'simulate' => true])->assertUnprocessable()->assertJsonPath('code', 'liquidation_nothing_to_settle');
});

test('a blocking liquidation refuses a breach while a simulation only reports it', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();
    $this->putJson(FXH_POOL.'/'.$fixture['pool'], FXH_BREACH)->assertOk();

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1, 'simulate' => true, 'block_on_breach' => true])->assertOk()
        ->assertJsonPath('data.safe_harbour_breaches', 1);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/liquidations', ['year' => 2027, 'quarter' => 1, 'block_on_breach' => true])->assertUnprocessable()->assertJsonPath('code', 'safe_harbour_breach_blocked');

    expect(DB::table('fxh_cash_pool_liquidations')->count())->toBe(0);
});

test('a participant with history cannot be removed, one without can, and a suspended pool does not sweep', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $company = fxhCompany($this->tenant, 'SUBC', 'IT');
    $chf = fxhBank($this, 'LI21088100002324013AA', 'CHF', '10.00');
    $extra = (string) $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/participants', ['subsidiary_company_id' => $company, 'subsidiary_bank_account_id' => (string) $chf->id])->assertCreated()->json('data.id');

    // a participant without any movement is removed
    $this->deleteJson(FXH_POOL.'/'.$fixture['pool'].'/participants/'.$extra)->assertOk();

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertOk();

    $this->deleteJson(FXH_POOL.'/'.$fixture['pool'].'/participants/'.$fixture['a'])->assertConflict()->assertJsonPath('code', 'participant_has_history');
    $this->putJson(FXH_POOL.'/'.$fixture['pool'].'/participants/'.$fixture['a'], ['is_active' => false])->assertOk()->assertJsonPath('data.is_active', false);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/suspend')->assertOk()->assertJsonPath('data.status', 'suspended');
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-19'])->assertUnprocessable()->assertJsonPath('code', 'pool_not_active');

    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/close')->assertOk()->assertJsonPath('data.status', 'closed');
    $this->putJson(FXH_POOL.'/'.$fixture['pool'], ['pool_name' => 'Renamed'])->assertUnprocessable()->assertJsonPath('code', 'pool_closed');
});

test('a company cannot see or sweep the pool of another company', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/activate')->assertOk();

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(FXH_POOL.'/'.$fixture['pool'])->assertNotFound()->assertJsonPath('code', 'pool_not_found');
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['sweep_date' => '2027-01-18'])->assertNotFound();
    $this->getJson(FXH_POOL)->assertOk()->assertJsonPath('meta.total', 0);
});

test('a read-only role sees the pools but cannot sweep', function (): void {
    fxhSetUp($this);
    $fixture = fxhPool($this);

    treasuryActor($this, 'external_fiduciary');
    $this->getJson(FXH_POOL.'/'.$fixture['pool'].'/tree')->assertOk();
    $this->postJson(FXH_POOL.'/'.$fixture['pool'].'/sweeps', ['simulate' => true])->assertForbidden();
});
