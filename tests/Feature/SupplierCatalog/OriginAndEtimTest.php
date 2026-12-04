<?php

declare(strict_types=1);

use App\Models\FreeTradeAgreement;
use App\Models\Product;
use App\Models\ProductCategory;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Facades\Storage;
use Modules\SupplierCatalog\Models\EtimCategoryMapping;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;
use Modules\SupplierCatalog\Notifications\OriginDocumentExpiringNotification;

require_once __DIR__.'/SupplierCatalogSupport.php';

beforeEach(fn () => supcatFeatureSetUp($this));

afterEach(fn () => supcatCleanUp());

const SUPCAT_API = '/api/v1/supplier-catalog';

function supcatCategory(object $test, string $name = 'Lighting'): ProductCategory
{
    return ProductCategory::create(['tenant_id' => $test->tenant->id, 'name' => $name]);
}

function supcatAgreement(): FreeTradeAgreement
{
    return FreeTradeAgreement::create([
        'code' => 'EU-CH-TEST',
        'name' => ['en' => 'EU - Switzerland'],
        'partner_countries' => ['CH', 'IT'],
        'proof_types' => ['EUR1'],
        'supports_approved_exporter' => false,
        'supports_rex' => false,
        'declaration_templates' => [],
        'declaration_templates_no_auth' => [],
        'is_active' => true,
    ]);
}

/**
 * The same article from two suppliers: A sells it at 50.00 a piece, B at 46.00.
 */
function supcatTwoOffers(object $test): string
{
    supcatUpload($test, $test->supplierA, supcatCatalogXml('5000', false), 'a.xml')->assertStatus(202);
    supcatUpload($test, $test->supplierB, supcatCatalogXml('4600', false), 'b.xml')->assertStatus(202);

    return (string) $test->getJson(SUPCAT_API.'/items?q=A-100')->json('data.0.id');
}

/**
 * @return array<string, mixed>
 */
function supcatEvaluate(object $test): array
{
    return $test->postJson(SUPCAT_API.'/price-comparison/evaluate', [
        'lines' => [['key' => 'L1', 'ean_gtin' => '4006381333931', 'quantity' => 10]],
    ])->assertOk()->json('data');
}

it('maps an ETIM class to a category, files promoted products under it and applies it to products promoted before', function (): void {
    $lighting = supcatCategory($this);
    supcatUpload($this, $this->supplierA, supcatCatalogXml(), 'a.xml')->assertStatus(202);
    $itemId = supcatItemId($this, 'A-100');

    $created = $this->postJson(SUPCAT_API.'/etim-mappings', ['etim_class_code' => 'ec001744', 'product_category_id' => $lighting->id])
        ->assertCreated()
        ->assertJsonPath('data.etim_class_code', 'EC001744')
        ->assertJsonPath('data.product_category_name', 'Lighting');

    $this->postJson(SUPCAT_API.'/etim-mappings', ['etim_class_code' => 'EC001744', 'product_category_id' => $lighting->id])->assertUnprocessable();

    $productId = $this->postJson(SUPCAT_API.'/items/'.$itemId.'/promote')->assertOk()->json('data.product_id');

    expect(Product::withoutGlobalScopes()->find($productId)->category_id)->toBe($lighting->id);

    // A product promoted while no mapping existed is filed by "apply".
    $other = supcatCategory($this, 'Cables');
    $this->putJson(SUPCAT_API.'/etim-mappings/'.$created->json('data.id'), ['product_category_id' => $other->id])->assertOk();
    Product::withoutGlobalScopes()->whereKey($productId)->update(['category_id' => null]);

    $this->postJson(SUPCAT_API.'/etim-mappings/apply')->assertOk()->assertJsonPath('data.updated', 1);

    expect(Product::withoutGlobalScopes()->find($productId)->category_id)->toBe($other->id);

    $this->getJson(SUPCAT_API.'/etim-mappings?search=001744')->assertOk()->assertJsonCount(1, 'data');
    $this->deleteJson(SUPCAT_API.'/etim-mappings/'.$created->json('data.id'))->assertOk();
    expect(EtimCategoryMapping::withoutGlobalScopes()->count())->toBe(0);
});

it('does not map to a category of another company', function (): void {
    $foreign = ProductCategory::create(['tenant_id' => $this->otherTenant->id, 'name' => 'Foreign']);

    $this->postJson(SUPCAT_API.'/etim-mappings', ['etim_class_code' => 'EC000001', 'product_category_id' => $foreign->id])
        ->assertUnprocessable()
        ->assertJsonValidationErrors('product_category_id');
});

