<?php

declare(strict_types=1);

use App\Models\PriceList;
use App\Models\PriceListItem;
use App\Models\Product;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorBreachProposal;

require_once __DIR__.'/FxPricingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fxpSetUp($this);
});

/**
 * A list pegged to a EUR base price list with two products (100.00 and 50.00 EUR), rate 0.95 and markup 5 %.
 *
 * @return array{0: CurrencyPriceList, 1: Product, 2: Product}
 */
function fxpBasePeggedList(object $test): array
{
    $first = fxpProduct($test, 'A1', '60');
    $second = fxpProduct($test, 'A2', '30');
    $base = fxpBaseList($test, 'EUR', [$first->id => '100.00', $second->id => '50.00']);
    $list = fxpList($test, ['peg_source_type' => 'BASE_PRICE_LIST', 'base_price_list_id' => (string) $base->id]);

    return [$list, $first, $second];
}

it('creates a price list with its FX corridor, its published standard list and the clause defaults', function (): void {
    $response = $this->postJson(FXP_API.'/price-lists', fxpListPayload(['rounding_profile_id' => (string) fxpProfile('CHF_5_RAPPEN')->id]))->assertCreated()
        ->assertJsonPath('data.code', 'EUR-CHF')
        ->assertJsonPath('data.base_currency', 'EUR')
        ->assertJsonPath('data.target_currency', 'CHF')
        ->assertJsonPath('data.pegged_fx_rate', '0.950000')
        ->assertJsonPath('data.markup_percentage', '5.0000')
        ->assertJsonPath('data.fx_clause_enabled', true)
        ->assertJsonPath('data.fx_clause_template_key', 'PDF.QUOTE.FX_CLAUSE.STANDARD')
        ->assertJsonPath('data.corridor.reference_fx_rate', '0.950000')
        ->assertJsonPath('data.corridor.lower_bound', '0.926250')
        ->assertJsonPath('data.corridor.upper_bound', '0.973750')
        ->assertJsonPath('data.corridor.consecutive_breach_days_threshold', 3)
        ->assertJsonPath('data.corridor_status', 'IN_CORRIDOR')
        ->assertJsonPath('data.items_count', 0);

    $list = CurrencyPriceList::query()->findOrFail($response->json('data.id'));
    $published = PriceList::query()->findOrFail($list->published_price_list_id);

    expect($published->currency)->toBe('CHF')->and($published->code)->toBe('FXP-EUR-CHF')->and($published->is_active)->toBeTrue();
});

it('turns the FX clause on by default only for a list priced in another currency than the company', function (): void {
    $payload = fxpListPayload(['code' => 'CHF-EUR', 'base_currency' => 'CHF', 'target_currency' => 'EUR', 'pegged_fx_rate' => '1.05']);
    unset($payload['fx_clause_enabled'], $payload['fx_clause_threshold_pct']);
    $this->postJson(FXP_API.'/price-lists', $payload)->assertCreated()->assertJsonPath('data.fx_clause_enabled', true)->assertJsonPath('data.fx_clause_threshold_pct', '2.5000');

    $domestic = fxpListPayload(['code' => 'EUR-CHF-DOM']);
    unset($domestic['fx_clause_enabled'], $domestic['fx_clause_threshold_pct']);
    $this->postJson(FXP_API.'/price-lists', $domestic)->assertCreated()->assertJsonPath('data.fx_clause_enabled', false);
});

it('validates the price list', function (): void {
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['target_currency' => 'EUR']))->assertUnprocessable()->assertJsonValidationErrors('target_currency');
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['peg_source_type' => 'BASE_PRICE_LIST']))->assertUnprocessable()->assertJsonValidationErrors('base_price_list_id');
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['pegged_fx_rate' => '0']))->assertUnprocessable()->assertJsonValidationErrors('pegged_fx_rate');
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['valid_from' => '2027-06-01', 'valid_to' => '2027-05-01']))->assertUnprocessable()->assertJsonValidationErrors('valid_to');
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['fx_clause_template_key' => 'free text']))->assertUnprocessable()->assertJsonValidationErrors('fx_clause_template_key');
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['fx_source' => 'RANDOM']))->assertUnprocessable()->assertJsonValidationErrors('fx_source');

    $this->postJson(FXP_API.'/price-lists', fxpListPayload())->assertCreated();
    $this->postJson(FXP_API.'/price-lists', fxpListPayload())->assertUnprocessable()->assertJsonPath('code', 'code_taken');
});

