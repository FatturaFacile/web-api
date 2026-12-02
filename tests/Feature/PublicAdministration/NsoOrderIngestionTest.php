<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Models\NsoOrder;
use Modules\PublicAdministration\Models\NsoOrderEvent;
use Modules\PublicAdministration\Models\NsoOrderLine;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    paxSetUp($this);
});

afterEach(fn () => app(TenantContext::class)->clear());

// ------------------------------------------------------------ The three ordering cycles

it('receives a simple order, matches the customer and the catalogue and creates the sales order with the references of the order', function (): void {
    $asl = paxHealthcareSetUp();

    $order = paxIngest(paxOrderXml([
        'cig' => PAX_CIG, 'cup' => PAX_CUP, 'commessa' => 'COM-2027', 'note' => 'Deliver to the pharmacy',
        'lines' => [
            ['id' => '1', 'qty' => '10', 'price' => '25.00', 'sku' => 'SKU-A'],
            ['id' => '2', 'qty' => '5', 'price' => '10.00', 'gtin' => '8001234567890'],
        ],
    ]));

    expect($order->status)->toBe('received')
        ->and($order->document_kind)->toBe('order')
        ->and($order->cycle)->toBe('simple')
        ->and($order->match_status)->toBe('matched')
        ->and($order->unmatched_reasons)->toBeNull()
        ->and($order->contact_id)->toBe($asl->id)
        ->and($order->order_id)->toBe('ORD-9001')
        ->and($order->issue_date->toDateString())->toBe('2027-03-10')
        ->and($order->buyer_endpoint_id)->toBe('0201:UFABCD')
        ->and($order->buyer_ipa_code)->toBe('UFABCD')
        ->and($order->buyer_vat)->toBe('02438750586')
        ->and($order->supplier_endpoint_id)->toBe('9906:00811720580')
        ->and($order->cig)->toBe(PAX_CIG)
        ->and($order->cup)->toBe(PAX_CUP)
        ->and($order->agreement_code)->toBe('COM-2027')
        ->and($order->triplet)->toBe('ORD-9001|2027-03-10|#COM-2027#')
        ->and($order->total_net)->toBe('300.00')
        ->and($order->total_gross)->toBe('366.00')
        ->and($order->note)->toBe('Deliver to the pharmacy')
        ->and($order->received_via)->toBe('manual_import')
        ->and($order->xml_content)->toContain('ORD-9001')
        ->and($order->lines)->toHaveCount(2)
        ->and($order->lines[0]->match_status)->toBe('matched')
        ->and($order->lines[0]->matched_by)->toBe('supplier_code')
        ->and($order->lines[1]->matched_by)->toBe('gtin');

    $salesOrder = DB::table('sales_orders')->where('id', $order->sales_order_id)->first();
    $items = DB::table('sales_order_items')->where('sales_order_id', $order->sales_order_id)->orderBy('id')->get();

    expect($salesOrder)->not->toBeNull()
        ->and($salesOrder->contact_id)->toBe($asl->id)
        ->and($salesOrder->status)->toBe('draft')
        ->and($salesOrder->pa_cig)->toBe(PAX_CIG)
        ->and($salesOrder->pa_cup)->toBe(PAX_CUP)
        ->and($salesOrder->nso_order_id)->toBe($order->id)
        ->and((float) $salesOrder->total_net)->toBe(300.0)
        ->and($items)->toHaveCount(2)
        ->and($items[0]->nso_order_line_id)->toBe($order->lines[0]->id)
        ->and($items[1]->nso_order_line_id)->toBe($order->lines[1]->id)
        ->and($items[0]->product_id)->toBe($order->lines[0]->product_id)
        ->and($items[0]->pa_cig)->toBe(PAX_CIG)
        ->and($order->lines[0]->fresh()->sales_order_item_id)->toBe($items[0]->id);

    expect(paxEventTypes($order))->toEqualCanonicalizing(['received', 'matched', 'sales_order_created']);
});

it('reads the cycle of the order from its profile', function (string $profile, string $cycle): void {
    $order = paxIngest(paxOrderXml(['profile' => $profile]));

    expect($order->cycle)->toBe($cycle);
})->with([
    'simple ordering' => ['urn:fdc:peppol.eu:poacc:bis:ordering:3', 'simple'],
    'complete ordering' => ['urn:fdc:peppol.eu:poacc:bis:order_agreement:3', 'complete'],
    'pre-agreed ordering' => ['urn:www.nso-ordini.it:profile:preconcordato:1', 'pre_agreed'],
]);

