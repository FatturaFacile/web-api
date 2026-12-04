<?php

declare(strict_types=1);

use App\Models\Product;
use Modules\SupplierCatalog\Models\ExternalCatalogItem;

require_once __DIR__.'/SupplierCatalogSupport.php';

beforeEach(fn () => supcatFeatureSetUp($this));

afterEach(fn () => supcatCleanUp());

/**
 * Uploads the reference catalogue of a supplier and returns the id of the import.
 */
function supcatImportCatalog(object $test, $supplier, string $price = '5000', bool $withSecond = true): string
{
    $response = supcatUpload($test, $supplier, supcatCatalogXml($price, $withSecond), 'catalog-'.$price.'.xml');
    $response->assertStatus(202);

    return (string) $response->json('data.id');
}

function supcatItemId(object $test, string $sku): string
{
    return (string) $test->getJson('/api/v1/supplier-catalog/items?q='.$sku)->json('data.0.id');
}

it('imports a BMEcat catalogue through the queue and lists the articles of the virtual catalogue', function (): void {
    $importId = supcatImportCatalog($this, $this->supplierA);

    $this->getJson('/api/v1/supplier-catalog/imports/'.$importId)
        ->assertOk()
        ->assertJsonPath('data.status', 'completed')
        ->assertJsonPath('data.detected_format', 'bmecat_2005')
        ->assertJsonPath('data.inserted_rows', 2)
        ->assertJsonPath('data.error_rows', 0)
        ->assertJsonPath('data.currency', 'CHF');

    $this->getJson('/api/v1/supplier-catalog/items')
        ->assertOk()
        ->assertJsonPath('meta.total', 2);

    $item = $this->getJson('/api/v1/supplier-catalog/items?ean_gtin=4006381333931')->assertOk()->json('data.0');

    expect($item['supplier_sku'])->toBe('A-100')
        ->and($item['manufacturer_name'])->toBe('Lumina')
        ->and($item['etim_class_code'])->toBe('EC001744')
        ->and($item['price_unit_multiplier'])->toBe(100)
        ->and($item['unit_list_price'])->toEqual(50.0)
        ->and($item['net_price'])->toEqual(50.0)
        ->and($item['moq'])->toEqual(4.0)
        ->and($item['is_promoted'])->toBeFalse();
});

it('searches the catalogue by text, manufacturer code and ETIM class and offers facets', function (): void {
    supcatImportCatalog($this, $this->supplierA);

    $this->getJson('/api/v1/supplier-catalog/items?q=led%20panel')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson('/api/v1/supplier-catalog/items?manufacturer_code=LP-600/40')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson('/api/v1/supplier-catalog/items?etim_class=EC001744')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson('/api/v1/supplier-catalog/items?q=nothing-matches-this')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson('/api/v1/supplier-catalog/items/facets')->assertOk()->assertJsonPath('success', true);
});

it('keeps the catalogue of every company apart', function (): void {
    supcatImportCatalog($this, $this->supplierA);
    $itemId = supcatItemId($this, 'A-100');

    supcatActor($this, 'purchasing', $this->otherTenant);

    $this->getJson('/api/v1/supplier-catalog/items')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson('/api/v1/supplier-catalog/items/'.$itemId)->assertNotFound();
    $this->postJson('/api/v1/supplier-catalog/items/'.$itemId.'/promote')->assertNotFound();
    expect(ExternalCatalogItem::withoutGlobalScopes()->where('tenant_id', $this->otherTenant->id)->count())->toBe(0);
});

it('rejects an upload for a supplier of another company', function (): void {
    $foreign = supcatSupplier($this->otherTenant, 'Foreign Supplier', 'EUR');

    supcatUpload($this, $foreign, supcatCatalogXml(), 'foreign.xml')->assertStatus(422)->assertJsonValidationErrors(['supplier_id']);
});

it('records a failed import of a broken file without losing the error', function (): void {
    $response = supcatUpload($this, $this->supplierA, '<BMECAT><T_NEW_CATALOG><PRODUCT></T_NEW_CATALOG>', 'broken.xml', ['format' => 'bmecat_2005']);
    $response->assertStatus(202);

    $this->getJson('/api/v1/supplier-catalog/imports/'.$response->json('data.id'))
        ->assertOk()
        ->assertJsonPath('data.status', 'failed');
});

it('compares a second upload with the first and reports the price changes above the threshold', function (): void {
    supcatImportCatalog($this, $this->supplierA);
    $second = supcatImportCatalog($this, $this->supplierA, '5500');

    $reportId = (string) $this->getJson('/api/v1/supplier-catalog/imports/'.$second)->assertOk()->assertJsonPath('data.updated_rows', 1)->json('data.diff_report_id');

    expect($reportId)->not->toBe('');

    $this->getJson('/api/v1/supplier-catalog/price-diffs/'.$reportId)
        ->assertOk()
        ->assertJsonPath('data.report.items_changed', 1)
        ->assertJsonPath('data.report.items_above_threshold', 1)
        ->assertJsonPath('data.items.0.supplier_sku', 'A-100')
        ->assertJsonPath('data.items.0.old_net_price', 50)
        ->assertJsonPath('data.items.0.new_net_price', 55)
        ->assertJsonPath('data.items.0.delta_percent', 10)
        ->assertJsonPath('data.items.0.exceeds_threshold', true);

    $this->getJson('/api/v1/supplier-catalog/price-diffs?only_alerts=1')->assertOk()->assertJsonPath('meta.total', 1);
});

