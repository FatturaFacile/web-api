<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\FxHedgingTreasury\Models\AccountMapping;
use Modules\GeneralLedger\Models\JournalEntry;

require_once __DIR__.'/FxHedgingSupport.php';

uses(RefreshDatabase::class);

test('the options list the enumerations and the defaults of the screens', function (): void {
    fxhSetUp($this);

    $this->getJson(FXH_API.'/options')->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.instrument_types', ['fx_forward_outright', 'fx_swap', 'fx_option_collar'])
        ->assertJsonPath('data.hedge_purposes', ['cash_flow_hedge', 'fair_value_hedge', 'speculative_non_hedge'])
        ->assertJsonPath('data.pooling_types', ['physical_zero_balancing', 'target_balancing', 'notional_pooling'])
        ->assertJsonPath('data.currencies', ['CHF', 'EUR', 'USD', 'GBP'])
        ->assertJsonPath('data.hedge_policy.min_ratio', '60');
});

test('a manual rate overrides the feed, is listed and can be deleted, while the global baseline cannot', function (): void {
    fxhSetUp($this);

    $id = (string) $this->postJson(FXH_API.'/market-rates', ['rate_date' => '2027-01-18', 'base_currency' => 'eur', 'quote_currency' => 'chf', 'rate' => '0.9600', 'tenor_days' => 0])
        ->assertCreated()
        ->assertJsonPath('data.base_currency', 'EUR')
        ->assertJsonPath('data.source', 'manual')
        ->assertJsonPath('data.is_manual', true)
        ->json('data.id');

    $this->getJson(FXH_API.'/market-rates?base_currency=EUR&quote_currency=CHF&tenor_days=0')->assertOk()->assertJsonPath('meta.total', 2);

    $baseline = (string) DB::table('fxh_market_rates')->whereNull('tenant_id')->where('base_currency', 'USD')->value('id');
    $this->deleteJson(FXH_API.'/market-rates/'.$baseline)->assertNotFound()->assertJsonPath('code', 'rate_not_found');
    $this->deleteJson(FXH_API.'/market-rates/'.$id)->assertOk();
    $this->getJson(FXH_API.'/market-rates?base_currency=EUR&quote_currency=CHF&tenor_days=0')->assertJsonPath('meta.total', 1);
});

test('a rate between the same currency or a non positive rate is refused', function (): void {
    fxhSetUp($this);

    $this->postJson(FXH_API.'/market-rates', ['rate_date' => '2027-01-18', 'base_currency' => 'EUR', 'quote_currency' => 'EUR', 'rate' => '1'])->assertUnprocessable();
    $this->postJson(FXH_API.'/market-rates', ['rate_date' => '2027-01-18', 'base_currency' => 'EUR', 'quote_currency' => 'CHF', 'rate' => '0'])->assertUnprocessable();
});

test('the ECB fixing is quoted per EUR and the SNB fixing in CHF per unit', function (): void {
    fxhSetUp($this);

    $this->postJson(FXH_API.'/market-rates/import', ['source' => 'ecb', 'rate_date' => '2027-01-18', 'quotes' => ['CHF' => '0.9500', 'USD' => '1.0800']])
        ->assertCreated()
        ->assertJsonCount(2, 'data')
        ->assertJsonPath('data.0.base_currency', 'EUR')
        ->assertJsonPath('data.0.source', 'ecb');

    $this->postJson(FXH_API.'/market-rates/import', ['source' => 'snb', 'rate_date' => '2027-01-18', 'quotes' => ['EUR' => '0.9400']])
        ->assertCreated()
        ->assertJsonPath('data.0.base_currency', 'EUR')
        ->assertJsonPath('data.0.quote_currency', 'CHF')
        ->assertJsonPath('data.0.source', 'snb');

    $this->postJson(FXH_API.'/market-rates/import', ['source' => 'manual', 'rate_date' => '2027-01-18', 'quotes' => ['EUR' => '0.94']])->assertUnprocessable();
});

test('a forward contract is created as a draft in the jurisdiction and reporting currency of the company', function (): void {
    fxhSetUp($this);

    $this->postJson(FXH_API.'/contracts', fxhContractPayload())->assertCreated()
        ->assertJsonPath('data.status', 'draft')
        ->assertJsonPath('data.jurisdiction', 'CH')
        ->assertJsonPath('data.reporting_currency', 'CHF')
        ->assertJsonPath('data.notional_amount', '100000.00')
        ->assertJsonPath('data.forward_strike_rate', '0.95000000')
        ->assertJsonPath('data.remaining_notional', '100000.00')
        ->assertJsonPath('data.settled_notional', '0.00');

    expect(DB::table('fxh_derivative_contracts')->value('contract_code'))->toStartWith('FXH-2027-');
});

