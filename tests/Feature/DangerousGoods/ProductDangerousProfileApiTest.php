<?php

declare(strict_types=1);

use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;
use Modules\DangerousGoods\Models\ProductDangerousProfile;

require_once __DIR__.'/DangerousGoodsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => dgSetUp($this));

test('the reference catalogue is searchable by UN number, name, class and tunnel code', function (): void {
    $this->getJson(DG_API.'/adr/un-catalog?q=1263')->assertOk()
        ->assertJsonCount(2, 'data')
        ->assertJsonPath('data.0.un_number', '1263')
        ->assertJsonPath('data.0.is_global', true);

    $this->getJson(DG_API.'/adr/un-catalog?q=schwefel')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.un_number', '1830');
    $this->getJson(DG_API.'/adr/un-catalog?q=lithium')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(DG_API.'/adr/un-catalog?hazard_class=2.1')->assertOk()->assertJsonCount(4, 'data');
    $this->getJson(DG_API.'/adr/un-catalog?tunnel_code=(B/D)')->assertOk()->assertJsonCount(3, 'data');
    $this->getJson(DG_API.'/adr/un-catalog?hazard_class=8&packing_group=III')->assertOk()->assertJsonPath('data.0.packing_group', 'III');
});

test('the seeded entries carry the data the transport engines read', function (): void {
    $paint = AdrUnCatalogEntry::query()->where('catalog_key', '1263-II')->firstOrFail();

    expect($paint->hazard_class)->toBe('3')
        ->and($paint->transport_category)->toBe(2)
        ->and($paint->tunnel_restriction_code)->toBe('(D/E)')
        ->and($paint->labels)->toBe(['3'])
        ->and($paint->quantity_basis)->toBe('l')
        ->and($paint->proper_shipping_name_de)->toBe('FARBE')
        ->and($paint->properShippingName('fr'))->toBe('PEINTURE');
});

test('a company adds its own catalogue entries, the reference entries stay read-only', function (): void {
    $payload = [
        'un_number' => '3077', 'proper_shipping_name_it' => 'MATERIA PERICOLOSA PER L’AMBIENTE, SOLIDA, N.A.S. (azienda)', 'proper_shipping_name_de' => 'UMWELTGEFÄHRDENDER STOFF, FEST, N.A.G.',
        'proper_shipping_name_fr' => 'MATIÈRE DANGEREUSE POUR L’ENVIRONNEMENT, SOLIDE, N.S.A.', 'proper_shipping_name_en' => 'ENVIRONMENTALLY HAZARDOUS SUBSTANCE, SOLID, N.O.S.',
        'hazard_class' => '9', 'classification_code' => 'M7', 'packing_group' => 'II', 'labels' => ['9'], 'tunnel_restriction_code' => '(-)', 'transport_category' => 3,
        'quantity_basis' => 'kg', 'lq_max_quantity' => 5, 'lq_unit' => 'KG', 'eq_code' => 'E1', 'environmental_hazard' => true, 'requires_technical_name' => true,
    ];

    $id = (string) $this->postJson(DG_API.'/adr/un-catalog', $payload)->assertCreated()
        ->assertJsonPath('data.is_global', false)
        ->assertJsonPath('data.catalog_key', '3077-II')
        ->assertJsonPath('data.tunnel_restriction_code', '(-)')
        ->json('data.id');

    $this->postJson(DG_API.'/adr/un-catalog', $payload)->assertStatus(422)->assertJsonPath('code', 'CATALOG_DUPLICATE');
    $this->putJson(DG_API.'/adr/un-catalog/'.$id, ['transport_category' => 2])->assertOk()->assertJsonPath('data.transport_category', 2);

    $global = dgCatalogId('1263-II');
    $this->putJson(DG_API.'/adr/un-catalog/'.$global, ['transport_category' => 3])->assertForbidden()->assertJsonPath('code', 'CATALOG_ENTRY_READ_ONLY');
    $this->deleteJson(DG_API.'/adr/un-catalog/'.$global)->assertForbidden();

    $this->deleteJson(DG_API.'/adr/un-catalog/'.$id)->assertOk();
    $this->getJson(DG_API.'/adr/un-catalog/'.$id)->assertStatus(404)->assertJsonPath('code', 'CATALOG_ENTRY_NOT_FOUND');
});

