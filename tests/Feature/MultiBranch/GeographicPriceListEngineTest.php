<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Testing\TestResponse;
use Modules\InternationalTaxEngine\Models\ExchangeRate;
use Modules\Invoicing\Models\SalesPriceList;
use Modules\Invoicing\Models\SalesPriceListItem;
use Modules\MultiBranch\Models\GeographicPriceListItemOverride;
use Modules\MultiBranch\Models\GeographicRegionalPriceList;

require_once __DIR__.'/MultiBranchSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mbSetUp($this, 'admin', 'CH');
    $this->product = mbProduct($this->tenant, 'GEO-1', 100.0);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function mbGeoList(object $test, string $code, array $overrides = []): GeographicRegionalPriceList
{
    return GeographicRegionalPriceList::create($overrides + [
        'tenant_id' => $test->tenant->id,
        'code' => $code,
        'name' => 'Listino '.$code,
        'currency_code' => 'CHF',
        'region_canton_or_branch_list' => ['cantons' => ['TI']],
        'regional_markup_or_discount_pct' => 5,
        'transport_zone_surcharge_type' => 'Fixed',
        'transport_zone_surcharge_value' => 0,
        'priority' => 100,
        'is_active' => true,
    ]);
}

/**
 * @param  array<string, mixed>  $payload
 */
function mbResolve(object $test, array $payload): TestResponse
{
    return $test->postJson(MB_API.'/geo-price-lists/resolve-price', $payload + ['product_id' => (string) $test->product->id, 'quantity' => 2, 'date' => '2026-06-15']);
}

test('the list of the destination canton prices the product with the regional markup and the fixed surcharge', function (): void {
    mbGeoList($this, 'TI', ['transport_zone_surcharge_value' => 9.5]);
    mbGeoList($this, 'ZH', ['region_canton_or_branch_list' => ['cantons' => ['ZH']], 'regional_markup_or_discount_pct' => -10]);

    mbResolve($this, ['canton' => 'ti'])->assertOk()
        ->assertJsonPath('data.price_list_code', 'TI')
        ->assertJsonPath('data.source', 'base_price_list_markup')
        ->assertJsonPath('data.unit_price', 105)
        ->assertJsonPath('data.line_subtotal', 210)
        ->assertJsonPath('data.transport_surcharge', 9.5)
        ->assertJsonPath('data.line_total', 219.5);

    // A discount of 10% for Zurich.
    mbResolve($this, ['canton' => 'ZH'])->assertOk()->assertJsonPath('data.price_list_code', 'ZH')->assertJsonPath('data.unit_price', 90);
});

test('a specific item price of the list wins over the markup of the base price, for the quantity reached', function (): void {
    $list = mbGeoList($this, 'TI');
    GeographicPriceListItemOverride::create(['tenant_id' => $this->tenant->id, 'geo_price_list_id' => $list->id, 'product_id' => $this->product->id, 'override_unit_price' => 98, 'min_quantity' => 1]);
    GeographicPriceListItemOverride::create(['tenant_id' => $this->tenant->id, 'geo_price_list_id' => $list->id, 'product_id' => $this->product->id, 'override_unit_price' => 90, 'min_quantity' => 10]);

    mbResolve($this, ['canton' => 'TI', 'quantity' => 2])->assertOk()->assertJsonPath('data.source', 'item_override')->assertJsonPath('data.unit_price', 98);
    mbResolve($this, ['canton' => 'TI', 'quantity' => 10])->assertOk()->assertJsonPath('data.unit_price', 90)->assertJsonPath('data.line_total', 900);
});

test('the priority decides between two lists of the same zone and the validity window excludes a list', function (): void {
    mbGeoList($this, 'LOW', ['priority' => 200, 'regional_markup_or_discount_pct' => 20]);
    mbGeoList($this, 'HIGH', ['priority' => 10, 'regional_markup_or_discount_pct' => 1]);
    mbGeoList($this, 'EXPIRED', ['priority' => 1, 'valid_to' => '2026-01-31']);
    mbGeoList($this, 'FUTURE', ['priority' => 1, 'valid_from' => '2026-12-01']);
    mbGeoList($this, 'OFF', ['priority' => 1, 'is_active' => false]);

    mbResolve($this, ['canton' => 'TI'])->assertOk()->assertJsonPath('data.price_list_code', 'HIGH')->assertJsonPath('data.unit_price', 101);
});

