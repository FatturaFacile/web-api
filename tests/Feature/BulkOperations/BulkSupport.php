<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\Translations\BulkOperationsCatalogTranslations;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

const BULK_API = '/api/v1/bulk-operations';

/**
 * Builders of the bulk operations tests (Mod 104, issue 279): a company with a signed-in member, the seeded text catalog (the engine reads every
 * header and message from the translations table), CSV uploads and records created in the tenant of the test.
 */
function bulkSetUp(object $test, string $role = 'accountant'): void
{
    Storage::fake('local');

    $test->tenant = Tenant::create([
        'name' => 'Bulk Test '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Bulk Test Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Other Bulk', 'legal_name' => 'Other Bulk Srl', 'country' => 'IT', 'default_currency' => 'EUR']);

    bulkSeedCatalog();
    $test->actor = bulkActor($test, $role);
}

function bulkSeedCatalog(): void
{
    $now = now();

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $rows = [];

        foreach (BulkOperationsCatalogTranslations::all($locale) as $key => $value) {
            $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'BULK', 'key' => $key, 'value' => $value, 'created_at' => $now, 'updated_at' => $now];
        }

        foreach (array_chunk($rows, 200) as $chunk) {
            DB::table('translations')->insert($chunk);
        }
    }
}

function bulkActor(object $test, string $role, ?Tenant $tenant = null): User
{
    $tenant ??= $test->tenant;
    $user = User::create(['name' => ucfirst($role).' User', 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => json_encode([])]);
    Sanctum::actingAs($user);
    $test->withHeader('X-Tenant-Id', $tenant->id);
    $test->withHeader('X-Language-Code', 'en');
    app(TenantContext::class)->setTenant($tenant);

    return $user;
}

/**
 * @param  list<list<string>>  $rows  the first row is the header
 */
function bulkCsv(array $rows, string $delimiter = ';', string $name = 'data.csv'): UploadedFile
{
    $lines = array_map(
        static fn (array $row): string => implode($delimiter, array_map(static fn (string $cell): string => '"'.str_replace('"', '""', $cell).'"', $row)),
        $rows,
    );

    return UploadedFile::fake()->createWithContent($name, implode("\n", $lines)."\n");
}

/**
 * Uploads a file and returns the operation id and the response data.
 *
 * @return array{id: string, data: array<string, mixed>}
 */
function bulkUpload(object $test, string $entity, UploadedFile $file, array $extra = []): array
{
    $response = $test->post(BULK_API.'/imports', array_merge(['entity' => $entity, 'file' => $file], $extra), ['Accept' => 'application/json'])->assertCreated();

    return ['id' => (string) $response->json('data.id'), 'data' => (array) $response->json('data')];
}

/**
 * The customers file of the import tests: two clean rows, one with a failing IBAN, one without a name and one with a VAT number that only warns.
 *
 * @return list<list<string>>
 */
function bulkCustomerRows(): array
{
    return [
        ['company_name', 'country', 'vat_number', 'email', 'iban'],
        ['Acme Srl', 'IT', '01234567897', 'INFO@Acme.it', ''],
        ['Beta SA', 'CH', 'CHE-123.456.788 MWST', 'beta@example.ch', 'CH9300762011623852957'],
        ['Gamma Srl', 'IT', '', 'gamma@example.it', 'CH9300762011623852958'],
        ['', 'IT', '', 'nobody@example.it', ''],
        ['Delta Srl', 'IT', '01234567890', 'delta@example.it', ''],
    ];
}

/**
 * @return array<string, string>
 */
function bulkCustomerMapping(): array
{
    return ['company_name' => 'company_name', 'country' => 'country', 'vat_number' => 'vat_number', 'email' => 'email', 'iban' => 'iban'];
}

/**
 * @param  array<string, mixed>  $overrides
 */
function bulkCustomer(object $test, array $overrides = []): Contact
{
    return Contact::factory()->create(array_merge(['tenant_id' => $test->tenant->id, 'type' => 'customer', 'country' => 'IT', 'phone' => null], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function bulkProduct(object $test, string $sku, array $overrides = []): Product
{
    $product = new Product;
    $product->forceFill(array_merge(['tenant_id' => $test->tenant->id, 'sku' => $sku, 'name' => 'Product '.$sku, 'cost_price' => '50.00', 'sale_price' => '100.00'], $overrides));
    $product->save();

    return $product;
}

/**
 * Runs an import to the end (the test queue is synchronous) and returns the operation data.
 *
 * @param  array<string, mixed>  $options
 * @return array<string, mixed>
 */
function bulkRunImport(object $test, string $entity, array $rows, array $options = []): array
{
    $upload = bulkUpload($test, $entity, bulkCsv($rows));
    $mapping = array_combine($rows[0], $rows[0]);

    return (array) $test->postJson(BULK_API."/imports/{$upload['id']}/start", array_merge(['mapping' => $mapping], $options))
        ->assertStatus(202)
        ->json('data');
}

/**
 * Body of a bulk update on products selected by id.
 *
 * @param  list<Product>  $products
 * @param  list<array<string, mixed>>  $changes
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function bulkUpdateBody(array $products, array $changes, array $extra = []): array
{
    return array_merge(['entity' => 'products', 'ids' => array_map(static fn (Product $product): string => $product->id, $products), 'changes' => $changes], $extra);
}