test('the catalogue entries of a company are invisible to another company', function (): void {
    $this->postJson(DG_API.'/adr/un-catalog', [
        'un_number' => '2000', 'proper_shipping_name_it' => 'PROVA', 'proper_shipping_name_de' => 'PROBE', 'proper_shipping_name_fr' => 'ESSAI', 'proper_shipping_name_en' => 'TEST',
        'hazard_class' => '3', 'labels' => ['3'], 'transport_category' => 3, 'quantity_basis' => 'l',
    ])->assertCreated();

    $this->getJson(DG_API.'/adr/un-catalog?q=2000')->assertOk()->assertJsonCount(1, 'data');

    logisticsUser($this->otherTenant);

    $this->getJson(DG_API.'/adr/un-catalog?q=2000')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(DG_API.'/adr/un-catalog?q=1263')->assertOk()->assertJsonCount(2, 'data');
});

test('the dangerous goods profile of a product is created and read back', function (): void {
    $product = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Vernice', 'unit_measure' => 'PZ']);

    $this->getJson(DG_API.'/products/'.$product->id.'/dangerous-profile')->assertOk()->assertJsonPath('data', null);

    $this->putJson(DG_API.'/products/'.$product->id.'/dangerous-profile', [
        'is_dangerous_good' => true,
        'adr_un_catalog_id' => dgCatalogId('1263-II'),
        'custom_technical_name_it' => 'resina epossidica',
        'density_kg_l' => 1.15,
        'content_per_unit' => 5,
        'content_unit' => 'l',
        'is_limited_quantity' => true,
        'ghs_pictograms' => ['GHS02', 'GHS07'],
        'signal_word' => 'danger',
        'hazard_statements' => ['H225', 'H319', 'H336'],
        'precautionary_statements' => ['P210', 'P280', 'P303+P361+P353'],
        'ufi_code' => 'ab12-cd34-ef56-gh78',
        'swiss_rpc_szid' => 'CH-RPC-123456',
        'cas_numbers' => ['67-64-1'],
        'ec_numbers' => ['200-662-2'],
        'storage_class_trgs510' => '3',
        'suva_vkf_notes' => 'Store in the flammable liquids cabinet.',
    ])->assertOk()
        ->assertJsonPath('data.product_id', $product->id)
        ->assertJsonPath('data.is_dangerous_good', true)
        ->assertJsonPath('data.ufi_code', 'AB12-CD34-EF56-GH78')
        ->assertJsonPath('data.swiss_rpc_szid', 'CH-RPC-123456')
        ->assertJsonPath('data.ghs_pictograms', ['GHS02', 'GHS07'])
        ->assertJsonPath('data.signal_word', 'danger')
        ->assertJsonPath('data.hazard_statements', ['H225', 'H319', 'H336'])
        ->assertJsonPath('data.precautionary_statements.2', 'P303+P361+P353')
        ->assertJsonPath('data.catalog_entry.un_number', '1263')
        ->assertJsonPath('data.density_kg_l', 1.15);

    $this->getJson(DG_API.'/products/'.$product->id.'/dangerous-profile')->assertOk()
        ->assertJsonPath('data.ufi_code', 'AB12-CD34-EF56-GH78')
        ->assertJsonPath('data.cas_numbers', ['67-64-1'])
        ->assertJsonPath('data.is_limited_quantity', true);

    // One profile per product: saving again updates it.
    $this->putJson(DG_API.'/products/'.$product->id.'/dangerous-profile', ['is_dangerous_good' => true, 'signal_word' => 'warning'])->assertOk()->assertJsonPath('data.signal_word', 'warning');

    expect(ProductDangerousProfile::query()->where('product_id', $product->id)->count())->toBe(1)
        ->and(DB::table('product_dangerous_profiles')->where('product_id', $product->id)->value('ufi_code'))->toBe('AB12-CD34-EF56-GH78');
});

test('the UFI code is validated and stored in the canonical format', function (): void {
    $product = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Vernice']);
    $url = DG_API.'/products/'.$product->id.'/dangerous-profile';

    foreach (['AB12-CD34-EF56', 'AB12-CD34-EF56-GH7!', 'too-short', 'AB12-CD34-EF56-GH78-JK90'] as $invalid) {
        $this->putJson($url, ['is_dangerous_good' => false, 'ufi_code' => $invalid])->assertStatus(422)->assertJsonValidationErrors('ufi_code');
    }

    $this->putJson($url, ['is_dangerous_good' => false, 'ufi_code' => 'AB12CD34EF56GH78'])->assertOk()->assertJsonPath('data.ufi_code', 'AB12-CD34-EF56-GH78');
    $this->putJson($url, ['is_dangerous_good' => false, 'ufi_code' => null])->assertOk()->assertJsonPath('data.ufi_code', null);
});

