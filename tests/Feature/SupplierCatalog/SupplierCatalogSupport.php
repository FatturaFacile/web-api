<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Laravel\Sanctum\Sanctum;
use Modules\Procurement\Models\Supplier;

require_once dirname(__DIR__, 2).'/Unit/SupplierCatalog/SupplierCatalogSupport.php';

/**
 * Two companies, a buyer signed in on the first one and two approved suppliers of it; uploads go to a fake disk and the queue is synchronous.
 */
function supcatFeatureSetUp(object $test): void
{
    Storage::fake((string) config('supplier_catalog.disk'));

    $test->tenant = Tenant::create(['name' => 'Catalogo Alfa', 'legal_name' => 'Catalogo Alfa Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->otherTenant = Tenant::create(['name' => 'Catalogo Beta', 'legal_name' => 'Catalogo Beta Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $test->buyer = supcatActor($test, 'purchasing');
    $test->supplierA = supcatSupplier($test->tenant, 'Lumina AG', 'CHF');
    $test->supplierB = supcatSupplier($test->tenant, 'Elettroforniture Srl', 'EUR');
}

function supcatActor(object $test, string $role, ?Tenant $tenant = null): User
{
    $tenant ??= $test->tenant;
    $user = User::create(['name' => ucfirst($role), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);

    supcatActAs($test, $user, $tenant);

    return $user;
}

function supcatActAs(object $test, User $user, Tenant $tenant): void
{
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', $tenant->id);
    app(TenantContext::class)->setTenant($tenant);
}

function supcatSupplier(Tenant $tenant, string $name, string $currency): Supplier
{
    return app(TenantContext::class)->runWithTenant($tenant, fn (): Supplier => Supplier::factory()->approved()->create([
        'tenant_id' => $tenant->id, 'company_name' => $name, 'currency' => $currency,
    ]));
}

/**
 * Uploads a price list through the API (the synchronous queue runs the import before the response).
 *
 * @param  array<string, mixed>  $extra
 */
function supcatUpload(object $test, Supplier $supplier, string $content, string $fileName, array $extra = []): TestResponse
{
    return $test->post('/api/v1/supplier-catalog/imports', array_merge([
        'supplier_id' => $supplier->id,
        'file' => UploadedFile::fake()->createWithContent($fileName, $content),
    ], $extra), ['Accept' => 'application/json']);
}

/**
 * A BMEcat 2005 catalogue of one or two products: A-100 (list price per 100) and optionally A-200 (net customer price).
 */
function supcatCatalogXml(string $a100Price = '5000', bool $withSecond = true): string
{
    $xml = str_replace('<PRICE_AMOUNT>5000</PRICE_AMOUNT>', '<PRICE_AMOUNT>'.$a100Price.'</PRICE_AMOUNT>', supcatBmecat2005());

    if ($withSecond) {
        return $xml;
    }

    return (string) preg_replace('~<PRODUCT mode="new">\s*<SUPPLIER_PID>A-200</SUPPLIER_PID>.*?</PRODUCT>~s', '', $xml);
}
