<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Quote;
use App\Models\Tenant;
use Database\Seeders\CuttingOptimizerDictionarySeeder;
use Modules\CuttingOptimizer\Models\OptimizationJob;
use Modules\CuttingOptimizer\Models\RemnantLot;
use Modules\CuttingOptimizer\Models\StockProfile;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const CUT_API = '/api/v1/manufacturing';
const CUT_WMS = '/api/v1/wms/reusable-remnants';

/**
 * Builders of the cutting optimizer tests (Mod 359): two companies, a member signed in with a role on the first one and the dictionary seeded.
 */
function cutSetUp(object $test, string $role = 'accountant'): void
{
    $test->tenant = Tenant::create(['name' => 'Serramenti '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Serramenti Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->otherTenant = Tenant::create(['name' => 'Altro Taglio', 'legal_name' => 'Altro Taglio Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new CuttingOptimizerDictionarySeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function cutProfile(object $test, array $overrides = []): StockProfile
{
    $id = (string) $test->postJson(CUT_API.'/cutting-stock-profiles', array_merge([
        'code' => 'ALU-6000', 'name' => 'Aluminium profile 6 m', 'kind' => 'LINEAR', 'material' => 'Aluminium', 'alloy' => '6060', 'thickness_mm' => 3,
        'length_mm' => 6000, 'width_mm' => 40, 'unit_cost' => 60,
    ], $overrides))->assertCreated()->json('data.id');

    return StockProfile::query()->findOrFail($id);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function cutRemnant(object $test, array $overrides = []): RemnantLot
{
    $id = (string) $test->postJson(CUT_WMS, array_merge([
        'kind' => 'LINEAR', 'material' => 'Aluminium', 'alloy' => '6060', 'length_mm' => 2500, 'width_mm' => 40, 'thickness_mm' => 3, 'location' => 'RACK-A1', 'unit_cost' => 25,
    ], $overrides))->assertCreated()->json('data.id');

    return RemnantLot::query()->findOrFail($id);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function cutJobPayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'Window frames', 'optimization_type' => '1D_Linear', 'material' => 'Aluminium', 'alloy' => '6060', 'thickness_mm' => 3,
        'blade_kerf_mm' => 3, 'head_trim_mm' => 5, 'tail_trim_mm' => 5, 'clamp_grip_mm' => 0,
        'min_reusable_remnant_length_mm' => 800, 'remnant_priority_enabled' => true,
    ], $overrides);
}

/**
 * @param  list<array<string, mixed>>  $items
 * @param  array<string, mixed>  $overrides
 */
function cutJob(object $test, array $items = [], array $overrides = []): OptimizationJob
{
    $payload = cutJobPayload($overrides);

    if ($items !== []) {
        $payload['demand_items'] = $items;
    }

    $id = (string) $test->postJson(CUT_API.'/cutting-jobs', $payload)->assertCreated()->json('data.id');

    return OptimizationJob::query()->findOrFail($id);
}

/**
 * @return list<array<string, mixed>>
 */
function cutBarItems(): array
{
    return [
        ['label' => 'Frame sill', 'quantity' => 2, 'length_mm' => 2400, 'width_mm' => 40, 'assembly_position' => 'A1', 'customer_reference' => 'Rossi'],
        ['label' => 'Frame jamb', 'quantity' => 2, 'length_mm' => 1000, 'width_mm' => 40, 'assembly_position' => 'A2', 'customer_reference' => 'Rossi'],
    ];
}

function cutQuote(Tenant $tenant, string $number = 'Q-2027-001'): Quote
{
    $contact = Contact::factory()->create(['tenant_id' => $tenant->id, 'company_name' => 'Cliente Quote', 'country' => 'IT']);
    $quote = new Quote;
    $quote->forceFill(['tenant_id' => $tenant->id, 'contact_id' => $contact->id, 'quote_number' => $number, 'date' => '2027-01-18'])->save();

    return $quote;
}
