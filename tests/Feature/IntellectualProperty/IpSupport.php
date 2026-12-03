<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\IntellectualProperty\Models\IpFamily;
use Modules\IntellectualProperty\Models\IpLicensingAgreement;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const IP_API = '/api/v1/ip';

/**
 * Builders of the intellectual property tests (Mod 384): an Italian company with a signed in accountant, a second company for the isolation checks, families,
 * filings, products with posted sales and licensing agreements driven through the API. The clock stands on 15 January 2027.
 */
function ipSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-15 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Valvola Srl '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Valvola Srl', 'country' => 'IT', 'default_currency' => 'EUR', 'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Srl', 'legal_name' => 'Altra Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ipFamilyPayload(array $overrides = []): array
{
    return array_merge([
        'title' => 'Adaptive thermal valve', 'ip_type' => 'PATENT', 'status' => 'FILED', 'earliest_priority_date' => '2024-03-15', 'priority_country_code' => 'CH',
        'priority_application_number' => 'CH000123/2024',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ipFamily(object $test, array $overrides = []): IpFamily
{
    $id = (string) $test->postJson(IP_API.'/families', ipFamilyPayload($overrides))->assertCreated()->json('data.id');

    return IpFamily::query()->findOrFail($id);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ipFilingPayload(array $overrides = []): array
{
    return array_merge(['jurisdiction_office' => 'EPO', 'country_code' => 'EP', 'application_number' => 'EP24160001.4', 'filing_date' => '2025-03-10'], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ipFiling(object $test, string $familyId, array $overrides = []): string
{
    return (string) $test->postJson(IP_API.'/families/'.$familyId.'/filings', ipFilingPayload($overrides))->assertCreated()->json('data.id');
}

function ipContact(Tenant $tenant, string $country = 'DE'): Contact
{
    return treasuryInTenant($tenant, fn (): Contact => Contact::factory()->create(['tenant_id' => $tenant->id, 'first_name' => 'Licensee', 'last_name' => 'GmbH', 'country' => $country]));
}

function ipProduct(Tenant $tenant, string $sku): Product
{
    return treasuryInTenant($tenant, fn (): Product => Product::create(['tenant_id' => $tenant->id, 'sku' => $sku, 'name' => 'Valve '.$sku, 'sale_price' => 100, 'tax_rate' => 0, 'cost_price' => 40]));
}

/**
 * A posted invoice (or credit note) with one line of a product, written straight to the tables so the sales observers stay out of the way.
 */
function ipPostedSale(Tenant $tenant, Contact $customer, Product $product, string $date, float $quantity, float $unitPrice, float $lineTotal, string $type = 'standard', string $currency = 'EUR'): void
{
    $invoiceId = (string) Str::uuid7();
    DB::table('invoices')->insert([
        'id' => $invoiceId, 'tenant_id' => $tenant->id, 'contact_id' => $customer->id, 'invoice_type' => $type, 'invoice_number' => 'T-'.substr($invoiceId, -8), 'date' => $date,
        'currency' => $currency, 'status' => 'posted', 'created_at' => now(), 'updated_at' => now(),
    ]);
    DB::table('invoice_items')->insert([
        'id' => (string) Str::uuid7(), 'invoice_id' => $invoiceId, 'tenant_id' => $tenant->id, 'product_id' => $product->id, 'description' => 'Valve', 'quantity' => $quantity,
        'unit_price' => $unitPrice, 'tax_rate' => 0, 'line_total' => $lineTotal, 'created_at' => now(), 'updated_at' => now(),
    ]);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ipAgreementPayload(string $counterpartyId, array $overrides = []): array
{
    return array_merge([
        'title' => 'Valve license', 'direction' => 'LICENSING_OUT', 'counterparty_id' => $counterpartyId, 'exclusivity' => 'EXCLUSIVE', 'effective_date' => '2027-01-01',
        'expiration_date' => '2030-12-31', 'royalty_basis' => 'NET_SALES_PERCENTAGE', 'tier_mode' => 'PROGRESSIVE',
        'royalty_rate_tiers' => [['min' => 0, 'max' => null, 'rate_percent' => 5.0, 'fixed_unit_amount' => null]], 'deductible_items_config' => ['returns' => true, 'unconditional_discounts' => true],
        'billing_frequency' => 'QUARTERLY', 'withholding_tax_regime' => 'CDI_CH_IT_5_PERCENT', 'currency' => 'EUR', 'territory_codes' => ['DE'],
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function ipAgreement(object $test, string $counterpartyId, array $overrides = [], bool $activate = true): IpLicensingAgreement
{
    $id = (string) $test->postJson(IP_API.'/agreements', ipAgreementPayload($counterpartyId, $overrides))->assertCreated()->json('data.id');

    if ($activate) {
        $test->postJson(IP_API.'/agreements/'.$id.'/status', ['status' => 'ACTIVE'])->assertOk();
    }

    return IpLicensingAgreement::query()->findOrFail($id);
}
