<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\EyewearManufacturing\Models\CollectionModel;

require_once __DIR__.'/EyewearSupport.php';

uses(RefreshDatabase::class);

test('a collection model is registered with the standard of its regulatory class and a unique code', function (): void {
    ewSetUp($this);

    $this->postJson(EW_API.'/models', ewModelPayload())
        ->assertCreated()
        ->assertJsonPath('data.code', 'AUR-01')
        ->assertJsonPath('data.regulatory_class', 'MEDICAL_DEVICE_CLASS_I_MDR')
        ->assertJsonPath('data.iso_standard', 'ISO 12870')
        ->assertJsonPath('data.country_of_origin', 'MADE_IN_ITALY');

    $this->postJson(EW_API.'/models', ewModelPayload(['regulatory_class' => 'PPE_SUNGLASSES_ISO12312', 'code' => 'ZEN-02']))
        ->assertCreated()
        ->assertJsonPath('data.iso_standard', 'ISO 12312-1');

    $this->postJson(EW_API.'/models', ewModelPayload())->assertStatus(422)->assertJsonPath('code', 'model_code_taken');
});

test('calibers are entered as 52□18-145 or as the three measures and never twice', function (): void {
    ewSetUp($this);
    $modelId = (string) ewModel($this)['id'];

    $this->postJson(EW_API.'/models/'.$modelId.'/calibers', ['label' => '52□18-145'])
        ->assertCreated()
        ->assertJsonPath('data.lens_width', 52)
        ->assertJsonPath('data.bridge', 18)
        ->assertJsonPath('data.temple_length', 145)
        ->assertJsonPath('data.label', '52□18-145');
    $this->postJson(EW_API.'/models/'.$modelId.'/calibers', ['lens_width' => 54, 'bridge' => 17, 'temple_length' => 145])->assertCreated()->assertJsonPath('data.label', '54□17-145');

    $this->postJson(EW_API.'/models/'.$modelId.'/calibers', ['label' => '52 18 145'])->assertStatus(422)->assertJsonPath('code', 'caliber_exists');
    $this->postJson(EW_API.'/models/'.$modelId.'/calibers', ['label' => 'big'])->assertStatus(422)->assertJsonPath('code', 'caliber_invalid');
    $this->postJson(EW_API.'/models/'.$modelId.'/calibers', ['label' => '99□18-145'])->assertStatus(422)->assertJsonPath('code', 'caliber_out_of_range');
    $this->postJson(EW_API.'/models/'.$modelId.'/calibers', ['lens_width' => 10, 'bridge' => 18, 'temple_length' => 145])->assertStatus(422)->assertJsonValidationErrors(['lens_width']);
});

test('the variant matrix has one SKU per colorway, caliber and lens with barcodes, UDI and the exact temple strings', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this);

    expect($catalog['variants'])->toHaveCount(4);
    $variant = ewVariant($catalog['variants'], 'C01', '52□18-145');
    expect($variant['sku'])->toBe('AUR-01-C01-52-18-145-DEMO_LENS')
        ->and($variant['ean13'])->toMatch('/^\d{13}$/')
        ->and($variant['udi_di'])->toBe('0'.$variant['ean13'])
        ->and($variant['udi_payload'])->toBe('(01)'.$variant['udi_di'])
        ->and($variant['hangtag_barcode'])->toStartWith('HT')
        ->and($variant['laser_left'])->toBe('Demo Eyewear | Aurora | Glossy Black | 52□18-145 | CE | UKCA | Made in Italy')
        ->and($variant['laser_right'])->toBe('Demo Eyewear | Aurora | C01')
        ->and($variant['front_image_url'])->toBe('https://cdn.example.com/c01-front.jpg')
        ->and($variant['availability'])->toBe('OUT_OF_STOCK');
    expect(collect($catalog['variants'])->pluck('ean13')->unique())->toHaveCount(4)
        ->and(collect($catalog['variants'])->pluck('hangtag_barcode')->unique())->toHaveCount(4);

    $this->postJson(EW_API.'/models/'.$catalog['model'].'/variants/generate', [])
        ->assertCreated()
        ->assertJsonPath('data.created', 0)
        ->assertJsonPath('data.existing', 4);
});

test('adding a colorway only creates the missing combinations of the matrix', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this);
    ewColorway($this, $catalog['model'], 'C03', 'Crystal');

    $this->postJson(EW_API.'/models/'.$catalog['model'].'/variants/generate', [])->assertCreated()->assertJsonPath('data.created', 2)->assertJsonPath('data.existing', 4);
    $this->getJson(EW_API.'/variants?model_id='.$catalog['model'])->assertOk()->assertJsonPath('meta.total', 6);
});

