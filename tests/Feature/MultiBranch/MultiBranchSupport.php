<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\MultiBranchTranslationsSeeder;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\SectionalDocumentSequence;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;

require_once __DIR__.'/../Logistics/fixtures.php';

const MB_API = '/api/v1/multi-branch';

/**
 * Builders of the multi-branch tests (Mod 185): an Italian (or Swiss) company with an administrator, the dictionaries, branches, separate VAT activities,
 * sequences, and documents filed under a branch.
 */
function mbSetUp(object $test, string $role = 'admin', string $country = 'IT'): void
{
    $test->seed(TranslationSeeder::class);
    (new MultiBranchTranslationsSeeder)->run();

    $test->tenant = logisticsTenant('Filiali Alfa');

    if ($country !== 'IT') {
        $test->tenant->update(['country' => $country, 'default_currency' => 'CHF']);
    }

    app(TenantContext::class)->setTenant($test->tenant->fresh());
    $test->actor = logisticsUser($test->tenant, $role);
    app(ActiveBranchContext::class)->reset();
}

/**
 * @param  array<string, mixed>  $overrides
 */
function mbBranch(Tenant $tenant, string $code, array $overrides = []): CompanyBranchLocation
{
    return CompanyBranchLocation::create($overrides + [
        'tenant_id' => $tenant->id,
        'branch_code' => $code,
        'name' => 'Filiale '.$code,
        'branch_type' => 'RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA',
        'default_language' => 'it',
        'address_country' => $tenant->country === 'CH' ? 'CH' : 'IT',
        'is_active' => true,
    ]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function mbActivity(Tenant $tenant, string $code, array $overrides = []): SeparateVatActivityArt36
{
    return SeparateVatActivityArt36::create($overrides + [
        'tenant_id' => $tenant->id,
        'activity_code' => $code,
        'ateco_code' => '47.11',
        'description' => 'Attività '.$code,
        'regime_type' => 'Mandatory_Art36_Co2_4',
        'pro_rata_deduction_pct' => 100,
        'is_active' => true,
    ]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function mbSequence(Tenant $tenant, CompanyBranchLocation $branch, array $overrides = []): SectionalDocumentSequence
{
    return SectionalDocumentSequence::create($overrides + [
        'tenant_id' => $tenant->id,
        'branch_id' => $branch->id,
        'document_type' => 'SalesInvoice',
        'fiscal_year' => 2026,
        'prefix_pattern' => '{{Year}}/{{BranchCode}}/',
        'padding_length' => 4,
        'current_last_number' => 0,
        'strict_chronological_lock' => true,
        'sdi_series_code' => strtoupper($branch->branch_code),
    ]);
}

/** A second user of the company with the given role. */
function mbUser(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => $role, 'email' => Str::uuid().'@example.com', 'password' => 'secret123']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);

    return $user;
}

/** Signs a user in and forgets the memoised branch context of the previous request. */
function mbActAs(object $test, User $user, ?string $activeBranchId = null): void
{
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', (string) $test->tenant->id);

    if ($activeBranchId !== null) {
        $test->withHeader(ActiveBranchContext::HEADER, $activeBranchId);
    } else {
        $test->withoutHeader(ActiveBranchContext::HEADER);
    }

    app(ActiveBranchContext::class)->reset();
}

/**
 * An issued invoice filed under a branch (inserted directly: only the columns the branch figures read are needed).
 */
function mbInvoice(Tenant $tenant, ?CompanyBranchLocation $branch, string $net, string $date = '2026-03-10', string $type = 'standard', string $surcharge = '0'): string
{
    $contact = Contact::create(['id' => (string) Str::uuid7(), 'tenant_id' => $tenant->id, 'company_name' => 'Cliente '.Str::random(5), 'type' => 'customer', 'country' => 'IT']);
    $id = (string) Str::uuid7();

    DB::table('invoices')->insert([
        'id' => $id,
        'tenant_id' => $tenant->id,
        'contact_id' => $contact->id,
        'invoice_type' => $type,
        'invoice_number' => 'T-'.Str::random(8),
        'date' => $date,
        'status' => 'posted',
        'total_net' => $net,
        'transport_surcharge_amount' => $surcharge,
        'branch_id' => $branch?->id,
        'created_at' => now(),
        'updated_at' => now(),
    ]);

    return $id;
}

function mbProduct(Tenant $tenant, string $sku = 'MB-1', float $price = 100.0): Product
{
    return tfrProduct((string) $tenant->id, $sku, $price / 2, $price);
}