test('the strike follows from the spot and the swap points when it is not given', function (): void {
    fxhSetUp($this);

    $this->postJson(FXH_API.'/contracts', fxhContractPayload(['forward_strike_rate' => null]))->assertCreated()->assertJsonPath('data.forward_strike_rate', '0.95000000');
});

test('the instrument rules refuse a collar with inverted bounds, a swap without spot and a forward without strike', function (): void {
    fxhSetUp($this);

    $this->postJson(FXH_API.'/contracts', fxhContractPayload(['instrument_type' => 'fx_option_collar', 'option_cap_rate' => '0.93', 'option_floor_rate' => '0.97']))
        ->assertUnprocessable()->assertJsonPath('code', 'collar_bounds_invalid');

    $collar = $this->postJson(FXH_API.'/contracts', fxhContractPayload(['instrument_type' => 'fx_option_collar', 'forward_strike_rate' => null, 'option_cap_rate' => '0.97', 'option_floor_rate' => '0.93']))
        ->assertCreated();
    expect($collar->json('data.forward_strike_rate'))->toBe('0.95000000');

    $this->postJson(FXH_API.'/contracts', fxhContractPayload(['instrument_type' => 'fx_swap', 'spot_rate_at_inception' => null]))->assertUnprocessable()->assertJsonPath('code', 'swap_needs_spot');
    $this->postJson(FXH_API.'/contracts', fxhContractPayload(['forward_strike_rate' => null, 'spot_rate_at_inception' => null]))->assertUnprocessable()->assertJsonPath('code', 'strike_required');
    $this->postJson(FXH_API.'/contracts', fxhContractPayload(['sell_currency' => 'EUR']))->assertUnprocessable();
    $this->postJson(FXH_API.'/contracts', fxhContractPayload(['maturity_date' => '2027-01-02']))->assertUnprocessable();
});

test('a company of another jurisdiction cannot open a contract', function (): void {
    fxhSetUp($this, 'DE', 'EUR');

    $this->postJson(FXH_API.'/contracts', fxhContractPayload())->assertUnprocessable()->assertJsonPath('code', 'unsupported_jurisdiction');
});

test('a hedge is activated only with its documentation, a speculative contract without', function (): void {
    fxhSetUp($this);

    $hedge = (string) $this->postJson(FXH_API.'/contracts', fxhContractPayload(['hedged_item_description' => null]))->assertCreated()->json('data.id');
    $this->postJson(FXH_API.'/contracts/'.$hedge.'/activate')->assertUnprocessable()->assertJsonPath('code', 'hedge_documentation_required');

    $speculative = (string) $this->postJson(FXH_API.'/contracts', fxhContractPayload(['hedge_purpose' => 'speculative_non_hedge', 'hedged_item_description' => null]))->assertCreated()->json('data.id');
    $this->postJson(FXH_API.'/contracts/'.$speculative.'/activate')->assertOk()->assertJsonPath('data.status', 'active');
    $this->postJson(FXH_API.'/contracts/'.$speculative.'/activate')->assertUnprocessable()->assertJsonPath('code', 'contract_not_draft');
});

test('only a draft contract can be changed', function (): void {
    fxhSetUp($this);
    $id = (string) $this->postJson(FXH_API.'/contracts', fxhContractPayload())->assertCreated()->json('data.id');

    $this->putJson(FXH_API.'/contracts/'.$id, ['notional_amount' => '120000'])->assertOk()->assertJsonPath('data.notional_amount', '120000.00');
    $this->postJson(FXH_API.'/contracts/'.$id.'/activate')->assertOk();
    $this->putJson(FXH_API.'/contracts/'.$id, ['notional_amount' => '130000'])->assertUnprocessable()->assertJsonPath('code', 'contract_not_editable');
});