it('lets the caller state the cycle', function (): void {
    expect(paxIngest(paxOrderXml(), NsoCycle::PreAgreed)->cycle)->toBe('pre_agreed');
});

it('stores the answer of the buyer in the complete cycle against the order and changes nothing else', function (): void {
    $order = paxIngest(paxOrderXml(['profile' => 'urn:fdc:peppol.eu:poacc:bis:order_agreement:3']));

    $same = paxIngest(paxOrderXml(['root' => 'OrderResponse', 'id' => 'R-ORD-9001', 'related' => 'ORD-9001', 'profile' => 'urn:fdc:peppol.eu:poacc:bis:order_agreement:3']));

    expect($same->id)->toBe($order->id)
        ->and($same->status)->toBe('received')
        ->and(NsoOrder::query()->where('document_kind', 'order_response')->count())->toBe(1)
        ->and(NsoOrder::query()->where('document_kind', 'order_response')->value('related_order_id'))->toBe($order->id)
        ->and(paxEventTypes($order))->toContain('response_received');
});

// ------------------------------------------------------------ Matching

it('matches the customer by the NSO endpoint, the IPA code, the VAT number or the fiscal code', function (array $contact, array $xml): void {
    $created = Contact::create(array_merge(['tenant_id' => $this->tenant->id, 'country' => 'IT', 'company_name' => 'ASL Roma 1'], $contact));

    $order = paxIngest(paxOrderXml($xml));

    expect($order->contact_id)->toBe($created->id)
        ->and($order->sales_order_id)->not->toBeNull()
        ->and($order->unmatched_reasons)->toBe(['line:1']);
})->with([
    'NSO endpoint' => [['nso_endpoint_id' => '0201:UFABCD'], []],
    'IPA office code' => [['sdi_code' => 'UFABCD'], []],
    'VAT number' => [['vat_number' => '02438750586'], ['buyer_endpoint' => ['9906', '02438750586']]],
    'VAT number stored with the country prefix' => [['vat_number' => 'IT02438750586'], ['buyer_endpoint' => ['9906', '02438750586']]],
    'fiscal code' => [['fiscal_code' => 'RSSMRA85T10A562S'], ['buyer_endpoint' => ['9906', 'X1'], 'buyer_vat' => 'IT09999999999', 'buyer_fiscal_code' => 'rssmra85t10a562s']],
]);

it('prefers the NSO endpoint to the VAT number when two customers could match', function (): void {
    $byVat = paxContact($this->tenant, ['sdi_code' => null, 'vat_number' => '02438750586', 'company_name' => 'Same VAT']);
    $byEndpoint = paxContact($this->tenant, ['sdi_code' => null, 'vat_number' => '01234567897', 'nso_endpoint_id' => '0201:UFABCD', 'company_name' => 'Same endpoint']);

    $order = paxIngest(paxOrderXml());

    expect($order->contact_id)->toBe($byEndpoint->id)->and($order->contact_id)->not->toBe($byVat->id);
});

it('matches every line to the product of the catalogue by supplier code, GTIN, AIC, device registry code or buyer code', function (): void {
    paxHealthcareSetUp();
    paxProduct('012345678');
    paxProduct('RDM-77');
    paxProduct('BUYER-9');

    $order = paxIngest(paxOrderXml(['lines' => [
        ['id' => '1', 'sku' => 'SKU-A'],
        ['id' => '2', 'gtin' => '8001234567890'],
        ['id' => '3', 'aic' => '012345678'],
        ['id' => '4', 'dm' => 'RDM-77'],
        ['id' => '5', 'buyer_code' => 'BUYER-9'],
        ['id' => '6', 'sku' => 'UNKNOWN'],
    ]]));

    expect($order->lines->pluck('matched_by')->all())->toBe(['supplier_code', 'gtin', 'aic', 'dm', 'buyer_code', null])
        ->and($order->lines->pluck('match_status')->all())->toBe(['matched', 'matched', 'matched', 'matched', 'matched', 'unmatched'])
        ->and($order->match_status)->toBe('partial')
        ->and($order->unmatched_reasons)->toBe(['line:6'])
        ->and($order->lines[5]->product_id)->toBeNull();
});

