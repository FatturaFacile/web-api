<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

const GC_API = '/api/v1/group-consolidation';

/**
 * Two companies and the users of the first: owner (writes), accountant, read-only accountant (reads) and member (no access to the module).
 */
function gcSetUp(object $test): void
{
    $test->tenant = Tenant::create(['name' => 'Holding SA', 'legal_name' => 'Holding SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Altra Holding', 'legal_name' => 'Altra Holding SpA', 'country' => 'IT', 'default_currency' => 'EUR']);
    app(TenantContext::class)->setTenant($test->tenant);

    $test->owner = gcUser($test->tenant, 'owner');
    $test->accountant = gcUser($test->tenant, 'accountant');
    $test->reader = gcUser($test->tenant, 'accountant_readonly');
    $test->member = gcUser($test->tenant, 'member');
    $test->outsider = gcUser($test->otherTenant, 'owner');

    gcActAs($test, $test->owner);
}

function gcUser(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::uuid().'@example.test', 'password' => 'secret123']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);

    return $user;
}

function gcActAs(object $test, User $user, ?Tenant $tenant = null): void
{
    $tenant ??= $test->tenant;
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', $tenant->id);
    app(TenantContext::class)->setTenant($tenant);
}

/**
 * Creates a perimeter of 2025 in Swiss francs through the API and returns its id.
 *
 * @param  array<string, mixed>  $overrides
 */
function gcPerimeter(object $test, array $overrides = []): string
{
    return (string) $test->postJson(GC_API.'/perimeters', array_merge([
        'code' => 'GC-2025',
        'name' => 'Group 2025',
        'presentation_currency' => 'CHF',
        'accounting_standard' => 'oic_17',
        'fiscal_year' => 2025,
        'period_start' => '2025-01-01',
        'period_end' => '2025-12-31',
        'fx_tolerance' => 5,
        'in_transit_tolerance' => 50,
    ], $overrides))->assertCreated()->json('data.id');
}

/**
 * Adds a node to a perimeter and returns its id.
 *
 * @param  array<string, mixed>  $overrides
 */
function gcNodeApi(object $test, string $perimeterId, string $code, array $overrides = []): string
{
    return (string) $test->postJson(GC_API."/perimeters/{$perimeterId}/nodes", array_merge([
        'parent_node_id' => null,
        'code' => $code,
        'name' => 'Entity '.$code,
        'country' => 'CH',
        'functional_currency' => 'CHF',
        'tax_rate_pct' => 12,
    ], $overrides))->assertCreated()->json('data.id');
}

/**
 * Uploads a JSON reporting package for a node.
 *
 * @param  list<array<string, mixed>>  $lines
 */
function gcUpload(object $test, string $nodeId, array $lines, string $name = 'package.json')
{
    $file = UploadedFile::fake()->createWithContent($name, (string) json_encode(['lines' => $lines]));

    return $test->post(GC_API."/nodes/{$nodeId}/package/import", ['file' => $file], ['Accept' => 'application/json']);
}

/**
 * @return list<array<string, mixed>>
 */
function gcHoldingPackage(): array
{
    return [
        ['account_code' => '1000', 'account_name' => 'Cash', 'nature' => 'asset', 'debit' => 500, 'credit' => 0, 'opening_balance' => 400],
        ['account_code' => '1110', 'account_name' => 'Intercompany receivable', 'nature' => 'asset', 'debit' => 1000, 'credit' => 0, 'counterparty' => 'S', 'ic_tag' => 'ic_receivable'],
        ['account_code' => '1200', 'account_name' => 'Inventory', 'nature' => 'asset', 'debit' => 300, 'credit' => 0],
        ['account_code' => '1600', 'account_name' => 'Investment in S', 'nature' => 'asset', 'debit' => 900, 'credit' => 0],
        ['account_code' => '3000', 'account_name' => 'Share capital', 'nature' => 'equity', 'debit' => 0, 'credit' => 2700],
        ['account_code' => '4000', 'account_name' => 'Revenue', 'nature' => 'revenue', 'debit' => 0, 'credit' => 500],
        ['account_code' => '5000', 'account_name' => 'Cost of sales', 'nature' => 'expense', 'debit' => 500, 'credit' => 0],
    ];
}