test('a contract is valued on the observable curve at level 2 of the fair value hierarchy', function (): void {
    fxhSetUp($this);
    $id = fxhActiveContract($this);

    $response = $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk()
        ->assertJsonPath('data.valuation.hierarchy_level', 'level_2')
        ->assertJsonPath('data.valuation.market_observable', true)
        ->assertJsonPath('data.valuation.forward_rate', '0.97000000')
        ->assertJsonPath('data.valuation.spot_rate', '0.95000000')
        ->assertJsonPath('data.entry.status', 'proposed')
        ->assertJsonPath('data.entry.standard', 'FER27')
        ->assertJsonPath('data.entry.event_type', 'valuation');

    // 100000 x (0.97 - 0.95) discounted 180 days at the 0.50% CHF rate = 1,995.08
    expect((float) $response->json('data.valuation.fair_value'))->toEqualWithDelta(1995.08, 0.02)
        ->and((float) $response->json('data.contract.mark_to_market_fair_value'))->toEqualWithDelta(1995.08, 0.02)
        // the strike equals the inception forward: the whole result is effective and deferred (FER 27)
        ->and((float) $response->json('data.contract.effective_portion_mtm'))->toEqualWithDelta(1995.08, 0.02)
        ->and((float) $response->json('data.contract.ineffective_portion_mtm'))->toEqualWithDelta(0.0, 0.001)
        ->and($response->json('data.effectiveness.within_corridor'))->toBeTrue();

    $lines = $response->json('data.entry.lines');
    [$debit, $credit] = fxhLineTotals($lines);

    expect(array_column($lines, 'role'))->toBe(['derivative_asset', 'deferred_hedge_result'])->and($debit)->toBe($credit);
});

test('the Italian company books the cash flow hedge to the reserve net of deferred tax (OIC 32)', function (): void {
    fxhSetUp($this, 'IT', 'EUR');
    $id = fxhActiveContract($this);

    $response = $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk()->assertJsonPath('data.entry.standard', 'OIC32');

    // the CHF result is converted at 1 / 0.95 EUR per CHF
    expect((float) $response->json('data.valuation.fair_value'))->toEqualWithDelta(2100.08, 0.05);

    $lines = $response->json('data.entry.lines');
    [$debit, $credit] = fxhLineTotals($lines);

    expect(array_column($lines, 'role'))->toBe(['derivative_asset', 'cash_flow_hedge_reserve', 'deferred_tax_liability'])->and($debit)->toBe($credit);
});

test('beyond the curve the forward follows the interest rate parity and the valuation is level 3', function (): void {
    fxhSetUp($this);
    $id = fxhActiveContract($this, ['maturity_date' => '2028-02-22']);

    $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk()
        ->assertJsonPath('data.valuation.hierarchy_level', 'level_3')
        ->assertJsonPath('data.valuation.market_observable', false);
});

test('Art. 960b CO carries a speculative derivative without observable market at zero', function (): void {
    fxhSetUp($this);
    // the parity forward (below spot, CHF rates are lower) is above the strike 0.90: a gain that is not recognised
    $id = fxhActiveContract($this, ['hedge_purpose' => 'speculative_non_hedge', 'maturity_date' => '2028-02-22', 'forward_strike_rate' => '0.90', 'spot_rate_at_inception' => '0.90', 'swap_points' => '0']);

    $response = $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk()
        ->assertJsonPath('data.contract.carrying_amount', '0.00')
        ->assertJsonPath('data.entry', null);

    expect((float) $response->json('data.valuation.fair_value'))->toBeGreaterThan(0.0);
});

test('the valuation can be posted to the ledger and is refused without the account mapping', function (): void {
    fxhSetUp($this);
    $id = fxhActiveContract($this);

    $posted = $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18', 'post_to_ledger' => true])->assertOk()->assertJsonPath('data.entry.status', 'posted');
    $entryId = (string) $posted->json('data.entry.id');

    expect($posted->json('data.entry.journal_entry_id'))->not->toBeNull();
    [$debit, $credit, $count] = fxhJournalTotals('fx_hedging_entry', $entryId);
    expect($debit)->toBe($credit)->and($count)->toBe(2);

    $this->getJson(FXH_API.'/contracts/'.$id.'/valuations')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(FXH_API.'/contracts/'.$id.'/accounting-entries')->assertOk()->assertJsonPath('data.0.status', 'posted');
});

test('without the account mapping the posting is refused and nothing is saved', function (): void {
    fxhSetUp($this);
    $id = fxhActiveContract($this);
    AccountMapping::query()->delete();

    $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18', 'post_to_ledger' => true])->assertUnprocessable()->assertJsonPath('code', 'account_mapping_missing');

    expect(DB::table('fxh_valuations')->count())->toBe(0);

    $proposed = $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk()->assertJsonPath('data.entry.status', 'proposed');
    $this->postJson(FXH_API.'/contracts/'.$id.'/accounting-entries/'.$proposed->json('data.entry.id').'/post')->assertUnprocessable()->assertJsonPath('code', 'account_mapping_missing');
});