it('keeps an unknown line as a free text line of the sales order', function (): void {
    paxHealthcareSetUp();

    $order = paxIngest(paxOrderXml(['lines' => [
        ['id' => '1', 'sku' => 'SKU-A', 'qty' => '2', 'price' => '25.00'],
        ['id' => '2', 'sku' => 'UNKNOWN', 'qty' => '1', 'price' => '40.00', 'name' => 'Special gauze'],
    ]]));

    $items = DB::table('sales_order_items')->where('sales_order_id', $order->sales_order_id)->orderBy('id')->get();

    expect($order->sales_order_id)->not->toBeNull()
        ->and($items)->toHaveCount(2)
        ->and($items[0]->product_id)->not->toBeNull()
        ->and($items[1]->product_id)->toBeNull()
        ->and($items[1]->description)->toBe('Special gauze')
        ->and((float) $items[1]->unit_price)->toBe(40.0);
});

it('leaves an order without a known customer unmatched, for the user to resolve', function (): void {
    $order = paxIngest(paxOrderXml(['lines' => [['id' => '1', 'sku' => 'UNKNOWN'], ['id' => '2', 'sku' => 'OTHER']]]));

    expect($order->match_status)->toBe('unmatched')
        ->and($order->unmatched_reasons)->toBe(['customer', 'line:1', 'line:2'])
        ->and($order->contact_id)->toBeNull()
        ->and($order->sales_order_id)->toBeNull()
        ->and($order->status)->toBe('received')
        ->and(DB::table('sales_orders')->count())->toBe(0);
});

it('matches only in part when the catalogue knows the lines but the customer is unknown', function (): void {
    paxProduct('SKU-A');

    $order = paxIngest(paxOrderXml());

    expect($order->match_status)->toBe('partial')->and($order->unmatched_reasons)->toBe(['customer'])->and($order->sales_order_id)->toBeNull();
});

// ------------------------------------------------------------ Idempotence and refusals

it('stores the same document received twice once', function (): void {
    paxHealthcareSetUp();
    $xml = paxOrderXml();

    $first = paxIngest($xml);
    $events = NsoOrderEvent::query()->count();
    $second = paxIngest($xml);

    expect($second->id)->toBe($first->id)
        ->and(NsoOrder::query()->count())->toBe(1)
        ->and(NsoOrderLine::query()->count())->toBe(1)
        ->and(DB::table('sales_orders')->count())->toBe(1)
        ->and(NsoOrderEvent::query()->count())->toBe($events);
});

it('recognises an order that names no endpoint of the buyer by its number', function (): void {
    $xml = paxOrderXml(['buyer_endpoint' => null]);

    $first = paxIngest($xml);
    $second = paxIngest($xml);

    expect($first->buyer_endpoint_id)->toBeNull()->and($second->id)->toBe($first->id)->and(NsoOrder::query()->count())->toBe(1)
        ->and(paxIngestError(paxOrderXml(['buyer_endpoint' => null, 'lines' => [['id' => '1', 'qty' => '99', 'price' => '25.00', 'sku' => 'SKU-A']]])))->toBe('duplicate_order');
});

it('refuses the same order identifier with a different content', function (): void {
    paxIngest(paxOrderXml());

    expect(paxIngestError(paxOrderXml(['lines' => [['id' => '1', 'qty' => '99', 'price' => '25.00', 'sku' => 'SKU-A']]])))->toBe('duplicate_order')
        ->and(NsoOrder::query()->count())->toBe(1);
});

it('accepts the same order identifier from another buyer', function (): void {
    paxIngest(paxOrderXml());

    $other = paxIngest(paxOrderXml(['buyer_endpoint' => ['0201', 'UFOTHR'], 'buyer_name' => 'ASL Milano']));

    expect(NsoOrder::query()->count())->toBe(2)->and($other->buyer_endpoint_id)->toBe('0201:UFOTHR');
});

it('refuses an order addressed to another supplier and accepts one that names none', function (): void {
    expect(paxIngestError(paxOrderXml(['supplier_vat' => 'IT01234567897'])))->toBe('supplier_mismatch')
        ->and(NsoOrder::query()->count())->toBe(0)
        ->and(paxIngestError(paxOrderXml(['supplier_vat' => ''])))->toBe('none');
});