it('prices the products of the base price list at the pegged rate with markup and the Swiss 5 Rappen profile', function (): void {
    [$list, $first, $second] = fxpBasePeggedList($this);

    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertOk()
        ->assertJsonPath('data.created', 2)->assertJsonPath('data.updated', 0)->assertJsonPath('data.skipped_overrides', 0)->assertJsonPath('data.without_base', 0);

    $items = collect($this->getJson(FXP_API.'/price-lists/'.$list->id.'/items')->assertOk()->json('data'))->keyBy('sku');

    // 100.00 * 0.95 * 1.05 = 99.75 on the grid; 50.00 * 0.95 * 1.05 = 49.875 goes to 49.90 (half up).
    expect($items['A1']['unit_price'])->toBe('99.7500')
        ->and($items['A1']['calculated_raw_price'])->toBe('99.7500')
        ->and($items['A2']['unit_price'])->toBe('49.9000')
        ->and($items['A2']['calculated_raw_price'])->toBe('49.8750')
        ->and($items['A1']['is_manual_override'])->toBeFalse()
        ->and($items['A1']['last_synced_fx_rate'])->toBe('0.950000');
});

it('publishes the pegged prices to the standard price list quotes and orders price from', function (): void {
    [$list, $first] = fxpBasePeggedList($this);
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertOk();

    $published = (string) $list->refresh()->published_price_list_id;
    $price = PriceListItem::query()->where('price_list_id', $published)->where('product_id', $first->id)->value('price');

    expect($published)->not->toBe('')->and((float) $price)->toBe(99.75)->and(PriceListItem::query()->where('price_list_id', $published)->count())->toBe(2);
});

it('prices a cost based list from the last purchase cost, converting a foreign cost at the spot rate', function (): void {
    $euroCost = fxpProduct($this, 'C1');
    $dollarCost = fxpProduct($this, 'C2');
    fxpPurchase($this, $euroCost, '80', 'EUR');
    fxpPurchase($this, $dollarCost, '110', 'USD');
    fxpRate('EUR', 'USD', '1.10');
    $list = fxpList($this, ['peg_source_type' => 'LAST_PURCHASE_COST', 'markup_percentage' => '20']);

    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', ['product_ids' => [(string) $euroCost->id, (string) $dollarCost->id]])->assertOk()->assertJsonPath('data.created', 2);

    $prices = CurrencyPriceListItem::query()->where('currency_price_list_id', $list->id)->pluck('unit_price', 'product_id');

    // 80 EUR * 0.95 * 1.20 = 91.20; 110 USD = 100.0000 EUR (1/1.10) * 0.95 * 1.20 = 114.00.
    expect((float) $prices[$euroCost->id])->toBe(91.2)->and((float) $prices[$dollarCost->id])->toBe(114.0);
});

it('reports a product without a price base instead of inventing a price', function (): void {
    $product = fxpProduct($this, 'N1');
    $list = fxpList($this, ['peg_source_type' => 'LAST_PURCHASE_COST']);

    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', ['product_ids' => [(string) $product->id]])->assertOk()
        ->assertJsonPath('data.created', 0)->assertJsonPath('data.without_base', 1);
});

it('turns an inline price edit into a manual override that the next generation keeps', function (): void {
    [$list, $first, $second] = fxpBasePeggedList($this);
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertOk();
    $itemId = (string) CurrencyPriceListItem::query()->where('product_id', $first->id)->value('id');

    $this->putJson(FXP_API.'/price-lists/'.$list->id.'/items/'.$itemId, ['unit_price' => '105'])->assertOk()
        ->assertJsonPath('data.unit_price', '105.0000')->assertJsonPath('data.is_manual_override', true)->assertJsonPath('data.calculated_raw_price', '99.7500');

    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertOk()
        ->assertJsonPath('data.created', 0)->assertJsonPath('data.updated', 1)->assertJsonPath('data.skipped_overrides', 1);
    expect((float) CurrencyPriceListItem::query()->whereKey($itemId)->value('unit_price'))->toBe(105.0);

    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', ['overwrite_overrides' => true])->assertOk()->assertJsonPath('data.skipped_overrides', 0);
    expect((float) CurrencyPriceListItem::query()->whereKey($itemId)->value('unit_price'))->toBe(99.75);
});

