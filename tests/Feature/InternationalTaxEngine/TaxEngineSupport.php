<?php

declare(strict_types=1);

use App\Models\Tenant;
use Database\Seeders\TaxEngineReferenceDataSeeder;
use Illuminate\Testing\TestResponse;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const TE_API = '/api/v1/tax-engine';

/**
 * Builders of the tax engine tests (Mod 184): an Italian company with a VAT number, the global reference data (Swiss and EU-27 rates, decision matrix,
 * dictionary), an accountant signed in. The clock stands on Wednesday 15 April 2026.
 */
function teSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2026-04-15 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Export Srl '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Export Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Srl', 'legal_name' => 'Altra Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new TaxEngineReferenceDataSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * Facts of a line: an Italian seller and a private consumer in Germany unless overridden.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function tePayload(array $overrides = []): array
{
    return $overrides + [
        'seller_country' => 'IT',
        'ship_to_country' => 'DE',
        'buyer_type' => 'B2C_PrivateConsumer',
        'product_tax_group' => 'StandardGoods',
        'net_amount' => 1000,
        'currency' => 'EUR',
        'invoice_date' => '2026-02-10',
    ];
}

/**
 * A posted cross-border line for the ledger.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function teTransaction(string $number, array $overrides = []): array
{
    return tePayload($overrides) + ['document_number' => $number];
}

/**
 * @param  array<string, mixed>  $overrides
 */
function teRecord(object $test, string $number, array $overrides = []): TestResponse
{
    return $test->postJson(TE_API.'/transactions', teTransaction($number, $overrides))->assertCreated();
}