test('with the same priority the more specific zone wins: branch, then canton, then country', function (): void {
    $branch = mbBranch($this->tenant, 'TI-LUG', ['canton_code' => 'TI', 'bur_ree_establishment_id' => '12345678', 'zefix_branch_uid' => 'CHE-123.456.789']);
    mbGeoList($this, 'COUNTRY', ['region_canton_or_branch_list' => ['countries' => ['CH']], 'regional_markup_or_discount_pct' => 1]);
    mbGeoList($this, 'CANTON', ['regional_markup_or_discount_pct' => 2]);
    mbGeoList($this, 'BRANCH', ['region_canton_or_branch_list' => ['branch_ids' => [(string) $branch->id]], 'regional_markup_or_discount_pct' => 3]);

    mbResolve($this, ['country' => 'CH', 'canton' => 'TI', 'branch_id' => (string) $branch->id])->assertOk()->assertJsonPath('data.price_list_code', 'BRANCH');
    mbResolve($this, ['country' => 'CH', 'canton' => 'TI'])->assertOk()->assertJsonPath('data.price_list_code', 'CANTON');
    mbResolve($this, ['country' => 'CH', 'canton' => 'GE'])->assertOk()->assertJsonPath('data.price_list_code', 'COUNTRY');
});

test('the default list of the emitting branch is used when no zone matches the destination', function (): void {
    $list = mbGeoList($this, 'DEFAULT', ['region_canton_or_branch_list' => ['cantons' => ['VS']]]);
    $branch = mbBranch($this->tenant, 'GE-GEN', ['default_geo_price_list_id' => $list->id]);

    mbResolve($this, ['canton' => 'GE', 'branch_id' => (string) $branch->id])->assertOk()->assertJsonPath('data.price_list_code', 'DEFAULT');
    mbResolve($this, ['canton' => 'GE'])->assertNotFound()->assertJsonPath('code', 'price_list_not_found');
});

test('the surcharge can be a percentage of the line or depend on the weight of the line', function (): void {
    mbGeoList($this, 'PCT', ['region_canton_or_branch_list' => ['cantons' => ['GR']], 'regional_markup_or_discount_pct' => 0, 'transport_zone_surcharge_type' => 'Percentage', 'transport_zone_surcharge_value' => 3]);
    mbGeoList($this, 'KG', ['region_canton_or_branch_list' => ['cantons' => ['VS']], 'regional_markup_or_discount_pct' => 0, 'transport_zone_surcharge_type' => 'PerWeightTier', 'transport_zone_weight_tiers' => [['up_to_kg' => 10, 'amount' => 7], ['up_to_kg' => null, 'amount' => 25]]]);

    mbResolve($this, ['canton' => 'GR'])->assertOk()->assertJsonPath('data.transport_surcharge', 6)->assertJsonPath('data.line_total', 206);
    mbResolve($this, ['canton' => 'VS', 'weight_kg' => 8])->assertOk()->assertJsonPath('data.transport_surcharge', 7);
    mbResolve($this, ['canton' => 'VS', 'weight_kg' => 80])->assertOk()->assertJsonPath('data.transport_surcharge', 25);
});

test('the base price list of the list is the source of the base price, in its own currency', function (): void {
    $base = SalesPriceList::create(['tenant_id' => $this->tenant->id, 'name' => 'Base CHF', 'currency' => 'CHF', 'is_active' => true]);
    SalesPriceListItem::create(['tenant_id' => $this->tenant->id, 'price_list_id' => $base->id, 'product_id' => $this->product->id, 'price' => 40, 'min_quantity' => 1]);
    SalesPriceListItem::create(['tenant_id' => $this->tenant->id, 'price_list_id' => $base->id, 'product_id' => $this->product->id, 'price' => 35, 'min_quantity' => 5]);
    mbGeoList($this, 'TI', ['base_price_list_id' => $base->id, 'regional_markup_or_discount_pct' => 10]);

    mbResolve($this, ['canton' => 'TI', 'quantity' => 1])->assertOk()->assertJsonPath('data.base_unit_price', 40)->assertJsonPath('data.unit_price', 44);
    mbResolve($this, ['canton' => 'TI', 'quantity' => 5])->assertOk()->assertJsonPath('data.base_unit_price', 35)->assertJsonPath('data.unit_price', 38.5);
});