test('a proposed entry is posted on request once the accounts are mapped', function (): void {
    fxhSetUp($this);
    $id = fxhActiveContract($this);
    $entryId = (string) $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertOk()->json('data.entry.id');

    $this->postJson(FXH_API.'/contracts/'.$id.'/accounting-entries/'.$entryId.'/post')->assertOk()->assertJsonPath('data.status', 'posted');
    // posting again returns the posted entry without a second journal
    $this->postJson(FXH_API.'/contracts/'.$id.'/accounting-entries/'.$entryId.'/post')->assertOk()->assertJsonPath('data.status', 'posted');

    expect(JournalEntry::withoutGlobalScopes()->where('source_document_id', $entryId)->count())->toBe(1);
});

test('a draft contract is not valued', function (): void {
    fxhSetUp($this);
    $id = (string) $this->postJson(FXH_API.'/contracts', fxhContractPayload())->assertCreated()->json('data.id');

    $this->postJson(FXH_API.'/contracts/'.$id.'/mtm', ['valuation_date' => '2027-01-18'])->assertUnprocessable()->assertJsonPath('code', 'contract_not_valuable');
});

test('a contract is cancelled, and a matured one expires', function (): void {
    fxhSetUp($this);
    $active = fxhActiveContract($this);
    $this->postJson(FXH_API.'/contracts/'.$active.'/expire')->assertUnprocessable()->assertJsonPath('code', 'contract_not_expirable');
    $this->postJson(FXH_API.'/contracts/'.$active.'/cancel')->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->postJson(FXH_API.'/contracts/'.$active.'/cancel')->assertUnprocessable()->assertJsonPath('code', 'contract_not_cancellable');

    $matured = fxhActiveContract($this, ['trade_date' => '2027-01-01', 'value_date' => '2027-01-05', 'maturity_date' => '2027-01-10']);
    $this->postJson(FXH_API.'/contracts/'.$matured.'/expire')->assertOk()->assertJsonPath('data.status', 'expired');
});

test('the contracts are listed with filters and the account mapping is saved', function (): void {
    fxhSetUp($this);
    fxhActiveContract($this);
    $this->postJson(FXH_API.'/contracts', fxhContractPayload(['buy_currency' => 'USD']))->assertCreated();

    $this->getJson(FXH_API.'/contracts?status=active')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(FXH_API.'/contracts?buy_currency=usd')->assertOk()->assertJsonPath('meta.total', 1);

    $overview = $this->getJson(FXH_API.'/account-mappings')->assertOk()->assertJsonCount(14, 'data');
    expect(collect($overview->json('data'))->firstWhere('role', 'derivative_asset')['account_code'])->toBe('9001');

    $account = treasuryAccount($this->tenant, '9900', 'Replacement values');
    $this->putJson(FXH_API.'/account-mappings', ['mappings' => [['role' => 'derivative_asset', 'account_id' => (string) $account->id]]])->assertOk();
    expect(collect($this->getJson(FXH_API.'/account-mappings')->json('data'))->firstWhere('role', 'derivative_asset')['account_code'])->toBe('9900');

    $this->putJson(FXH_API.'/account-mappings', ['mappings' => [['role' => 'derivative_asset', 'account_id' => (string) Str::uuid()]]])->assertNotFound()->assertJsonPath('code', 'account_not_found');
});

test('a company cannot see or change the contracts of another company', function (): void {
    fxhSetUp($this);
    $id = fxhActiveContract($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(FXH_API.'/contracts/'.$id)->assertNotFound()->assertJsonPath('code', 'contract_not_found');
    $this->postJson(FXH_API.'/contracts/'.$id.'/cancel')->assertNotFound();
    $this->getJson(FXH_API.'/contracts')->assertOk()->assertJsonPath('meta.total', 0);
});

test('the module access follows the treasury roles', function (): void {
    fxhSetUp($this);

    treasuryActor($this, 'member');
    $this->getJson(FXH_API.'/contracts')->assertForbidden();

    treasuryActor($this, 'accountant_readonly');
    $this->getJson(FXH_API.'/contracts')->assertOk();
    $this->postJson(FXH_API.'/contracts', fxhContractPayload())->assertForbidden();
    $this->getJson(FXH_API.'/exposure')->assertOk();
});