it('drops a manual override on request and publishes the price again', function (): void {
    [$list, $first] = fxpBasePeggedList($this);
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertOk();
    $itemId = (string) CurrencyPriceListItem::query()->where('product_id', $first->id)->value('id');
    $this->putJson(FXP_API.'/price-lists/'.$list->id.'/items/'.$itemId, ['unit_price' => '120'])->assertOk();

    $published = (string) $list->refresh()->published_price_list_id;
    expect((float) PriceListItem::query()->where('price_list_id', $published)->where('product_id', $first->id)->value('price'))->toBe(120.0);

    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/'.$itemId.'/reset-override')->assertOk()
        ->assertJsonPath('data.unit_price', '99.7500')->assertJsonPath('data.is_manual_override', false);
    expect((float) PriceListItem::query()->where('price_list_id', $published)->where('product_id', $first->id)->value('price'))->toBe(99.75);
});

it('adds a product at a manual price once and removes it again', function (): void {
    [$list] = fxpBasePeggedList($this);
    $extra = fxpProduct($this, 'X1', '10');

    $itemId = (string) $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items', ['product_id' => (string) $extra->id, 'unit_price' => '12.34'])->assertCreated()
        ->assertJsonPath('data.is_manual_override', true)->assertJsonPath('data.unit_price', '12.3400')->json('data.id');
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items', ['product_id' => (string) $extra->id, 'unit_price' => '13'])->assertUnprocessable()->assertJsonPath('code', 'item_exists');
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items', ['product_id' => (string) $extra->id, 'unit_price' => '0'])->assertUnprocessable()->assertJsonValidationErrors('unit_price');

    $this->deleteJson(FXP_API.'/price-lists/'.$list->id.'/items/'.$itemId)->assertOk();
    expect(CurrencyPriceListItem::query()->where('currency_price_list_id', $list->id)->count())->toBe(0);
});

it('shows the live margin of every item at today\'s spot rate and the minimum margin override of an item', function (): void {
    [$list, $first] = fxpBasePeggedList($this);
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertOk();
    $itemId = (string) CurrencyPriceListItem::query()->where('product_id', $first->id)->value('id');

    $margin = fn (): array => collect($this->getJson(FXP_API.'/price-lists/'.$list->id.'/items')->json('data'))->firstWhere('sku', 'A1')['margin'];

    // Standard cost 60 CHF on a price of 99.75: (99.75 - 60) / 99.75 = 39.8496 %, above the 10 % minimum of the list.
    expect($margin())->toMatchArray(['margin_status' => 'OK', 'calculated_margin_pct' => '39.8496', 'required_min_margin_pct' => '10.0000', 'threshold_source' => 'PRICE_LIST']);

    $this->putJson(FXP_API.'/price-lists/'.$list->id.'/items/'.$itemId, ['min_margin_override_pct' => '50'])->assertOk()->assertJsonPath('data.min_margin_override_pct', '50.0000');

    expect($margin())->toMatchArray(['margin_status' => 'BREACHED', 'required_min_margin_pct' => '50.0000', 'threshold_source' => 'LINE_OVERRIDE']);
});

it('filters the price lists by currency, peg source and corridor status', function (): void {
    [$domestic] = fxpBasePeggedList($this);
    $euro = fxpList($this, ['code' => 'CHF-EUR', 'base_currency' => 'CHF', 'target_currency' => 'EUR', 'pegged_fx_rate' => '1.05']);

    $codes = static fn (string $query): array => array_column(test()->getJson(FXP_API.'/price-lists'.$query)->assertOk()->json('data'), 'code');

    expect($codes('?currency=EUR'))->toBe(['CHF-EUR'])
        ->and($codes('?peg_source=BASE_PRICE_LIST'))->toBe(['EUR-CHF'])
        ->and($codes('?search=chf-eu'))->toBe(['CHF-EUR'])
        ->and($codes('?corridor_status=IN_CORRIDOR'))->toBe(['CHF-EUR', 'EUR-CHF'])
        ->and($codes('?corridor_status=WARNING'))->toBe([]);

    $domestic->corridorRule->update(['current_breach_streak_days' => 2]);
    expect($codes('?corridor_status=WARNING'))->toBe(['EUR-CHF'])->and($codes('?corridor_status=IN_CORRIDOR'))->toBe(['CHF-EUR']);

    FxCorridorBreachProposal::query()->create([
        'currency_price_list_id' => $domestic->id, 'fx_corridor_rule_id' => $domestic->corridorRule->id, 'detected_spot_rate' => '0.98', 'reference_rate' => '0.95',
        'deviation_pct' => '3.1579', 'breach_days' => 3, 'status' => 'PENDING', 'proposed_new_fx_rate' => '0.98',
    ]);
    expect($codes('?corridor_status=BREACH_PROPOSAL_READY'))->toBe(['EUR-CHF'])->and($codes('?corridor_status=WARNING'))->toBe([]);

    $this->getJson(FXP_API.'/price-lists/'.$domestic->id)->assertOk()->assertJsonPath('data.corridor_status', 'BREACH_PROPOSAL_READY')->assertJsonPath('data.pending_proposal.proposed_new_fx_rate', '0.980000');
    expect($euro->exists)->toBeTrue();
});

