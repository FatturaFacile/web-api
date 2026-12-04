<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/EyewearSupport.php';

uses(RefreshDatabase::class);

/**
 * A model whose black 52 frame has 5 on the shelf at 100 and whose havana 52 frame is sold out at 150 with the next lot due on 10 April.
 *
 * @return array{catalog: array<string, mixed>, black: array<string, mixed>, havana: array<string, mixed>}
 */
function ewShowroom(object $test): array
{
    $catalog = ewCatalog($test);
    $black = ewVariant($catalog['variants'], 'C01', '52□18-145');
    $havana = ewVariant($catalog['variants'], 'C02', '52□18-145');
    ewVariantUpdate($test, $black['id'], ['stock_on_hand' => 5, 'unit_price' => 100]);
    ewVariantUpdate($test, $havana['id'], ['stock_on_hand' => 0, 'unit_price' => 150, 'next_lot_eta' => '2027-04-10']);

    return ['catalog' => $catalog, 'black' => $black, 'havana' => $havana];
}

test('the matrix catalogue shows the colorways, the caliber pills and ready stock against the next lot', function (): void {
    ewSetUp($this);
    $setup = ewShowroom($this);

    $model = $this->getJson(EW_API.'/trade-fair/catalog')->assertOk()->assertJsonCount(1, 'data')->json('data.0');
    expect(collect($model['calibers'])->pluck('label')->all())->toBe(['52□18-145', '54□17-145'])
        ->and(collect($model['colorways'])->firstWhere('code', 'C01')['front_image_url'])->toBe('https://cdn.example.com/c01-front.jpg')
        ->and(collect($model['colorways'])->firstWhere('code', 'C01')['three_quarter_image_url'])->toBe('https://cdn.example.com/c01-34.jpg');
    $variants = collect($model['colorways'])->flatMap(fn (array $colorway): array => $colorway['variants'])->keyBy('id');
    expect($variants[$setup['black']['id']]['availability'])->toBe('READY_TO_SHIP')
        ->and($variants[$setup['black']['id']]['ready_stock'])->toBe(5)
        ->and($variants[$setup['havana']['id']]['availability'])->toBe('IN_PRODUCTION')
        ->and($variants[$setup['havana']['id']]['next_lot_eta'])->toBe('2027-04-10');
    $this->getJson(EW_API.'/trade-fair/catalog?only_available=1')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(EW_API.'/trade-fair/catalog?search=zzz')->assertOk()->assertJsonCount(0, 'data');
});

test('the hang tag barcode scanner finds the variant by hang tag, EAN-13 or SKU', function (): void {
    ewSetUp($this);
    $setup = ewShowroom($this);

    foreach ([$setup['black']['hangtag_barcode'], $setup['black']['ean13'], $setup['black']['sku']] as $code) {
        $this->getJson(EW_API.'/trade-fair/lookup?barcode='.urlencode($code))->assertOk()->assertJsonPath('data.id', $setup['black']['id'])->assertJsonPath('data.colorway_code', 'C01');
    }

    $this->getJson(EW_API.'/trade-fair/lookup?barcode=NOPE')->assertNotFound()->assertJsonPath('code', 'barcode_not_found');
});

test('the preview splits every line between ready stock and the next lot and measures the POP displays earned', function (): void {
    ewSetUp($this);
    $setup = ewShowroom($this);

    $preview = $this->postJson(EW_API.'/trade-fair/preview', ['lines' => [['variant_id' => $setup['black']['id'], 'quantity' => 8], ['barcode' => $setup['havana']['hangtag_barcode'], 'quantity' => 4]]])->assertOk()->json('data');
    $lines = collect($preview['lines'])->keyBy('id');

    expect($lines[$setup['black']['id']]['ready_quantity'])->toBe(5)
        ->and($lines[$setup['black']['id']]['production_quantity'])->toBe(3)
        ->and($lines[$setup['havana']['id']]['ready_quantity'])->toBe(0)
        ->and($lines[$setup['havana']['id']]['production_quantity'])->toBe(4)
        ->and($lines[$setup['havana']['id']]['eta'])->toBe('2027-04-10')
        ->and($preview['total_quantity'])->toBe(12)
        ->and($preview['total_amount'])->toEqual(1400)
        ->and($preview['distinct_models'])->toBe(1);
    $pop = collect($preview['pop'])->keyBy('code');
    expect($pop['COUVETTE_STANDARD']['earned'])->toBeTrue()
        ->and($pop['BRANDED_CASE_STANDARD']['earned'])->toBeTrue()
        ->and($pop['BRANDED_CASE_STANDARD']['free_units'])->toBe(6)
        ->and($pop['WINDOW_DISPLAY_STANDARD']['earned'])->toBeFalse()
        ->and($pop['WINDOW_DISPLAY_STANDARD']['progress'])->toBe(0.3333)
        ->and($pop['WINDOW_DISPLAY_STANDARD']['missing_quantity'])->toBe(24)
        ->and($pop['WINDOW_DISPLAY_STANDARD']['missing_models'])->toBe(2);
    $this->getJson(EW_API.'/variants?model_id='.$setup['catalog']['model'])->assertOk();
});