it('records origin data and a proof of origin with its scan, and keeps them inside the company', function (): void {
    Storage::fake((string) config('supplier_catalog.disk'));
    $itemId = supcatTwoOffers($this);

    $status = $this->postJson(SUPCAT_API.'/origin-statuses', [
        'supplier_id' => $this->supplierB->id,
        'item_id' => $itemId,
        'origin_country' => 'ch',
        'preferential_status' => 'certified',
        'hs_code' => '8539.50',
        'duty_rate_percent' => 10,
        'preferential_duty_rate_percent' => 0,
    ])->assertCreated()->assertJsonPath('data.origin_country', 'CH')->assertJsonPath('data.hs_code', '853950');

    $this->postJson(SUPCAT_API.'/origin-statuses', ['supplier_id' => $this->supplierB->id, 'origin_country' => 'CHE', 'preferential_status' => 'maybe'])
        ->assertUnprocessable()->assertJsonValidationErrors(['origin_country', 'preferential_status']);

    $document = $this->post(SUPCAT_API.'/origin-documents', [
        'supplier_id' => $this->supplierB->id,
        'document_type' => 'eur1',
        'number' => 'A 000123',
        'issue_date' => now()->subMonth()->toDateString(),
        'valid_until' => now()->addMonths(3)->toDateString(),
        'issuing_authority' => 'Zollamt Basel',
        'item_ids' => [$itemId],
        'file' => UploadedFile::fake()->create('eur1.pdf', 50, 'application/pdf'),
    ], ['Accept' => 'application/json'])->assertCreated()
        ->assertJsonPath('data.validity', 'valid')
        ->assertJsonPath('data.has_file', true)
        ->assertJsonPath('data.item_ids.0', $itemId);

    $this->get(SUPCAT_API.'/origin-documents/'.$document->json('data.id').'/file')->assertOk();

    // Revoking the proof and moving the validity through the update endpoint.
    $this->post(SUPCAT_API.'/origin-documents/'.$document->json('data.id'), ['status' => 'revoked'], ['Accept' => 'application/json'])
        ->assertOk()->assertJsonPath('data.validity', 'revoked');

    $this->post(SUPCAT_API.'/origin-documents', [
        'supplier_id' => $this->supplierB->id, 'document_type' => 'eur1', 'number' => 'X', 'issue_date' => '2028-05-01', 'valid_until' => '2028-01-01',
    ], ['Accept' => 'application/json'])->assertUnprocessable()->assertJsonValidationErrors('valid_until');

    $other = supcatActor($this, 'purchasing', $this->otherTenant);
    supcatActAs($this, $other, $this->otherTenant);
    $this->getJson(SUPCAT_API.'/origin-documents')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(SUPCAT_API.'/origin-statuses/'.$status->json('data.id'))->assertNotFound();
});