it('replaces the corridor of a list and starts a fresh streak when its bounds change', function (): void {
    [$list] = fxpBasePeggedList($this);
    $list->corridorRule->update(['current_breach_streak_days' => 2, 'last_breach_direction' => 'ABOVE_UPPER']);

    $this->putJson(FXP_API.'/price-lists/'.$list->id.'/corridor', [
        'reference_fx_rate' => '0.96', 'lower_tolerance_pct' => '3', 'upper_tolerance_pct' => '4', 'consecutive_breach_days_threshold' => 5, 'auto_propose_recalculation' => true, 'is_active' => true,
    ])->assertOk()
        ->assertJsonPath('data.reference_fx_rate', '0.960000')
        ->assertJsonPath('data.lower_bound', '0.931200')
        ->assertJsonPath('data.upper_bound', '0.998400')
        ->assertJsonPath('data.current_breach_streak_days', 0)
        ->assertJsonPath('data.last_breach_direction', null);

    $this->getJson(FXP_API.'/price-lists/'.$list->id.'/corridor')->assertOk()->assertJsonPath('data.consecutive_breach_days_threshold', 5);
    $this->putJson(FXP_API.'/price-lists/'.$list->id.'/corridor', ['reference_fx_rate' => '0.96', 'lower_tolerance_pct' => '0', 'upper_tolerance_pct' => '4', 'consecutive_breach_days_threshold' => 5])
        ->assertUnprocessable()->assertJsonValidationErrors('lower_tolerance_pct');
});

it('previews the FX clause of the price list in the four PDF languages', function (): void {
    fxpSeedClauseTexts();
    [$list] = fxpBasePeggedList($this);

    $english = $this->getJson(FXP_API.'/price-lists/'.$list->id.'/clause-preview?locale=en')->assertOk();
    expect($english->json('data.title'))->toBe('Exchange rate adjustment clause')
        ->and($english->json('data.rate_line'))->toBe('1 EUR = 0.9500 CHF')
        ->and($english->json('data.source'))->toBe('SNB')
        ->and($english->json('data.threshold'))->toBe('2.5')
        ->and($english->json('data.body'))->toContain('1 EUR = 0.9500 CHF')->toContain('±2.5%')->not->toContain(':rate');

    expect($this->getJson(FXP_API.'/price-lists/'.$list->id.'/clause-preview?locale=de')->json('data.title'))->toBe('Wechselkursanpassungsklausel')
        ->and($this->getJson(FXP_API.'/price-lists/'.$list->id.'/clause-preview?locale=fr')->json('data.source'))->toBe('BNS')
        ->and($this->getJson(FXP_API.'/price-lists/'.$list->id.'/clause-preview?locale=it')->json('data.body'))->toContain('tasso di cambio di riferimento');
    $this->getJson(FXP_API.'/price-lists/'.$list->id.'/clause-preview?locale=es')->assertUnprocessable()->assertJsonValidationErrors('locale');
});

it('deletes a list with its items, corridor and published standard list', function (): void {
    [$list] = fxpBasePeggedList($this);
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertOk();
    $published = (string) $list->refresh()->published_price_list_id;

    $this->deleteJson(FXP_API.'/price-lists/'.$list->id)->assertOk();

    expect(CurrencyPriceList::query()->count())->toBe(0)
        ->and(CurrencyPriceListItem::query()->count())->toBe(0)
        ->and(PriceList::query()->whereKey($published)->exists())->toBeFalse()
        ->and(PriceListItem::query()->where('price_list_id', $published)->count())->toBe(0);
    $this->getJson(FXP_API.'/price-lists/'.$list->id)->assertNotFound();
});