test('an order reserves the ready stock, records the production split and adds the displays free of charge', function (): void {
    ewSetUp($this);
    $setup = ewShowroom($this);
    $customer = ewCustomer($this, 'Ottica Verdi');

    $order = $this->postJson(EW_API.'/trade-fair/orders', [
        'customer_contact_id' => $customer->id, 'campaign' => 'MIDO',
        'lines' => [['barcode' => $setup['black']['hangtag_barcode'], 'quantity' => 8], ['variant_id' => $setup['havana']['id'], 'quantity' => 4]],
    ])->assertCreated()
        ->assertJsonPath('data.reference', 'ORD-2027-0001')
        ->assertJsonPath('data.campaign', 'MIDO')
        ->assertJsonPath('data.customer_name', 'Ottica Verdi')
        ->assertJsonPath('data.total_quantity', 12)
        ->assertJsonPath('data.total_amount', '1400.00')
        ->assertJsonCount(4, 'data.lines')
        ->assertJsonCount(2, 'data.pop_assignments')
        ->json('data');

    $lines = collect($order['lines']);
    expect($lines->where('is_free', true)->pluck('description')->sort()->values()->all())->toBe(['BRANDED_CASE_STANDARD', 'COUVETTE_STANDARD'])
        ->and($lines->where('is_free', true)->sum('quantity'))->toBe(7)
        ->and($lines->firstWhere('variant_id', $setup['black']['id'])['ready_quantity'])->toBe(5)
        ->and($lines->firstWhere('variant_id', $setup['black']['id'])['production_quantity'])->toBe(3)
        ->and($lines->firstWhere('variant_id', $setup['havana']['id'])['eta'])->toBe('2027-04-10');
    $stock = collect($this->getJson(EW_API.'/variants?model_id='.$setup['catalog']['model'])->json('data'))->keyBy('id');
    expect($stock[$setup['black']['id']]['stock_on_hand'])->toBe(0)->and($stock[$setup['black']['id']]['availability'])->toBe('OUT_OF_STOCK');
    $this->getJson(EW_API.'/trade-fair/orders?campaign=MIDO')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.lines_count', 4);
    $this->getJson(EW_API.'/trade-fair/orders/'.$order['id'])->assertOk()->assertJsonPath('data.reference', 'ORD-2027-0001');
});

test('a small order earns no display and an order needs lines', function (): void {
    ewSetUp($this);
    $setup = ewShowroom($this);

    $this->postJson(EW_API.'/trade-fair/orders', ['lines' => [['variant_id' => $setup['black']['id'], 'quantity' => 2]]])
        ->assertCreated()
        ->assertJsonCount(1, 'data.lines')
        ->assertJsonCount(0, 'data.pop_assignments');
    $this->postJson(EW_API.'/trade-fair/orders', ['lines' => []])->assertStatus(422)->assertJsonValidationErrors(['lines']);
});

test('a rule of the company replaces the standard one with the same code and the standard rules are read-only', function (): void {
    ewSetUp($this);
    $setup = ewShowroom($this);

    $rules = collect($this->getJson(EW_API.'/pop-rules')->assertOk()->json('data'));
    $standard = $rules->firstWhere('code', 'COUVETTE_STANDARD');
    expect($rules)->toHaveCount(3)->and($standard['is_global'])->toBeTrue();
    $this->putJson(EW_API.'/pop-rules/'.$standard['id'], ['code' => 'COUVETTE_STANDARD', 'display_type' => 'COUVETTE', 'min_quantity' => 1])->assertForbidden();
    $this->deleteJson(EW_API.'/pop-rules/'.$standard['id'])->assertForbidden();

    $own = $this->postJson(EW_API.'/pop-rules', ['code' => 'COUVETTE_STANDARD', 'display_type' => 'COUVETTE', 'min_quantity' => 100, 'free_units' => 2])->assertCreated()->assertJsonPath('data.is_global', false)->json('data');
    $this->postJson(EW_API.'/pop-rules', ['code' => 'COUVETTE_STANDARD', 'display_type' => 'COUVETTE', 'min_quantity' => 50])->assertStatus(422)->assertJsonPath('code', 'pop_rule_code_taken');

    $preview = $this->postJson(EW_API.'/trade-fair/preview', ['lines' => [['variant_id' => $setup['black']['id'], 'quantity' => 12]]])->assertOk()->json('data.pop');
    expect(collect($preview)->where('code', 'COUVETTE_STANDARD'))->toHaveCount(1)->and(collect($preview)->firstWhere('code', 'COUVETTE_STANDARD')['earned'])->toBeFalse();

    $this->putJson(EW_API.'/pop-rules/'.$own['id'], ['code' => 'COUVETTE_STANDARD', 'display_type' => 'COUVETTE', 'min_quantity' => 10, 'free_units' => 2])->assertOk()->assertJsonPath('data.min_quantity', 10);
    $this->deleteJson(EW_API.'/pop-rules/'.$own['id'])->assertOk();
});

test('the orders of another company are unreachable', function (): void {
    ewSetUp($this);
    $setup = ewShowroom($this);
    $order = $this->postJson(EW_API.'/trade-fair/orders', ['lines' => [['variant_id' => $setup['black']['id'], 'quantity' => 1]]])->assertCreated()->json('data');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(EW_API.'/trade-fair/orders/'.$order['id'])->assertNotFound();
    $this->getJson(EW_API.'/trade-fair/orders')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(EW_API.'/pop-rules')->assertOk()->assertJsonCount(3, 'data');
});