test('the statements, the pictograms and the substance numbers are validated', function (): void {
    $product = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Vernice']);
    $url = DG_API.'/products/'.$product->id.'/dangerous-profile';

    $this->putJson($url, ['is_dangerous_good' => false, 'hazard_statements' => ['X225']])->assertStatus(422)->assertJsonValidationErrors('hazard_statements.0');
    $this->putJson($url, ['is_dangerous_good' => false, 'precautionary_statements' => ['H210']])->assertStatus(422)->assertJsonValidationErrors('precautionary_statements.0');
    $this->putJson($url, ['is_dangerous_good' => false, 'ghs_pictograms' => ['GHS10']])->assertStatus(422)->assertJsonValidationErrors('ghs_pictograms.0');
    $this->putJson($url, ['is_dangerous_good' => false, 'cas_numbers' => ['not-a-cas']])->assertStatus(422)->assertJsonValidationErrors('cas_numbers.0');
    $this->putJson($url, ['is_dangerous_good' => false, 'signal_word' => 'loud'])->assertStatus(422)->assertJsonValidationErrors('signal_word');
    $this->putJson($url, ['is_dangerous_good' => false, 'hazard_statements' => ['H225', 'H225']])->assertStatus(422);
});

test('a dangerous good needs a catalogue entry and limited quantities need an entry that allows them', function (): void {
    $product = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Batteria']);
    $url = DG_API.'/products/'.$product->id.'/dangerous-profile';

    $this->putJson($url, ['is_dangerous_good' => true])->assertStatus(422)->assertJsonPath('code', 'UN_ENTRY_REQUIRED');
    $this->putJson($url, ['is_dangerous_good' => true, 'adr_un_catalog_id' => dgCatalogId('3480-X'), 'is_limited_quantity' => true])
        ->assertStatus(422)->assertJsonPath('code', 'LIMITED_QUANTITY_NOT_ALLOWED');
    $this->putJson($url, ['is_dangerous_good' => true, 'adr_un_catalog_id' => dgCatalogId('3480-X')])->assertOk();
});

test('the error details are served in the language of the user from the translation store', function (): void {
    $product = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Batteria']);

    $this->actor->forceFill(['locale' => 'de'])->save();

    $this->putJson(DG_API.'/products/'.$product->id.'/dangerous-profile', ['is_dangerous_good' => true])
        ->assertStatus(422)
        ->assertJsonPath('detail', 'Ein Gefahrgut benötigt einen UN-Katalogeintrag.');
});

test('the profile of a product of another company is not reachable', function (): void {
    $foreign = app(TenantContext::class)->runWithTenant($this->otherTenant, fn (): Product => Product::create(['sku' => 'F-'.Str::random(6), 'name' => 'Estraneo']));

    $this->getJson(DG_API.'/products/'.$foreign->id.'/dangerous-profile')->assertStatus(404)->assertJsonPath('code', 'PRODUCT_NOT_FOUND');
    $this->putJson(DG_API.'/products/'.$foreign->id.'/dangerous-profile', ['is_dangerous_good' => false])->assertStatus(404);
});

test('a profile cannot point to the catalogue entry of another company', function (): void {
    $foreignId = app(TenantContext::class)->runWithTenant($this->otherTenant, fn (): string => (string) AdrUnCatalogEntry::create([
        'catalog_key' => '2000-X', 'un_number' => '2000', 'proper_shipping_name_it' => 'X', 'proper_shipping_name_de' => 'X', 'proper_shipping_name_fr' => 'X', 'proper_shipping_name_en' => 'X',
        'hazard_class' => '3', 'labels' => ['3'], 'transport_category' => 3, 'quantity_basis' => 'l',
    ])->id);

    $product = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Vernice']);

    $this->putJson(DG_API.'/products/'.$product->id.'/dangerous-profile', ['is_dangerous_good' => true, 'adr_un_catalog_id' => $foreignId])
        ->assertStatus(422)->assertJsonValidationErrors('adr_un_catalog_id');
});

test('a member reads the data but only the finance and operations roles change it', function (): void {
    $product = dgProduct($this, '1263-II');

    logisticsUser($this->tenant, 'member');

    $this->getJson(DG_API.'/products/'.$product->id.'/dangerous-profile')->assertOk();
    $this->putJson(DG_API.'/products/'.$product->id.'/dangerous-profile', ['is_dangerous_good' => false])->assertForbidden();
    $this->postJson(DG_API.'/adr/un-catalog', [])->assertForbidden();
});

test('the mixed loading rules are listed with their source', function (): void {
    $response = $this->getJson(DG_API.'/adr/mixed-loading-rules')->assertOk();

    expect(collect($response->json('data'))->firstWhere('reason_code', 'OXIDISER_FLAMMABLE_LIQUID'))->toMatchArray(['class_a' => '3', 'class_b' => '5.1', 'rule' => 'prohibited', 'is_global' => true]);
});