it('applies the preferential duty to the landed cost only while a valid proof of origin covers the article', function (): void {
    supcatAgreement();
    $itemId = supcatTwoOffers($this);

    // B is cheaper per piece (46.00 against 50.00) but carries a 10 % duty: A wins on landed cost, B on plain cost.
    $this->postJson(SUPCAT_API.'/origin-statuses', [
        'supplier_id' => $this->supplierB->id, 'origin_country' => 'CH', 'preferential_status' => 'certified',
        'duty_rate_percent' => 10, 'preferential_duty_rate_percent' => 0,
    ])->assertCreated();

    $matrix = supcatEvaluate($this);
    $allocation = fn (string $strategy): array => $matrix['strategies'][$strategy]['allocations'][0];

    expect($allocation('lowest_cost')['supplier_id'])->toBe($this->supplierB->id)
        ->and($allocation('lowest_landed_cost')['supplier_id'])->toBe($this->supplierA->id)
        ->and($allocation('lowest_cost')['duty_rate_percent'])->toEqual(10.0)
        ->and($allocation('lowest_cost')['total_landed'])->toEqual(506.0);

    $offerOfB = collect($matrix['lines'][0]['offers'])->firstWhere('supplier_id', $this->supplierB->id);
    expect($offerOfB['preferential_applied'])->toBeFalse()
        ->and($offerOfB['origin_warning'])->toBe('certificate_missing_or_expired');

    // A valid EUR.1 of the supplier removes the duty: B wins on landed cost too.
    $proof = $this->post(SUPCAT_API.'/origin-documents', [
        'supplier_id' => $this->supplierB->id, 'document_type' => 'eur1', 'number' => 'A 000777',
        'issue_date' => now()->subDays(10)->toDateString(), 'valid_until' => now()->addMonths(2)->toDateString(),
    ], ['Accept' => 'application/json'])->assertCreated();

    $matrix = supcatEvaluate($this);
    $offerOfB = collect($matrix['lines'][0]['offers'])->firstWhere('supplier_id', $this->supplierB->id);

    expect($matrix['strategies']['lowest_landed_cost']['allocations'][0]['supplier_id'])->toBe($this->supplierB->id)
        ->and($offerOfB['preferential_applied'])->toBeTrue()
        ->and($offerOfB['duty_rate_percent'])->toEqual(0.0)
        ->and($offerOfB['best_landed'])->toBeTrue();

    // The proof lists only another article (the one of supplier A): it no longer covers the one of B.
    $itemOfA = (string) ExternalCatalogItem::withoutGlobalScopes()->where('supplier_id', $this->supplierA->id)->value('id');
    $this->post(SUPCAT_API.'/origin-documents/'.$proof->json('data.id'), ['item_ids' => [$itemOfA]], ['Accept' => 'application/json'])->assertOk();
    $narrow = collect(supcatEvaluate($this)['lines'][0]['offers'])->firstWhere('supplier_id', $this->supplierB->id);
    expect($narrow['preferential_applied'])->toBeFalse();

    // Back to covering every article of the supplier.
    $this->postJson(SUPCAT_API.'/origin-documents/'.$proof->json('data.id'), ['item_ids' => []])->assertOk();
    $restored = collect(supcatEvaluate($this)['lines'][0]['offers'])->firstWhere('supplier_id', $this->supplierB->id);
    expect($restored['preferential_applied'])->toBeTrue();

    // Once expired, the standard duty applies again.
    $this->travelTo(now()->addMonths(3));
    $expired = supcatEvaluate($this);

    expect($expired['strategies']['lowest_landed_cost']['allocations'][0]['supplier_id'])->toBe($this->supplierA->id);
});

it('has no preferential duty when no agreement covers the origin country and the country of the company', function (): void {
    FreeTradeAgreement::query()->delete();
    supcatTwoOffers($this);

    $this->postJson(SUPCAT_API.'/origin-statuses', [
        'supplier_id' => $this->supplierB->id, 'origin_country' => 'CH', 'preferential_status' => 'certified',
        'duty_rate_percent' => 10, 'preferential_duty_rate_percent' => 0,
    ])->assertCreated();
    $this->post(SUPCAT_API.'/origin-documents', [
        'supplier_id' => $this->supplierB->id, 'document_type' => 'eur1', 'number' => 'N1',
        'issue_date' => now()->subDay()->toDateString(), 'valid_until' => now()->addMonth()->toDateString(),
    ], ['Accept' => 'application/json'])->assertCreated();

    $offerOfB = collect(supcatEvaluate($this)['lines'][0]['offers'])->firstWhere('supplier_id', $this->supplierB->id);

    expect($offerOfB['preferential_applied'])->toBeFalse()
        ->and($offerOfB['origin_warning'])->toBe('no_agreement')
        ->and($offerOfB['duty_rate_percent'])->toEqual(10.0);
});

it('alerts the purchasing staff once per threshold about proofs of origin that expire, and once when overdue', function (): void {
    Notification::fake();
    $this->post(SUPCAT_API.'/origin-documents', [
        'supplier_id' => $this->supplierB->id, 'document_type' => 'rex_declaration', 'number' => 'REX-1',
        'issue_date' => now()->subYear()->toDateString(), 'valid_until' => now()->addDays(7)->toDateString(),
    ], ['Accept' => 'application/json'])->assertCreated();

    $this->artisan('supplier-catalog:alert-expiring-origin-documents', ['--tenant' => $this->tenant->id])->assertSuccessful();
    Notification::assertSentTo($this->buyer, OriginDocumentExpiringNotification::class, fn ($notification): bool => $notification->daysLeft === 7);
    Notification::assertCount(1);

    // The same day again: nothing new.
    $this->artisan('supplier-catalog:alert-expiring-origin-documents', ['--tenant' => $this->tenant->id])->assertSuccessful();
    Notification::assertCount(1);

    $this->travelTo(now()->addDays(10));
    $this->artisan('supplier-catalog:alert-expiring-origin-documents', ['--tenant' => $this->tenant->id])->assertSuccessful();
    Notification::assertCount(2);
    Notification::assertSentTo($this->buyer, OriginDocumentExpiringNotification::class, fn ($notification): bool => $notification->daysLeft < 0);

    $this->getJson(SUPCAT_API.'/origin-documents/expiring?days=30')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.validity', 'expired');
});