test('a price in EUR is converted to CHF with the euro reference rates of the day, and refused without a rate', function (): void {
    $base = SalesPriceList::create(['tenant_id' => $this->tenant->id, 'name' => 'Base EUR', 'currency' => 'EUR', 'is_active' => true]);
    SalesPriceListItem::create(['tenant_id' => $this->tenant->id, 'price_list_id' => $base->id, 'product_id' => $this->product->id, 'price' => 100, 'min_quantity' => 1]);
    mbGeoList($this, 'TI', ['base_price_list_id' => $base->id, 'regional_markup_or_discount_pct' => 0]);

    mbResolve($this, ['canton' => 'TI', 'quantity' => 1])->assertStatus(422)->assertJsonPath('code', 'exchange_rate_missing');

    // 0.95 CHF for one euro.
    ExchangeRate::create(['tenant_id' => $this->tenant->id, 'rate_date' => '2026-06-14', 'currency' => 'CHF', 'rate_per_eur' => '0.950000']);

    mbResolve($this, ['canton' => 'TI', 'quantity' => 1])->assertOk()->assertJsonPath('data.currency', 'CHF')->assertJsonPath('data.unit_price', 95);
});

test('the list is managed through the API: zones are normalised, overrides replaced, validity checked', function (): void {
    $payload = [
        'code' => 'ti-lug',
        'name' => 'Ticino',
        'currency_code' => 'CHF',
        'region_canton_or_branch_list' => ['cantons' => ['ti', 'gr']],
        'regional_markup_or_discount_pct' => -3.5,
        'transport_zone_surcharge_type' => 'Fixed',
        'transport_zone_surcharge_value' => 12,
        'overrides' => [['product_id' => (string) $this->product->id, 'override_unit_price' => 80, 'min_quantity' => 1]],
    ];

    $id = $this->postJson(MB_API.'/geo-price-lists', $payload)->assertCreated()
        ->assertJsonPath('data.code', 'TI-LUG')
        ->assertJsonPath('data.region_canton_or_branch_list.cantons', ['TI', 'GR'])
        ->assertJsonPath('data.overrides_count', 1)
        ->json('data.id');

    $this->putJson(MB_API.'/geo-price-lists/'.$id.'/overrides', ['overrides' => [
        ['product_id' => (string) $this->product->id, 'override_unit_price' => 75, 'min_quantity' => 1],
        ['product_id' => (string) $this->product->id, 'override_unit_price' => 70, 'min_quantity' => 20],
    ]])->assertOk()->assertJsonPath('data.overrides_count', 2);

    $this->putJson(MB_API.'/geo-price-lists/'.$id.'/overrides', ['overrides' => [
        ['product_id' => (string) $this->product->id, 'override_unit_price' => 75],
        ['product_id' => (string) $this->product->id, 'override_unit_price' => 74],
    ]])->assertStatus(422);

    $this->putJson(MB_API.'/geo-price-lists/'.$id, ['valid_from' => '2026-05-01', 'valid_to' => '2026-04-01'])->assertStatus(422)->assertJsonValidationErrors('valid_to');
    $this->postJson(MB_API.'/geo-price-lists', ['code' => 'KG', 'transport_zone_surcharge_type' => 'PerWeightTier'] + $payload)->assertStatus(422)->assertJsonValidationErrors('transport_zone_weight_tiers');
    $this->postJson(MB_API.'/geo-price-lists', $payload)->assertStatus(422)->assertJsonValidationErrors('code');

    $this->getJson(MB_API.'/geo-price-lists/'.$id)->assertOk()->assertJsonCount(2, 'data.overrides');
    $this->deleteJson(MB_API.'/geo-price-lists/'.$id)->assertOk();
    $this->getJson(MB_API.'/geo-price-lists/'.$id)->assertNotFound();
});

test('a price list that is the default of a branch cannot be deleted', function (): void {
    $list = mbGeoList($this, 'DEFAULT');
    mbBranch($this->tenant, 'TI-LUG', ['default_geo_price_list_id' => $list->id]);

    $this->deleteJson(MB_API.'/geo-price-lists/'.$list->id)->assertStatus(409)->assertJsonPath('code', 'price_list_in_use');
});
