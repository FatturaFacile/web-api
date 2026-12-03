<?php

declare(strict_types=1);

use App\Models\ExchangeRate;
use App\Models\PriceList;
use App\Models\PriceListItem;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\Translation;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Database\Seeders\DefaultRoundingProfilesSeeder;
use Database\Seeders\Translations\MultiCurrencyPricingCatalogTranslations;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceList;
use Modules\DynamicMultiCurrencyPricing\Models\FxCorridorRule;
use Modules\DynamicMultiCurrencyPricing\Models\RoundingProfile;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const FXP_API = '/api/v1/fx-pricing';

/**
 * Builders of the dynamic multi-currency pricing tests (Issue #455): a Swiss company (CHF), another company, the shipped rounding profiles, a user
 * signed in with a role, daily spot rates, base price lists, products with a purchase cost in a foreign currency and currency price lists driven
 * through the API. The clock stands on Monday 1 March 2027.
 */
function fxpSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-03-01 09:00:00');
    $test->tenant = Tenant::create(['name' => 'Alfa SA '.Str::random(4), 'legal_name' => 'Alfa SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Beta Srl '.Str::random(4), 'legal_name' => 'Beta Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new DefaultRoundingProfilesSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * A daily rate of the platform table: 1 `$from` = `$rate` `$to`, published by `$source` (snb, ecb, estv, manual).
 */
function fxpRate(string $from, string $to, string $rate, string $date = '2027-03-01', string $source = 'snb'): ExchangeRate
{
    return app(TenantContext::class)->runWithoutTenant(
        static fn (): ExchangeRate => ExchangeRate::createGlobal(['source' => $from, 'target' => $to, 'rate' => $rate, 'effective_date' => $date, 'rate_source' => $source, 'rate_type' => 'mid']),
    );
}

function fxpProduct(object $test, string $sku, string $cost = '0', string $sale = '100'): Product
{
    return Product::create(['id' => (string) Str::uuid7(), 'tenant_id' => $test->tenant->id, 'sku' => $sku, 'name' => 'Product '.$sku, 'cost_price' => $cost, 'sale_price' => $sale, 'tax_rate' => 8.1]);
}

/**
 * A placed purchase order line: the latest purchase cost of the product, in the currency of the order.
 */
function fxpPurchase(object $test, Product $product, string $price, string $currency, ?string $date = null): void
{
    $supplier = tfrCustomer((string) $test->tenant->id, 'Supplier '.Str::random(4));
    $orderId = (string) Str::uuid7();
    $now = now();

    DB::table('purchase_orders')->insert([
        'id' => $orderId, 'tenant_id' => $test->tenant->id, 'supplier_id' => $supplier->id, 'order_number' => 'PO-'.Str::random(6),
        'date' => $date ?? $now->toDateString(), 'status' => 'confirmed', 'currency' => $currency, 'created_at' => $now, 'updated_at' => $now,
    ]);
    DB::table('purchase_order_items')->insert([
        'id' => (string) Str::uuid7(), 'purchase_order_id' => $orderId, 'product_id' => $product->id, 'description' => 'Line', 'unit_price' => $price,
        'created_at' => $now, 'updated_at' => $now,
    ]);
}

/**
 * A standard price list of the company with the price of products in its currency.
 *
 * @param  array<string, string>  $prices  product id => price
 */
function fxpBaseList(object $test, string $currency, array $prices, string $name = 'Base list'): PriceList
{
    $list = PriceList::create(['tenant_id' => $test->tenant->id, 'name' => $name.' '.$currency, 'currency' => $currency, 'is_active' => true, 'is_default' => false, 'code' => 'BASE-'.$currency.'-'.Str::random(3)]);

    foreach ($prices as $productId => $price) {
        PriceListItem::create(['price_list_id' => $list->id, 'product_id' => $productId, 'price' => $price, 'min_quantity' => 1]);
    }

    return $list;
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function fxpListPayload(array $overrides = []): array
{
    return array_merge([
        'code' => 'EUR-CHF', 'name' => 'EUR to CHF', 'peg_source_type' => 'LAST_PURCHASE_COST', 'base_currency' => 'EUR', 'target_currency' => 'CHF',
        'pegged_fx_rate' => '0.95', 'fx_source' => 'SNB_BNS', 'markup_percentage' => '5', 'min_margin_percentage' => '10', 'fx_clause_enabled' => true,
        'fx_clause_threshold_pct' => '2.5',
    ], $overrides);
}

function fxpProfile(string $code): RoundingProfile
{
    return RoundingProfile::query()->where('code', $code)->whereNull('tenant_id')->firstOrFail();
}

/**
 * A currency price list created through the API (with the Swiss 5 Rappen profile of the shipped ones unless another is given).
 *
 * @param  array<string, mixed>  $overrides
 */
function fxpList(object $test, array $overrides = []): CurrencyPriceList
{
    $payload = fxpListPayload(array_merge(['rounding_profile_id' => (string) fxpProfile('CHF_5_RAPPEN')->id], $overrides));
    $id = (string) $test->postJson(FXP_API.'/price-lists', $payload)->assertCreated()->json('data.id');

    return CurrencyPriceList::query()->with('corridorRule')->findOrFail($id);
}

/**
 * Tighten the corridor of a list for the monitoring tests: reference 0.95, tolerance 2.5 % each side, three days to a proposal.
 */
function fxpCorridor(CurrencyPriceList $list, string $reference = '0.95', int $days = 3): FxCorridorRule
{
    $rule = $list->corridorRule ?? FxCorridorRule::query()->where('currency_price_list_id', $list->id)->firstOrFail();
    $rule->update(['reference_fx_rate' => $reference, 'lower_tolerance_pct' => '2.5', 'upper_tolerance_pct' => '2.5', 'consecutive_breach_days_threshold' => $days, 'current_breach_streak_days' => 0, 'last_breach_direction' => null, 'last_evaluated_rate_date' => null]);

    return $rule->refresh();
}

/**
 * A user of the company with a role and optional pivot permissions (the session stays on the current actor).
 *
 * @param  list<string>  $permissions
 */
function fxpUser(object $test, string $role, array $permissions = []): User
{
    $user = User::create(['name' => ucfirst($role), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($test->tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode($permissions)]);

    return $user;
}

/**
 * Store the FX clause texts the quote PDF reads (the API seeds them with the frontend dictionaries).
 */
function fxpSeedClauseTexts(): void
{
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        foreach (MultiCurrencyPricingCatalogTranslations::all($locale) as $key => $value) {
            if (! str_starts_with($key, 'PDF.QUOTE.FX_CLAUSE.')) {
                continue;
            }

            app(TenantContext::class)->runWithoutTenant(
                static fn (): Translation => Translation::createGlobal(['locale' => $locale, 'group' => 'PDF', 'key' => $key, 'value' => $value]),
            );
        }
    }
}

function fxpDay(string $date): CarbonInterface
{
    return CarbonImmutable::parse($date)->startOfDay();
}
