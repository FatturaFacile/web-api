<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\EyewearManufacturing\Events\SampleBagReconciled;
use Modules\Invoicing\Models\SalesInvoice;

require_once __DIR__.'/EyewearSupport.php';

uses(RefreshDatabase::class);

/**
 * A catalogue with five black 52 frames at 100 and three havana 52 frames at 150 on the shelf, and a bag with two black frames on tray 1
 * and one havana frame on tray 2 in consignment to an agent.
 *
 * @return array{catalog: array<string, mixed>, black: array<string, mixed>, havana: array<string, mixed>, bag: array<string, mixed>}
 */
function ewBag(object $test): array
{
    $catalog = ewCatalog($test);
    $black = ewVariant($catalog['variants'], 'C01', '52□18-145');
    $havana = ewVariant($catalog['variants'], 'C02', '52□18-145');
    ewVariantUpdate($test, $black['id'], ['stock_on_hand' => 5, 'unit_price' => 100]);
    ewVariantUpdate($test, $havana['id'], ['stock_on_hand' => 3, 'unit_price' => 150]);

    $bag = $test->postJson(EW_API.'/sample-bags', [
        'agent_name' => 'Mario Agente', 'campaign' => 'MIDO', 'campaign_year' => 2027,
        'items' => [['variant_id' => $black['id'], 'tray_number' => 1, 'quantity' => 2], ['variant_id' => $havana['id'], 'tray_number' => 2, 'quantity' => 1]],
    ])->assertCreated()->json('data');

    return ['catalog' => $catalog, 'black' => $black, 'havana' => $havana, 'bag' => $bag];
}

function ewStock(object $test, string $modelId, string $variantId, string $field = 'stock_on_hand'): int
{
    return (int) collect($test->getJson(EW_API.'/variants?model_id='.$modelId)->json('data'))->firstWhere('id', $variantId)[$field];
}

test('a bag is assigned in consignment tray by tray with a barcode on every piece and the stock leaves the shelf', function (): void {
    ewSetUp($this);
    $setup = ewBag($this);
    $bag = $setup['bag'];

    expect($bag['reference'])->toBe('BAG-2027-0001')->and($bag['status'])->toBe('OPEN')->and($bag['campaign'])->toBe('MIDO')->and($bag['items'])->toHaveCount(3);
    $barcodes = collect($bag['items'])->pluck('barcode');
    expect($barcodes->unique())->toHaveCount(3)
        ->and($barcodes->first(fn (string $code): bool => str_starts_with($code, $setup['black']['hangtag_barcode'])))->toBe($setup['black']['hangtag_barcode'].'-01')
        ->and(collect($bag['items'])->where('tray_number', 2)->count())->toBe(1)
        ->and(collect($bag['items'])->pluck('status')->unique()->all())->toBe(['IN_CONSIGNMENT'])
        ->and(collect($bag['items'])->firstWhere('tray_number', 2)['unit_price'])->toBe('150.00');
    expect(ewStock($this, $setup['catalog']['model'], $setup['black']['id']))->toBe(3)->and(ewStock($this, $setup['catalog']['model'], $setup['havana']['id']))->toBe(2);
    $this->getJson(EW_API.'/sample-bags?campaign=MIDO')->assertOk()->assertJsonPath('data.0.items_count', 3)->assertJsonPath('data.0.open_items_count', 3);
});

test('a bag cannot take more frames than the shelf holds', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this);
    $variant = ewVariant($catalog['variants'], 'C01', '52□18-145');
    ewVariantUpdate($this, $variant['id'], ['stock_on_hand' => 1]);

    $this->postJson(EW_API.'/sample-bags', ['agent_name' => 'Mario', 'campaign' => 'SILMO', 'campaign_year' => 2027, 'items' => [['variant_id' => $variant['id'], 'quantity' => 2]]])
        ->assertStatus(422)->assertJsonPath('code', 'insufficient_stock');
    $this->getJson(EW_API.'/sample-bags')->assertOk()->assertJsonCount(0, 'data');
    expect(ewStock($this, $catalog['model'], $variant['id']))->toBe(1);
});