it('keeps the price lists of a company away from the other companies', function (): void {
    [$list] = fxpBasePeggedList($this);
    $otherBase = treasuryInTenant($this->otherTenant, fn (): PriceList => PriceList::create(['tenant_id' => $this->otherTenant->id, 'name' => 'Other base', 'currency' => 'EUR', 'is_active' => true, 'is_default' => false, 'code' => 'OTHER']));

    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['code' => 'STOLEN', 'peg_source_type' => 'BASE_PRICE_LIST', 'base_price_list_id' => (string) $otherBase->id]))
        ->assertUnprocessable()->assertJsonValidationErrors('base_price_list_id');

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(FXP_API.'/price-lists/'.$list->id)->assertNotFound();
    $this->putJson(FXP_API.'/price-lists/'.$list->id, fxpListPayload())->assertNotFound();
    $this->getJson(FXP_API.'/price-lists/'.$list->id.'/items')->assertNotFound();
    expect($this->getJson(FXP_API.'/price-lists')->assertOk()->json('meta.total'))->toBe(0);
});

it('lets finance roles and sales managers write and the sales role only read', function (): void {
    [$list] = fxpBasePeggedList($this);

    treasuryActor($this, 'sales');
    $this->getJson(FXP_API.'/price-lists')->assertOk();
    $this->getJson(FXP_API.'/dictionary')->assertOk();
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['code' => 'DENIED']))->assertForbidden();
    $this->postJson(FXP_API.'/price-lists/'.$list->id.'/items/generate', [])->assertForbidden();

    treasuryActor($this, 'sales_manager');
    $this->postJson(FXP_API.'/price-lists', fxpListPayload(['code' => 'ALLOWED']))->assertCreated();

    treasuryActor($this, 'member');
    $this->getJson(FXP_API.'/price-lists')->assertForbidden();
});

it('serves the enumerations, the defaults and the permissions of the caller', function (): void {
    $data = $this->getJson(FXP_API.'/dictionary')->assertOk()->json('data');

    expect($data['enums']['currencies'])->toBe(['CHF', 'EUR', 'USD', 'GBP'])
        ->and($data['enums']['fx_sources'])->toBe(['SNB_BNS', 'ECB_BCE', 'ESTV_AFC', 'MANUAL'])
        ->and($data['enums']['rounding_strategies'])->toContain('SWISS_5_RAPPEN', 'PSYCHOLOGICAL_90', 'PSYCHOLOGICAL_95', 'PSYCHOLOGICAL_99', 'HALF_UP_2_DECIMALS', 'INDUSTRIAL_4_DECIMALS', 'CUSTOM_STEP')
        ->and($data['company_currency'])->toBe('CHF')
        ->and($data['defaults']['corridor_tolerance_pct'])->toBe('2.5000')
        ->and($data['permissions']['approve_margin_override'])->toBeFalse();

    treasuryActor($this, 'owner');
    expect($this->getJson(FXP_API.'/dictionary')->json('data.permissions.approve_margin_override'))->toBeTrue();
});

it('looks up the latest spot rate of a pair and refuses a pair without a recent rate', function (): void {
    fxpRate('EUR', 'CHF', '0.9500', '2027-02-26');
    fxpRate('EUR', 'CHF', '0.9400', '2027-02-26', 'ecb');

    $this->getJson(FXP_API.'/spot-rate?from=EUR&to=CHF')->assertOk()->assertJsonPath('data.rate', '0.950000')->assertJsonPath('data.source', 'snb')->assertJsonPath('data.effective_date', '2027-02-26');
    $this->getJson(FXP_API.'/spot-rate?from=EUR&to=CHF&source=ECB_BCE')->assertOk()->assertJsonPath('data.rate', '0.940000');
    $this->getJson(FXP_API.'/spot-rate?from=CHF&to=EUR&source=SNB_BNS')->assertOk()->assertJsonPath('data.rate', '1.052632')->assertJsonPath('data.path', 'inverse');
    $this->getJson(FXP_API.'/spot-rate?from=EUR&to=USD')->assertNotFound()->assertJsonPath('code', 'fx_rate_unavailable');
    $this->getJson(FXP_API.'/spot-rate?from=EUR&to=JPY')->assertUnprocessable()->assertJsonPath('code', 'currency_unsupported');
});
