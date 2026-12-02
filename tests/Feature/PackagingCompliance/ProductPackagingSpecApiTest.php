<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;

require_once __DIR__.'/PackagingSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => pkgSetUp($this));

test('the packaging levels of a product are saved, read back in order and replaced as a whole', function (): void {
    $product = pkgProduct();
    $container = pkgContainer($this);

    pkgSpec($this, $product, pkgItalianLevels((string) $container->id));

    $this->getJson(PKG_API.'/products/'.$product->id.'/packaging-spec')->assertOk()
        ->assertJsonPath('data.product_id', $product->id)
        ->assertJsonCount(3, 'data.levels')
        ->assertJsonPath('data.levels.0.level', 'PRIMARY')
        ->assertJsonPath('data.levels.1.material', 'PAPER')
        ->assertJsonPath('data.levels.1.units_per_package', 12)
        ->assertJsonPath('data.levels.2.returnable_container_type_id', $container->id)
        ->assertJsonPath('data.levels.2.packaging_unit_weight_kg', 25.0);

    // Saving only the secondary level removes the other two, and a level saved again keeps one row per level.
    pkgSpec($this, $product, [['level' => 'SECONDARY', 'material' => 'PLASTIC_B1', 'units_per_package' => 6, 'packaging_unit_weight_kg' => 0.123456]]);

    $this->getJson(PKG_API.'/products/'.$product->id.'/packaging-spec')->assertOk()
        ->assertJsonCount(1, 'data.levels')
        ->assertJsonPath('data.levels.0.material', 'PLASTIC_B1')
        ->assertJsonPath('data.levels.0.packaging_unit_weight_kg', 0.123456);

    expect(ProductPackagingSpec::query()->where('product_id', $product->id)->count())->toBe(1);
});

test('the Swiss consortium codes and the battery data are stored with the level', function (): void {
    $product = pkgProduct('Laptop');

    pkgSpec($this, $product, [[
        'level' => 'PRIMARY', 'material' => 'NONE', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0,
        'swico_sens_tariff_code_ch' => 'SWICO_W3', 'inobat_battery_category_ch' => 'INOBAT_LITHIUM', 'vetroswiss_prs_code_ch' => null,
        'battery_weight_kg' => 0.3, 'units_subject_to_vrg' => 1, 'conai_paid_upstream' => true,
    ]]);

    $this->getJson(PKG_API.'/products/'.$product->id.'/packaging-spec')->assertOk()
        ->assertJsonPath('data.levels.0.swico_sens_tariff_code_ch', 'SWICO_W3')
        ->assertJsonPath('data.levels.0.inobat_battery_category_ch', 'INOBAT_LITHIUM')
        ->assertJsonPath('data.levels.0.battery_weight_kg', 0.3)
        ->assertJsonPath('data.levels.0.conai_paid_upstream', true);
});

test('the payload is validated: levels are unique, the material and the weights are legal', function (): void {
    $product = pkgProduct();
    $url = PKG_API.'/products/'.$product->id.'/packaging-spec';
    $level = ['level' => 'PRIMARY', 'material' => 'GLASS', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0.3];

    $this->putJson($url, ['levels' => [$level, $level]])->assertUnprocessable()->assertJsonValidationErrors(['levels.0.level']);
    $this->putJson($url, ['levels' => [array_merge($level, ['material' => 'CERAMIC'])]])->assertUnprocessable()->assertJsonValidationErrors(['levels.0.material']);
    $this->putJson($url, ['levels' => [array_merge($level, ['packaging_unit_weight_kg' => -1, 'units_per_package' => 0])]])->assertUnprocessable()
        ->assertJsonValidationErrors(['levels.0.packaging_unit_weight_kg', 'levels.0.units_per_package']);
    $this->putJson($url, ['levels' => [array_merge($level, ['returnable_container_type_id' => (string) Str::uuid()])]])->assertUnprocessable()
        ->assertJsonValidationErrors(['levels.0.returnable_container_type_id']);
    $this->putJson(PKG_API.'/products/'.Str::uuid().'/packaging-spec', ['levels' => []])->assertNotFound()
        ->assertJsonPath('code', 'product_not_found');
});

test('the estimate weighs the levels and prices the contribution at the tariff of the date', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, pkgItalianLevels());

    $this->postJson(PKG_API.'/packaging/estimate', ['product_id' => $product->id, 'quantity' => 120, 'date' => '2026-03-10'])->assertOk()
        ->assertJsonPath('data.country', 'IT')
        ->assertJsonPath('data.currency', 'EUR')
        ->assertJsonPath('data.levels.0.weight_kg', 42.0)
        ->assertJsonPath('data.levels.1.packages', 10.0)
        ->assertJsonPath('data.levels.2.weight_kg', 25.0)
        ->assertJsonCount(3, 'data.contributions')
        ->assertJsonPath('data.total_net', 1.29)
        ->assertJsonPath('data.warnings', []);
});

test('the estimate previews unsaved levels and warns about a missing tariff instead of failing', function (): void {
    $product = pkgProduct();

    $response = $this->postJson(PKG_API.'/packaging/estimate', [
        'product_id' => $product->id, 'quantity' => 10, 'date' => '2026-03-10',
        'levels' => [['level' => 'PRIMARY', 'material' => 'PLASTIC_C', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0.5]],
    ])->assertOk();

    // 5 kg of band C at 546 EUR/t = 2.73.
    $response->assertJsonPath('data.total_net', 2.73);

    // Before the tariffs existed, no version is valid: the screen gets a warning, not an error.
    $this->postJson(PKG_API.'/packaging/estimate', [
        'product_id' => $product->id, 'quantity' => 10, 'date' => '2019-01-01',
        'levels' => [['level' => 'PRIMARY', 'material' => 'GLASS', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0.5]],
    ])->assertOk()->assertJsonPath('data.warnings.0.code', 'missing_tariff');
});

test('the module is closed to a user outside the company and to an unknown product', function (): void {
    $this->getJson(PKG_API.'/products/'.Str::uuid().'/packaging-spec')->assertNotFound();

    $other = pkgProduct('Altro');
    $outsider = logisticsTenant('Altra Azienda');
    logisticsUser($outsider, 'admin');

    $this->getJson(PKG_API.'/products/'.$other->id.'/packaging-spec')->assertNotFound();
});