test('prescription frames take clear lenses and sunglasses take sun lenses of filter category 0 to 4', function (): void {
    ewSetUp($this);
    $mdr = ewModel($this);
    ewColorway($this, (string) $mdr['id'], 'C01', 'Glossy Black');
    ewCaliber($this, (string) $mdr['id'], '52□18-145');
    $this->postJson(EW_API.'/models/'.$mdr['id'].'/variants/generate', ['lens_types' => ['SUN_CAT_3']])->assertStatus(422)->assertJsonPath('code', 'lens_not_allowed');

    $ppe = ewModel($this, ['code' => 'ZEN-02', 'regulatory_class' => 'PPE_SUNGLASSES_ISO12312', 'basic_udi_di' => null]);
    ewColorway($this, (string) $ppe['id'], 'C10', 'Ruthenium');
    ewCaliber($this, (string) $ppe['id'], '55□17-145');
    $this->postJson(EW_API.'/models/'.$ppe['id'].'/variants/generate', ['lens_types' => ['DEMO_LENS']])->assertStatus(422)->assertJsonPath('code', 'lens_not_allowed');
    $this->postJson(EW_API.'/models/'.$ppe['id'].'/variants/generate', [])->assertCreated()->assertJsonPath('data.variants.0.lens_type', 'SUN_CAT_3')->assertJsonPath('data.variants.0.filter_category', 3);
    $this->postJson(EW_API.'/models/'.$ppe['id'].'/variants/generate', ['lens_types' => ['SUN_CAT_4', 'POLARIZED']])->assertCreated()->assertJsonPath('data.created', 2);
});

test('a model without colorways or calibers cannot generate a matrix', function (): void {
    ewSetUp($this);
    $modelId = (string) ewModel($this)['id'];

    $this->postJson(EW_API.'/models/'.$modelId.'/variants/generate', [])->assertStatus(422)->assertJsonPath('code', 'no_colorways');
    ewColorway($this, $modelId, 'C01', 'Glossy Black');
    $this->postJson(EW_API.'/models/'.$modelId.'/variants/generate', [])->assertStatus(422)->assertJsonPath('code', 'no_calibers');
});

test('the laser preview shows the strings of the right and left temple before any variant exists', function (): void {
    ewSetUp($this);
    $modelId = (string) ewModel($this, ['laser_template_right' => '{brand} {model} | {color_code} | {filter}'])['id'];
    $colorway = ewColorway($this, $modelId, 'C01', 'Glossy Black');
    $caliber = ewCaliber($this, $modelId, '52□18-145');

    $this->postJson(EW_API.'/models/'.$modelId.'/laser-preview', ['colorway_id' => $colorway, 'caliber_id' => $caliber])
        ->assertOk()
        ->assertJsonPath('data.left', 'Demo Eyewear | Aurora | Glossy Black | 52□18-145 | CE | UKCA | Made in Italy')
        ->assertJsonPath('data.right', 'Demo Eyewear Aurora | C01')
        ->assertJsonPath('data.caliber', '52□18-145')
        ->assertJsonPath('data.sku', 'AUR-01-C01-52-18-145-DEMO_LENS');
});

test('the stock and price of a variant decide whether it is ready to ship', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this);
    $variant = ewVariant($catalog['variants'], 'C02', '54□17-145');

    $this->putJson(EW_API.'/variants/'.$variant['id'], ['stock_on_hand' => 12, 'unit_price' => 149.9])
        ->assertOk()
        ->assertJsonPath('data.stock_on_hand', 12)
        ->assertJsonPath('data.unit_price', '149.90')
        ->assertJsonPath('data.availability', 'READY_TO_SHIP');
    $this->putJson(EW_API.'/variants/'.$variant['id'], ['stock_on_hand' => 0, 'next_lot_eta' => '2027-04-20'])
        ->assertOk()
        ->assertJsonPath('data.availability', 'IN_PRODUCTION')
        ->assertJsonPath('data.next_lot_eta', '2027-04-20');
    $this->getJson(EW_API.'/variants?model_id='.$catalog['model'].'&availability=IN_PRODUCTION')->assertOk()->assertJsonCount(1, 'data');
});

test('the models of another company are neither listed nor reachable', function (): void {
    ewSetUp($this);
    $mine = ewModel($this);
    $foreign = treasuryInTenant($this->otherTenant, fn (): CollectionModel => CollectionModel::query()->create(['tenant_id' => $this->otherTenant->id] + [
        'code' => 'ALT-01', 'name' => 'Altro', 'brand' => 'Altro', 'regulatory_class' => 'MEDICAL_DEVICE_CLASS_I_MDR', 'material' => 'METAL',
    ]));

    $this->getJson(EW_API.'/models')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $mine['id']);
    $this->getJson(EW_API.'/models/'.$foreign->id)->assertNotFound();
    $this->deleteJson(EW_API.'/models/'.$foreign->id)->assertNotFound();
});

test('a read-only role cannot register models', function (): void {
    ewSetUp($this, 'accountant_readonly');

    $this->getJson(EW_API.'/models')->assertOk();
    $this->postJson(EW_API.'/models', ewModelPayload())->assertForbidden();
});

test('a colorway or caliber in use cannot be removed, an unused model can', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this);

    $this->deleteJson(EW_API.'/colorways/'.$catalog['colorways']['C01'])->assertStatus(422)->assertJsonPath('code', 'colorway_in_use');
    $this->deleteJson(EW_API.'/calibers/'.$catalog['calibers']['52□18-145'])->assertStatus(422)->assertJsonPath('code', 'caliber_in_use');

    $empty = (string) ewModel($this, ['code' => 'EMP-01'])['id'];
    $this->deleteJson(EW_API.'/models/'.$empty)->assertOk();
    $this->getJson(EW_API.'/models/'.$empty)->assertNotFound();
});