it('refuses a document that cannot be read', function (): void {
    expect(paxIngestError('<Order'))->toBe('xml_invalid')
        ->and(paxIngestError('<Invoice xmlns="urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"/>'))->toBe('unsupported_document')
        ->and(paxIngestError(paxOrderXml(['id' => ''])))->toBe('order_id_missing')
        ->and(paxIngestError(paxOrderXml(['date' => 'yesterday'])))->toBe('issue_date_invalid')
        ->and(paxIngestError(paxOrderXml(['root' => 'OrderChange', 'related' => 'ORD-0000'])))->toBe('original_not_found');
});

// ------------------------------------------------------------ Changes and cancellations

it('replaces the lines of an order with the ones of the change and flags it as modified', function (): void {
    paxHealthcareSetUp();
    $order = paxIngest(paxOrderXml(['lines' => [
        ['id' => '1', 'qty' => '10', 'price' => '25.00', 'sku' => 'SKU-A'],
        ['id' => '2', 'qty' => '5', 'price' => '10.00', 'sku' => 'SKU-B'],
    ]]));

    $changed = paxIngest(paxOrderXml([
        'root' => 'OrderChange', 'id' => 'CHG-1', 'related' => 'ORD-9001', 'cig' => PAX_CIG_2,
        'lines' => [['id' => '1', 'qty' => '20', 'price' => '25.00', 'sku' => 'SKU-A']],
    ]));

    expect($changed->id)->toBe($order->id)
        ->and($changed->status)->toBe('modified')
        ->and($changed->match_status)->toBe('matched')
        ->and($changed->cig)->toBe(PAX_CIG_2)
        ->and($changed->total_net)->toBe('500.00')
        ->and($changed->lines)->toHaveCount(1)
        ->and($changed->lines[0]->quantity)->toBe('20.0000')
        ->and(NsoOrderLine::query()->where('nso_order_id', $order->id)->count())->toBe(1)
        ->and(NsoOrder::query()->where('document_kind', 'order_change')->value('related_order_id'))->toBe($order->id);

    $event = NsoOrderEvent::query()->where('nso_order_id', $order->id)->where('type', 'changed')->firstOrFail();

    expect($event->from_status)->toBe('received')->and($event->to_status)->toBe('modified')->and($event->payload['sales_order_review'])->toBeTrue();
});

it('keeps the lines of an order when the change states none', function (): void {
    paxHealthcareSetUp();
    $order = paxIngest(paxOrderXml(['lines' => [['id' => '1', 'sku' => 'SKU-A'], ['id' => '2', 'sku' => 'SKU-B']]]));

    $changed = paxIngest(paxOrderXml(['root' => 'OrderChange', 'id' => 'CHG-2', 'related' => 'ORD-9001', 'lines' => []]));

    expect($changed->id)->toBe($order->id)->and($changed->status)->toBe('modified')->and($changed->lines)->toHaveCount(2);
});

it('cancels the order and its sales order when the entity revokes it', function (): void {
    paxHealthcareSetUp();
    $order = paxIngest(paxOrderXml());

    $cancelled = paxIngest(paxOrderXml(['root' => 'OrderCancellation', 'id' => 'CAN-1', 'related' => 'ORD-9001', 'note' => 'Withdrawn by the entity']));

    expect($cancelled->id)->toBe($order->id)
        ->and($cancelled->status)->toBe('cancelled')
        ->and($cancelled->response_note)->toBe('Withdrawn by the entity')
        ->and(DB::table('sales_orders')->where('id', $order->sales_order_id)->value('status'))->toBe('cancelled')
        ->and(paxEventTypes($order))->toContain('cancelled')
        ->and(NsoOrder::query()->where('document_kind', 'order_cancellation')->count())->toBe(1);
});

it('cannot change or cancel an order that is already closed or invoiced', function (): void {
    paxIngest(paxOrderXml());
    NsoOrder::query()->where('document_kind', 'order')->update(['status' => 'invoiced']);

    expect(paxIngestError(paxOrderXml(['root' => 'OrderCancellation', 'id' => 'CAN-1', 'related' => 'ORD-9001'])))->toBe('order_invoiced')
        ->and(paxIngestError(paxOrderXml(['root' => 'OrderChange', 'id' => 'CHG-1', 'related' => 'ORD-9001'])))->toBe('order_closed');

    NsoOrder::query()->where('document_kind', 'order')->update(['status' => 'cancelled']);

    expect(paxIngestError(paxOrderXml(['root' => 'OrderChange', 'id' => 'CHG-2', 'related' => 'ORD-9001'])))->toBe('order_closed');
});

