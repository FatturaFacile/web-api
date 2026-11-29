<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\Warehouse;
use Database\Seeders\PoolWellnessDictionarySeeder;
use Illuminate\Database\Eloquent\Model;
use Modules\PoolWellness\Application\Contracts\VanStockGateway;
use Modules\PoolWellness\Models\Installation;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const POOL_API = '/api/v1/verticals/pool-wellness';

/**
 * Builders of the pool wellness tests (Mod 362): an Italian company, a member signed in with a role, the dictionary and the default dosing rules, and
 * installations, contracts, products and the van warehouse created through the API. The clock stands on Monday 1 March 2027 (the start of the season).
 */
function poolSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-03-01 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Piscine '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Piscine Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altre Piscine', 'legal_name' => 'Altre Piscine Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new PoolWellnessDictionarySeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function poolInstallationPayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'Villa Rossi — piscina', 'installation_type' => 'RESIDENTIAL_POOL', 'country' => 'IT', 'zone' => 'Como Nord', 'postal_code' => '22100',
        'municipality' => 'Como', 'volume_cubic_meters' => 50, 'lining_type' => 'REINFORCED_PVC', 'circulation_type' => 'SKIMMER', 'filter_media' => 'QUARTZ_SAND',
        'pump_flow_rate_m3h' => 10, 'disinfection_system' => 'LIQUID_CHLORINE', 'standard_profile' => 'NONE_PRIVATE',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function poolInstallation(object $test, array $overrides = []): Installation
{
    $id = (string) $test->postJson(POOL_API.'/installations', poolInstallationPayload($overrides))->assertCreated()->json('data.id');

    return Installation::query()->findOrFail($id);
}

/**
 * An active contract of the season 2027 for an installation.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function poolContract(object $test, Installation $installation, array $overrides = []): array
{
    return $test->postJson(POOL_API.'/contracts', array_merge([
        'installation_id' => (string) $installation->id, 'contract_type' => 'BASE_PLUS_USAGE', 'contract_tier' => 'STANDARD', 'status' => 'ACTIVE', 'season_year' => 2027,
        'starts_on' => '2027-03-01', 'ends_on' => '2027-11-30', 'price_net' => 1200, 'weekly_visits_count' => 4, 'visit_frequency' => 'WEEKLY',
    ], $overrides))->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function poolProduct(object $test, array $overrides = []): Product
{
    return Product::query()->create(array_merge([
        'tenant_id' => $test->tenant->id, 'name' => 'pH Minus granulare', 'sku' => 'PHM-'.strtoupper(substr(md5((string) microtime(true)), 0, 6)), 'tax_rate' => 22,
        'sale_price' => 6.5, 'cost_price' => 3.2, 'track_inventory' => true,
    ], $overrides));
}

function poolVan(object $test): Warehouse
{
    return Warehouse::query()->create(['tenant_id' => $test->tenant->id, 'code' => 'VAN-1', 'name' => 'Furgone 1']);
}

function poolOwner(object $test, string $name): Contact
{
    return Contact::factory()->create(['tenant_id' => $test->tenant->id, 'company_name' => $name, 'country' => 'IT']);
}

/**
 * A van stock gateway that records what the visit deducted instead of writing the ERP stock ledger.
 */
function poolFakeVanStock(): object
{
    $gateway = new class implements VanStockGateway
    {
        /** @var list<array{product: string, quantity: float, warehouse: string, reference: string, cost: float}> */
        public array $deductions = [];

        public function deduct(string $productId, float $quantity, string $warehouseId, Model $reference, float $unitCost, string $note): bool
        {
            $this->deductions[] = ['product' => $productId, 'quantity' => $quantity, 'warehouse' => $warehouseId, 'reference' => (string) $reference->getKey(), 'cost' => $unitCost];

            return true;
        }
    };
    app()->instance(VanStockGateway::class, $gateway);

    return $gateway;
}

/**
 * The readings of a sound water sample of a private pool.
 *
 * @param  array<string, float|int>  $overrides
 * @return array<string, float|int>
 */
function poolReadings(array $overrides = []): array
{
    return array_merge([
        'ph' => 7.2, 'free_chlorine_mg_l' => 1.1, 'total_chlorine_mg_l' => 1.3, 'cyanuric_acid_mg_l' => 40, 'total_alkalinity_tac_mg_l' => 100,
        'calcium_hardness_th_mg_l' => 250, 'water_temperature_celsius' => 28,
    ], $overrides);
}
