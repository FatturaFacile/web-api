<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\AdrReachSdsTranslationsSeeder;
use Database\Seeders\AdrUnCatalogSeeder;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;
use Modules\DangerousGoods\Models\SdsDocumentRevision;
use Modules\Invoicing\Models\SalesDeliveryNote;
use Modules\Invoicing\Models\SalesDeliveryNoteItem;

require_once __DIR__.'/../Logistics/fixtures.php';

const DG_API = '/api/v1';

/**
 * Builders of the dangerous goods tests (Mod 236): an Italian company with an administrator, the global dictionary and UN catalogue, fake mail and storage,
 * products with a dangerous profile, customers, delivery notes and safety data sheet revisions driven through the API.
 */
function dgSetUp(object $test, string $role = 'admin'): void
{
    Storage::fake((string) config('filesystems.private_disk', config('filesystems.default', 'local')));
    Mail::fake();

    $test->tenant = logisticsTenant('Chimica Alfa');
    $test->otherTenant = Tenant::create(['name' => 'Chimica Beta', 'legal_name' => 'Chimica Beta SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    app(TenantContext::class)->setTenant($test->tenant);

    (new AdrReachSdsTranslationsSeeder)->run();
    (new AdrUnCatalogSeeder)->run();

    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);
}

function dgCatalogId(string $key): string
{
    return (string) AdrUnCatalogEntry::query()->withoutGlobalScopes()->whereNull('tenant_id')->where('catalog_key', $key)->firstOrFail()->id;
}

/**
 * A product with its dangerous goods profile saved through the API.
 *
 * @param  array<string, mixed>  $profile  overrides of the profile payload
 */
function dgProduct(object $test, string $catalogKey, array $profile = [], string $name = 'Vernice'): Product
{
    $product = Product::create(['sku' => 'P-'.Str::random(6), 'name' => $name, 'unit_measure' => 'PZ']);

    $test->putJson(DG_API.'/products/'.$product->id.'/dangerous-profile', array_merge([
        'is_dangerous_good' => true,
        'adr_un_catalog_id' => dgCatalogId($catalogKey),
        'content_per_unit' => 5,
        'content_unit' => 'l',
        'density_kg_l' => 1.2,
    ], $profile))->assertOk();

    return $product;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function dgCustomer(array $overrides = []): Contact
{
    return Contact::create(array_merge([
        'type' => 'customer', 'company_name' => 'Cliente '.Str::random(4), 'email' => Str::lower(Str::random(6)).'@cliente.example', 'country' => 'IT',
        'vat_number' => 'IT'.random_int(10000000000, 99999999999), 'document_language' => 'it',
    ], $overrides));
}

/**
 * A delivery note with one line per [product, quantity, unit].
 *
 * @param  list<array{0: Product, 1: int|float, 2?: string}>  $lines
 */
function dgNote(Contact $customer, array $lines, ?string $date = null, string $status = 'draft'): SalesDeliveryNote
{
    $note = SalesDeliveryNote::create([
        'tenant_id' => test()->tenant->id, 'contact_id' => $customer->id, 'ddt_number' => 'DDT-'.Str::random(6), 'date' => $date ?? now()->subDays(3)->toDateString(), 'status' => $status,
    ]);

    foreach ($lines as $line) {
        SalesDeliveryNoteItem::create([
            'tenant_id' => test()->tenant->id, 'delivery_note_id' => $note->id, 'product_id' => $line[0]->id,
            'description' => $line[0]->name, 'quantity' => $line[1], 'uom' => $line[2] ?? 'PZ',
        ]);
    }

    return $note;
}

/**
 * Uploads a safety data sheet PDF as a draft revision.
 *
 * @param  array<string, mixed>  $fields
 */
function dgUploadSds(object $test, Product $product, string $language = 'it', array $fields = []): SdsDocumentRevision
{
    $id = (string) $test->post(DG_API.'/products/'.$product->id.'/sds-revisions', array_merge([
        'file' => UploadedFile::fake()->createWithContent('sds-'.$language.'.pdf', '%PDF-1.4 sheet '.Str::random(16)),
        'language' => $language,
        'revision_date' => '2026-10-01',
        'reach_compliant' => true,
        'opchim_compliant' => true,
        'change_summary' => 'Updated classification',
    ], $fields), ['Accept' => 'application/json'])->assertCreated()->json('data.id');

    return SdsDocumentRevision::query()->findOrFail($id);
}

function dgPublishSds(object $test, SdsDocumentRevision $revision): SdsDocumentRevision
{
    $test->postJson(DG_API.'/sds-revisions/'.$revision->id.'/publish', ['confirm' => true])->assertOk();

    return $revision->refresh();
}

/** Uploads and publishes a sheet in one step. */
function dgActiveSds(object $test, Product $product, string $language = 'it'): SdsDocumentRevision
{
    return dgPublishSds($test, dgUploadSds($test, $product, $language));
}

function dgDispatch(object $test, SalesDeliveryNote $note): void
{
    $test->postJson(DG_API.'/invoicing/delivery-notes/'.$note->id.'/dispatch')->assertSuccessful();
}