// ------------------------------------------------------------ The import endpoint

it('imports an order from its XML through the API', function (): void {
    paxHealthcareSetUp();

    $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml(['cig' => PAX_CIG])])
        ->assertCreated()
        ->assertJsonPath('success', true)
        ->assertJsonPath('message', 'NSO document received')
        ->assertJsonPath('data.status', 'received')
        ->assertJsonPath('data.cycle', 'simple')
        ->assertJsonPath('data.match_status', 'matched')
        ->assertJsonPath('data.order_id', 'ORD-9001')
        ->assertJsonPath('data.cig', PAX_CIG)
        ->assertJsonPath('data.received_via', 'manual_import')
        ->assertJsonPath('data.lines.0.line_id', '1')
        ->assertJsonPath('data.lines.0.match_status', 'matched')
        ->assertJsonPath('data.lines.0.quantity', '10.0000');
});

it('imports an order from an uploaded file and takes the cycle the user states', function (): void {
    $response = $this->postJson(PAX_API.'/nso/orders/import', [
        'file' => UploadedFile::fake()->createWithContent('order.xml', paxOrderXml()),
        'cycle' => 'complete',
    ])->assertCreated()->assertJsonPath('data.cycle', 'complete');

    expect(NsoOrder::query()->whereKey($response->json('data.id'))->exists())->toBeTrue();
});

it('shows an order with its lines and history', function (): void {
    paxHealthcareSetUp();
    $id = $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml()])->assertCreated()->json('data.id');

    $response = $this->getJson(PAX_API."/nso/orders/{$id}")->assertOk()->assertJsonPath('data.id', $id)->assertJsonCount(1, 'data.lines');

    expect(array_column($response->json('data.events'), 'type'))->toEqualCanonicalizing(['received', 'matched', 'sales_order_created']);
    $this->getJson(PAX_API.'/nso/orders/'.Str::uuid())->assertNotFound();
});

it('refuses an import without a document or with an unknown cycle', function (): void {
    $this->postJson(PAX_API.'/nso/orders/import', [])->assertUnprocessable()->assertJsonValidationErrors(['xml', 'file']);
    $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml(), 'cycle' => 'express'])->assertUnprocessable()->assertJsonValidationErrors('cycle');
});

it('answers the broken rules of an import with the localized message', function (string $xml, string $message): void {
    $response = $this->postJson(PAX_API.'/nso/orders/import', ['xml' => $xml])->assertUnprocessable()->assertJsonValidationErrors('nso');

    expect($response->json('errors.nso.0'))->toBe($message)->and(NsoOrder::query()->count())->toBe(0);
})->with([
    'not XML' => ['not xml', 'The file is not valid XML.'],
    'another document' => ['<Invoice xmlns="urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"/>', 'Unsupported document: UBL 2.1 Order, OrderResponse, OrderChange and OrderCancellation are accepted.'],
    'DOCTYPE' => ['<?xml version="1.0"?><!DOCTYPE Order [<!ENTITY a "b">]><Order/>', 'The file is not valid XML.'],
]);

it('answers a supplier mismatch and a conflicting duplicate with the localized message', function (): void {
    $mismatch = $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml(['supplier_vat' => 'IT01234567897'])])->assertUnprocessable();

    expect($mismatch->json('errors.nso.0'))->toBe('The order is addressed to another supplier (VAT 01234567897).');

    $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml()])->assertCreated();
    $duplicate = $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml(['lines' => [['id' => '1', 'qty' => '99', 'price' => '1.00']]])])->assertUnprocessable();

    expect($duplicate->json('errors.nso.0'))->toBe('The order ORD-9001 was already received with different content.');
});

it('answers in Italian when the user works in Italian', function (): void {
    $response = $this->withHeader('X-Language-Code', 'it')->postJson(PAX_API.'/nso/orders/import', ['xml' => 'not xml'])->assertUnprocessable();

    expect($response->json('errors.nso.0'))->toBe('Il file non è un XML valido.');
});