/**
 * @return list<array<string, mixed>>
 */
function gcSubsidiaryPackage(): array
{
    return [
        ['account_code' => '1000', 'account_name' => 'Cash', 'nature' => 'asset', 'debit' => 1800, 'credit' => 0, 'opening_balance' => 700],
        ['account_code' => '1200', 'account_name' => 'Inventory', 'nature' => 'asset', 'debit' => 400, 'credit' => 0],
        ['account_code' => '2010', 'account_name' => 'Intercompany payable', 'nature' => 'liability', 'debit' => 0, 'credit' => 1050, 'counterparty' => 'H', 'ic_tag' => 'ic_payable'],
        ['account_code' => '3000', 'account_name' => 'Share capital', 'nature' => 'equity', 'debit' => 0, 'credit' => 100],
        ['account_code' => '3200', 'account_name' => 'Retained earnings', 'nature' => 'equity', 'debit' => 0, 'credit' => 900],
        ['account_code' => '4000', 'account_name' => 'Revenue', 'nature' => 'revenue', 'debit' => 0, 'credit' => 600],
        ['account_code' => '5200', 'account_name' => 'Operating costs', 'nature' => 'expense', 'debit' => 450, 'credit' => 0],
    ];
}

/**
 * A complete group ready to run: a CHF holding and an EUR subsidiary held at 85% from 2025-01-01, packages, exchange rates and one unrealized profit lot.
 *
 * @return array{perimeter: string, holding: string, subsidiary: string}
 */
function gcScenario(object $test): array
{
    $perimeter = gcPerimeter($test);
    $holding = gcNodeApi($test, $perimeter, 'H', ['name' => 'Holding SA', 'tax_rate_pct' => 12]);
    $subsidiary = gcNodeApi($test, $perimeter, 'S', [
        'parent_node_id' => $holding,
        'name' => 'Filiale Srl',
        'country' => 'IT',
        'functional_currency' => 'EUR',
        'direct_ownership_pct' => 85,
        'acquisition_date' => '2025-01-01',
        'acquisition_cost' => 900,
        'net_equity_at_acquisition' => 1000,
        'goodwill_policy' => 'amortize',
        'goodwill_amortization_years' => 5,
        'tax_rate_pct' => 24,
    ]);

    gcUpload($test, $holding, gcHoldingPackage())->assertCreated();
    gcUpload($test, $subsidiary, gcSubsidiaryPackage())->assertCreated();

    $test->putJson(GC_API."/perimeters/{$perimeter}/fx-rates", ['rates' => [
        ['currency' => 'EUR', 'rate_type' => 'closing', 'rate' => 0.95],
        ['currency' => 'EUR', 'rate_type' => 'average', 'rate' => 0.97],
        ['currency' => 'EUR', 'rate_type' => 'opening', 'rate' => 0.92],
        ['currency' => 'EUR', 'rate_type' => 'historical', 'rate' => 0.90, 'node_id' => $subsidiary],
    ]])->assertOk();

    $test->postJson(GC_API."/perimeters/{$perimeter}/inventory-eliminations", [
        'kind' => 'inventory',
        'seller_node_id' => $holding,
        'buyer_node_id' => $subsidiary,
        'item_reference' => 'SKU-1',
        'remaining_quantity' => 20,
        'unit_transfer_price' => 10,
        'seller_margin_pct' => 25,
    ])->assertCreated();

    return ['perimeter' => $perimeter, 'holding' => $holding, 'subsidiary' => $subsidiary];
}

/**
 * Runs the consolidation of a scenario.
 *
 * @param  array<string, mixed>  $options
 */
function gcExecute(object $test, string $perimeterId, array $options = [])
{
    return $test->postJson(GC_API."/perimeters/{$perimeterId}/execute", $options);
}

/**
 * The row of an account in the matrix response.
 *
 * @param  array<string, mixed>  $matrix
 * @return array<string, mixed>
 */
function gcMatrixRow(array $matrix, string $code): array
{
    foreach ($matrix['rows'] as $row) {
        if ($row['account_code'] === $code) {
            return $row;
        }
    }

    return [];
}