test('the reconciliation sends good frames to the shelf, second choice frames to the outlet stock and deducts the missing ones from the commissions', function (): void {
    ewSetUp($this);
    Event::fake([SampleBagReconciled::class]);
    $setup = ewBag($this);
    $bagId = $setup['bag']['id'];
    $black = collect($setup['bag']['items'])->where('variant_id', $setup['black']['id'])->pluck('barcode')->values();

    $result = $this->postJson(EW_API.'/sample-bags/'.$bagId.'/reconcile', [
        'resolutions' => [['barcode' => $black[0], 'status' => 'RETURNED_GOOD'], ['barcode' => $black[1], 'status' => 'RETURNED_OUTLET_SECOND_CHOICE']],
        'close' => true, 'missing_resolution' => 'COMMISSION_DEDUCTION',
    ])->assertOk()
        ->assertJsonPath('data.bag.status', 'RECONCILED')
        ->assertJsonPath('data.bag.missing_resolution', 'COMMISSION_DEDUCTION')
        ->assertJsonPath('data.bag.commission_deduction', '150.00')
        ->assertJsonPath('data.bag.missing_amount', '150.00')
        ->assertJsonPath('data.bag.invoice_id', null)
        ->assertJsonPath('data.summary.returned', 2)
        ->assertJsonPath('data.summary.outlet', 1)
        ->assertJsonPath('data.summary.missing', 1)
        ->assertJsonPath('data.summary.missing_cents', 15000)
        ->json('data');

    expect(collect($result['bag']['items'])->where('tray_number', 2)->first()['status'])->toBe('MISSING_UNACCOUNTED')
        ->and(ewStock($this, $setup['catalog']['model'], $setup['black']['id']))->toBe(4)
        ->and(ewStock($this, $setup['catalog']['model'], $setup['black']['id'], 'outlet_stock'))->toBe(1);
    Event::assertDispatched(SampleBagReconciled::class, fn (SampleBagReconciled $event): bool => $event->returned === 2 && $event->outlet === 1 && $event->missing === 1);
    $this->postJson(EW_API.'/sample-bags/'.$bagId.'/reconcile', ['close' => true])->assertStatus(422)->assertJsonPath('code', 'bag_closed');
});

test('the frames that are not accounted for are invoiced to the customer on closing', function (): void {
    ewSetUp($this);
    $setup = ewBag($this);
    $customer = ewCustomer($this);

    $result = $this->postJson(EW_API.'/sample-bags/'.$setup['bag']['id'].'/reconcile', ['close' => true, 'missing_resolution' => 'INVOICE', 'customer_contact_id' => $customer->id])
        ->assertOk()
        ->assertJsonPath('data.summary.missing', 3)
        ->assertJsonPath('data.bag.missing_amount', '350.00')
        ->json('data');

    $invoice = SalesInvoice::query()->findOrFail($result['invoice_id']);
    expect((float) $invoice->total_net)->toBe(350.0)->and((string) $invoice->contact_id)->toBe((string) $customer->id)->and($result['bag']['invoice_id'])->toBe($result['invoice_id']);
});

test('closing a bag with missing frames needs to know how they are charged and changes nothing otherwise', function (): void {
    ewSetUp($this);
    $setup = ewBag($this);
    $returned = $setup['bag']['items'][0]['barcode'];

    $this->postJson(EW_API.'/sample-bags/'.$setup['bag']['id'].'/reconcile', ['resolutions' => [['barcode' => $returned, 'status' => 'RETURNED_GOOD']], 'close' => true])
        ->assertStatus(422)->assertJsonPath('code', 'missing_resolution_required');
    $this->getJson(EW_API.'/sample-bags/'.$setup['bag']['id'])->assertOk()->assertJsonPath('data.status', 'OPEN')->assertJsonPath('data.items.0.status', 'IN_CONSIGNMENT');
    expect(ewStock($this, $setup['catalog']['model'], $setup['black']['id']))->toBe(3);
});

test('a partial reconciliation keeps the bag open and a piece is resolved only once', function (): void {
    ewSetUp($this);
    $setup = ewBag($this);
    $barcode = $setup['bag']['items'][0]['barcode'];

    $this->postJson(EW_API.'/sample-bags/'.$setup['bag']['id'].'/reconcile', ['resolutions' => [['barcode' => $barcode, 'status' => 'SOLD_TO_OPTICIAN']]])
        ->assertOk()
        ->assertJsonPath('data.bag.status', 'OPEN')
        ->assertJsonPath('data.summary.sold', 1)
        ->assertJsonPath('data.summary.open', 2);
    $this->postJson(EW_API.'/sample-bags/'.$setup['bag']['id'].'/reconcile', ['resolutions' => [['barcode' => $barcode, 'status' => 'GIFTED']]])->assertStatus(422)->assertJsonPath('code', 'bag_item_not_in_consignment');
    $this->postJson(EW_API.'/sample-bags/'.$setup['bag']['id'].'/reconcile', ['resolutions' => [['barcode' => 'UNKNOWN-99', 'status' => 'GIFTED']]])->assertNotFound()->assertJsonPath('code', 'bag_item_not_found');
});

test('the sample bags of another company are unreachable', function (): void {
    ewSetUp($this);
    $setup = ewBag($this);

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(EW_API.'/sample-bags/'.$setup['bag']['id'])->assertNotFound();
    $this->postJson(EW_API.'/sample-bags/'.$setup['bag']['id'].'/reconcile', ['close' => true, 'missing_resolution' => 'COMMISSION_DEDUCTION'])->assertNotFound();
});
