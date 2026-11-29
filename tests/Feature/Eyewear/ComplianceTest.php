<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\EyewearManufacturing\Events\ComplianceDocumentsGenerated;

require_once __DIR__.'/EyewearSupport.php';

uses(RefreshDatabase::class);

test('a Class I prescription frame gets its MDR declaration of conformity with one GS1-128 UDI label per variant', function (): void {
    ewSetUp($this);
    Event::fake([ComplianceDocumentsGenerated::class]);
    $catalog = ewCatalog($this);

    $record = $this->postJson(EW_API.'/compliance/generate', ['model_id' => $catalog['model'], 'issued_on' => '2027-03-01'])
        ->assertCreated()
        ->assertJsonPath('data.declaration_number', 'DOC-MDR-2027-0001')
        ->assertJsonPath('data.framework', 'MDR_2017_745')
        ->assertJsonPath('data.standard', 'ISO 12870')
        ->assertJsonPath('data.issued_on', '2027-03-01')
        ->assertJsonPath('data.declaration.regulation', '(EU) 2017/745')
        ->assertJsonPath('data.declaration.route', 'MDR_CLASS_I_ANNEX_IV')
        ->assertJsonPath('data.declaration.basic_udi_di', 'BUDI-AUR-01')
        ->assertJsonPath('data.declaration.manufacturer.name', 'Occhialeria Srl')
        ->assertJsonPath('data.declaration.variants', 4)
        ->assertJsonPath('data.udi_labels_count', 4)
        ->assertJsonCount(0, 'data.leaflet_locales')
        ->json('data');
    Event::assertDispatched(ComplianceDocumentsGenerated::class, fn (ComplianceDocumentsGenerated $event): bool => $event->framework === 'MDR_2017_745');

    $labels = collect($this->getJson(EW_API.'/compliance/'.$record['id'])->assertOk()->json('data.udi_labels'));
    $black = ewVariant($catalog['variants'], 'C01', '52□18-145');
    $label = $labels->firstWhere('sku', $black['sku']);
    expect($labels)->toHaveCount(4)
        ->and($label['gtin14'])->toBe('0'.$black['ean13'])
        ->and($label['human_readable'])->toBe('(01)0'.$black['ean13'])
        ->and($label['data'])->toBe('010'.$black['ean13'])
        ->and($label['caliber'])->toBe('52□18-145');
    $this->getJson(EW_API.'/compliance?model_id='.$catalog['model'])->assertOk()->assertJsonCount(1, 'data');
});

test('sunglasses get a PPE declaration and a leaflet of the filter categories in four languages', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this, ['code' => 'ZEN-02', 'regulatory_class' => 'PPE_SUNGLASSES_ISO12312', 'basic_udi_di' => null, 'material' => 'TITANIUM'], ['SUN_CAT_2', 'SUN_CAT_4']);

    $record = $this->postJson(EW_API.'/compliance/generate', ['model_id' => $catalog['model']])
        ->assertCreated()
        ->assertJsonPath('data.declaration_number', 'DOC-PPE-2027-0001')
        ->assertJsonPath('data.framework', 'PPE_2016_425')
        ->assertJsonPath('data.standard', 'ISO 12312-1')
        ->assertJsonPath('data.filter_category', 4)
        ->assertJsonPath('data.declaration.regulation', '(EU) 2016/425')
        ->assertJsonPath('data.declaration.filter_categories', [2, 4])
        ->assertJsonPath('data.leaflet_locales', ['it', 'en', 'de', 'fr'])
        ->json('data');

    $leaflet = $this->getJson(EW_API.'/compliance/'.$record['id'])->assertOk()->json('data.leaflet');
    expect($leaflet['en']['categories'])->toHaveCount(2)
        ->and($leaflet['en']['categories'][0]['category'])->toBe(2)
        ->and($leaflet['en']['categories'][0]['transmission'])->toBe('18 – 43 %')
        ->and($leaflet['de']['categories'][1]['name'])->toBe('Kategorie 4: sehr dunkel')
        ->and($leaflet['fr']['warnings'])->toHaveCount(4);

    $this->postJson(EW_API.'/compliance/generate', ['model_id' => $catalog['model'], 'locales' => ['en', 'de']])->assertCreated()->assertJsonPath('data.declaration_number', 'DOC-PPE-2027-0002')->assertJsonPath('data.leaflet_locales', ['en', 'de']);
    $this->postJson(EW_API.'/compliance/generate', ['model_id' => $catalog['model'], 'locales' => ['es']])->assertStatus(422)->assertJsonValidationErrors(['locales.0']);
});

test('the declaration needs the Basic UDI-DI, the variants and, for sunglasses, a sun lens', function (): void {
    ewSetUp($this);
    $noUdi = ewModel($this, ['code' => 'NOU-01', 'basic_udi_di' => null]);
    ewColorway($this, (string) $noUdi['id'], 'C01', 'Black');
    ewCaliber($this, (string) $noUdi['id'], '52□18-145');
    $empty = ewModel($this, ['code' => 'EMP-01']);

    $this->postJson(EW_API.'/compliance/generate', ['model_id' => $empty['id']])->assertStatus(422)->assertJsonPath('code', 'no_variants');
    $this->postJson(EW_API.'/models/'.$noUdi['id'].'/variants/generate', [])->assertCreated();
    $this->postJson(EW_API.'/compliance/generate', ['model_id' => $noUdi['id']])->assertStatus(422)->assertJsonPath('code', 'basic_udi_di_required');
});

test('the printable documents are rendered in the language of the reader', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this, ['code' => 'ZEN-02', 'regulatory_class' => 'PPE_SUNGLASSES_ISO12312', 'basic_udi_di' => null], ['SUN_CAT_3']);
    $id = (string) $this->postJson(EW_API.'/compliance/generate', ['model_id' => $catalog['model']])->assertCreated()->json('data.id');

    $declaration = $this->get(EW_API.'/compliance/'.$id.'/declaration?format=html')->assertOk()->getContent();
    expect($declaration)->toContain('DOC-PPE-2027-0001')->toContain('(EU) 2016/425')->toContain('ISO 12312-1');
    expect($this->get(EW_API.'/compliance/'.$id.'/udi-labels?format=html')->assertOk()->getContent())->toContain('data:image/svg+xml;base64')->toContain('ZEN-02-C01-52-18-145-SUN_CAT_3');
    expect($this->get(EW_API.'/compliance/'.$id.'/leaflet?format=html&locale=de')->assertOk()->getContent())->toContain('Kategorie 3: dunkel');
    expect($this->get(EW_API.'/compliance/'.$id.'/leaflet?format=html&locale=it')->assertOk()->getContent())->toContain('Categoria 3: scuro');
    $this->get(EW_API.'/compliance/'.$id.'/declaration')->assertOk()->assertHeader('Content-Type', 'application/pdf');
});

test('a Class I frame has no solar leaflet and the documents of another company are unreachable', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this);
    $id = (string) $this->postJson(EW_API.'/compliance/generate', ['model_id' => $catalog['model']])->assertCreated()->json('data.id');

    $this->get(EW_API.'/compliance/'.$id.'/leaflet?format=html')->assertStatus(422)->assertJsonPath('code', 'leaflet_not_available');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(EW_API.'/compliance/'.$id)->assertNotFound();
    $this->getJson(EW_API.'/compliance')->assertOk()->assertJsonCount(0, 'data');
});