it('promotes an article just in time to a product and links the same article of another supplier to it', function (): void {
    supcatImportCatalog($this, $this->supplierA);
    supcatImportCatalog($this, $this->supplierB);
    $itemId = supcatItemId($this, 'A-100');

    $first = $this->postJson('/api/v1/supplier-catalog/items/'.$itemId.'/promote')->assertOk();

    expect($first->json('data.created'))->toBeTrue()
        ->and($first->json('data.cost_price'))->toEqual(50.0)
        ->and($first->json('data.sale_price'))->toBeGreaterThan(50.0)
        ->and($first->json('data.barcode'))->toBe('4006381333931')
        ->and(Product::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(1);

    $again = $this->postJson('/api/v1/supplier-catalog/items/'.$itemId.'/promote')->assertOk();

    expect($again->json('data.product_id'))->toBe($first->json('data.product_id'))
        ->and(Product::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(1);

    $detail = $this->getJson('/api/v1/supplier-catalog/items/'.$itemId)->assertOk()->json('data');

    expect($detail['is_promoted'])->toBeTrue()
        ->and(count($detail['competing_offers']))->toBe(2);
});

it('builds the best-buy matrix of two suppliers and creates draft purchase orders from the chosen allocation', function (): void {
    supcatImportCatalog($this, $this->supplierA, '5000');
    $cheaper = supcatCatalogXml('4600', false);
    supcatUpload($this, $this->supplierB, $cheaper, 'elettro.xml')->assertStatus(202);

    fwrite(STDERR, 'ITEMS '.json_encode(DB::table('external_catalog_items')->get(['supplier_id', 'ean_gtin', 'deleted_at', 'valid_from', 'valid_until', 'availability_status', 'net_price_cached', 'tenant_id'])->all()).PHP_EOL);
    $matrix = $this->postJson('/api/v1/supplier-catalog/price-comparison/evaluate', [
        'lines' => [['key' => 'L1', 'ean_gtin' => '4006381333931', 'quantity' => 10]],
    ])->assertOk();

    $lowest = $matrix->json('data.strategies.lowest_cost');

    expect($matrix->json('data.suppliers'))->toHaveCount(2)
        ->and($lowest['allocations'][0]['supplier_id'])->toBe($this->supplierB->id)
        ->and($lowest['allocations'][0]['effective_quantity'])->toEqual(10.0)
        ->and($matrix->json('data.unmatched'))->toBe([]);

    $itemId = $lowest['allocations'][0]['item_id'];

    $this->postJson('/api/v1/supplier-catalog/price-comparison/create-purchase-orders', [
        'allocations' => [['item_id' => $itemId, 'quantity' => 10]],
    ])->assertCreated()->assertJsonCount(1, 'data.purchase_orders');

    expect(Product::withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->count())->toBe(1);
});

it('recalculates the sale price of a promoted product after a supplier price increase', function (): void {
    supcatImportCatalog($this, $this->supplierA);
    $itemId = supcatItemId($this, 'A-100');
    $product = $this->postJson('/api/v1/supplier-catalog/items/'.$itemId.'/promote', ['sale_price' => 65])->assertOk();
    $second = supcatImportCatalog($this, $this->supplierA, '5500');
    $reportId = (string) $this->getJson('/api/v1/supplier-catalog/imports/'.$second)->json('data.diff_report_id');

    $summary = $this->postJson('/api/v1/supplier-catalog/price-diffs/'.$reportId.'/recalculate-margins', ['mode' => 'margin'])
        ->assertOk()
        ->json('data');

    expect($summary['recalculated'])->toBe(1)
        ->and($summary['products'][0]['product_id'])->toBe($product->json('data.product_id'))
        ->and($summary['products'][0]['new_cost'])->toEqual(55.0)
        ->and($summary['products'][0]['new_sale'])->toEqual(71.5)
        ->and((float) Product::withoutGlobalScopes()->findOrFail($product->json('data.product_id'))->sale_price)->toEqual(71.5);

    $this->postJson('/api/v1/supplier-catalog/price-diffs/'.$reportId.'/recalculate-margins', ['mode' => 'margin'])
        ->assertOk()
        ->assertJsonPath('data.recalculated', 0);
});

it('stores a discount matrix and prices the articles of the supplier again', function (): void {
    supcatImportCatalog($this, $this->supplierA);

    $this->postJson('/api/v1/supplier-catalog/discount-matrices', [
        'supplier_id' => $this->supplierA->id,
        'rule_type' => 'manufacturer',
        'code' => 'Lumina',
        'discount_1' => 20,
        'discount_2' => 10,
        'discount_3' => 0,
    ])->assertSuccessful();

    $this->getJson('/api/v1/supplier-catalog/discount-matrices?supplier_id='.$this->supplierA->id)->assertOk()->assertJsonPath('meta.total', 1);

    $item = $this->getJson('/api/v1/supplier-catalog/items?ean_gtin=4006381333931')->json('data.0');

    expect($item['discounts'])->toEqual([20.0, 10.0, 0.0])
        ->and($item['net_price'])->toEqual(36.0);
});
