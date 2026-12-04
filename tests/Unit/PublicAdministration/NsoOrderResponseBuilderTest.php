<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\Enums\NsoDocumentKind;
use Modules\PublicAdministration\Domain\Enums\NsoResponseAction;
use Modules\PublicAdministration\Domain\Services\NsoOrderResponseBuilder;
use Modules\PublicAdministration\Domain\Services\NsoUblOrderParser;

/**
 * @param  array{name: ?string, endpoint_id: ?string}|null  $supplier
 * @param  array{name: ?string, endpoint_id: ?string}|null  $buyer
 * @param  list<array{line_id: string, quantity: string, unit_price: string}>  $lines
 */
function paResponseXml(NsoResponseAction $action, ?string $note = null, array $lines = [], ?array $supplier = null, ?array $buyer = null): string
{
    return (new NsoOrderResponseBuilder)->build(
        $action,
        'ORD-100',
        '2027-01-15',
        '2027-01-16',
        'EUR',
        $supplier ?? ['name' => 'Rossi Srl', 'endpoint_id' => '9906:00811720580'],
        $buyer ?? ['name' => 'ASL Roma 1', 'endpoint_id' => '0201:UFABCD'],
        $note,
        $lines,
    );
}

function paResponseQuery(string $xml, string $path): DOMXPath
{
    $document = new DOMDocument;
    $document->loadXML($xml);
    $xp = new DOMXPath($document);
    $xp->registerNamespace('cac', 'urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2');
    $xp->registerNamespace('cbc', 'urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2');

    return $xp;
}

function paResponseValue(string $xml, string $path): ?string
{
    $node = paResponseQuery($xml, $path)->query($path)?->item(0);

    return $node?->textContent;
}

it('maps the answers to the codes of the order response', function (): void {
    expect(NsoOrderResponseBuilder::CODES)->toBe(['accept' => 'AP', 'reject' => 'RE', 'change' => 'CA']);
});

it('builds the acceptance of an order as an order response coded AP', function (): void {
    $xml = paResponseXml(NsoResponseAction::Accept, 'Will ship on Monday');
    $xp = paResponseQuery($xml, '/');

    expect($xp->document->documentElement->localName)->toBe('OrderResponse')
        ->and($xp->document->documentElement->namespaceURI)->toBe('urn:oasis:names:specification:ubl:schema:xsd:OrderResponse-2')
        ->and(paResponseValue($xml, '/*/cbc:OrderResponseCode'))->toBe('AP')
        ->and(paResponseValue($xml, '/*/cbc:ID'))->toBe('R-ORD-100')
        ->and(paResponseValue($xml, '/*/cbc:IssueDate'))->toBe('2027-01-16')
        ->and(paResponseValue($xml, '/*/cbc:DocumentCurrencyCode'))->toBe('EUR')
        ->and(paResponseValue($xml, '/*/cbc:Note'))->toBe('Will ship on Monday')
        ->and(paResponseValue($xml, '/*/cac:OrderReference/cbc:ID'))->toBe('ORD-100')
        ->and(paResponseValue($xml, '/*/cac:OrderReference/cbc:IssueDate'))->toBe('2027-01-15')
        ->and($xp->query('/*/cac:OrderLine')->length)->toBe(0);
});

it('builds the rejection of an order coded RE', function (): void {
    $xml = paResponseXml(NsoResponseAction::Reject, 'Out of stock');

    expect(paResponseValue($xml, '/*/cbc:OrderResponseCode'))->toBe('RE')
        ->and(paResponseValue($xml, '/*/cbc:Note'))->toBe('Out of stock');
});

it('leaves the note out when the answer has none', function (): void {
    $xml = paResponseXml(NsoResponseAction::Accept);

    expect(paResponseQuery($xml, '/')->query('/*/cbc:Note')->length)->toBe(0);
});

it('builds the acceptance with changes coded CA with the lines as the supplier confirms them', function (): void {
    $xml = paResponseXml(NsoResponseAction::Change, null, [
        ['line_id' => '1', 'quantity' => '8', 'unit_price' => '24.50'],
        ['line_id' => '2', 'quantity' => '3', 'unit_price' => '10.00'],
    ]);
    $xp = paResponseQuery($xml, '/');

    expect(paResponseValue($xml, '/*/cbc:OrderResponseCode'))->toBe('CA')
        ->and($xp->query('/*/cac:OrderLine')->length)->toBe(2)
        ->and(paResponseValue($xml, '/*/cac:OrderLine[2]/cac:LineItem/cbc:ID'))->toBe('2')
        ->and(paResponseValue($xml, '/*/cac:OrderLine[1]/cac:LineItem/cbc:Quantity'))->toBe('8')
        ->and($xp->query('/*/cac:OrderLine[1]/cac:LineItem/cbc:Quantity/@unitCode')->item(0)?->nodeValue)->toBe('C62')
        ->and(paResponseValue($xml, '/*/cac:OrderLine[1]/cac:LineItem/cac:Price/cbc:PriceAmount'))->toBe('24.50')
        ->and($xp->query('/*/cac:OrderLine[1]/cac:LineItem/cac:Price/cbc:PriceAmount/@currencyID')->item(0)?->nodeValue)->toBe('EUR');
});

it('lists the lines only on an acceptance with changes', function (): void {
    $xml = paResponseXml(NsoResponseAction::Accept, null, [['line_id' => '1', 'quantity' => '8', 'unit_price' => '24.50']]);

    expect(paResponseQuery($xml, '/')->query('/*/cac:OrderLine')->length)->toBe(0);
});

it('builds the cancellation of an order as an order cancellation with its note', function (): void {
    $xml = paResponseXml(NsoResponseAction::Cancel, 'Customer withdrew the order');
    $xp = paResponseQuery($xml, '/');

    expect($xp->document->documentElement->localName)->toBe('OrderCancellation')
        ->and($xp->document->documentElement->namespaceURI)->toBe('urn:oasis:names:specification:ubl:schema:xsd:OrderCancellation-2')
        ->and(paResponseValue($xml, '/*/cbc:CancellationNote'))->toBe('Customer withdrew the order')
        ->and($xp->query('/*/cbc:OrderResponseCode')->length)->toBe(0)
        ->and($xp->query('/*/cbc:DocumentCurrencyCode')->length)->toBe(0)
        ->and(paResponseValue($xml, '/*/cac:OrderReference/cbc:ID'))->toBe('ORD-100');
});

it('names the parties with their endpoint scheme and identifier', function (): void {
    $xml = paResponseXml(NsoResponseAction::Accept);
    $xp = paResponseQuery($xml, '/');

    expect(paResponseValue($xml, '/*/cac:SellerSupplierParty/cac:Party/cbc:EndpointID'))->toBe('00811720580')
        ->and($xp->query('/*/cac:SellerSupplierParty/cac:Party/cbc:EndpointID/@schemeID')->item(0)?->nodeValue)->toBe('9906')
        ->and(paResponseValue($xml, '/*/cac:BuyerCustomerParty/cac:Party/cbc:EndpointID'))->toBe('UFABCD')
        ->and($xp->query('/*/cac:BuyerCustomerParty/cac:Party/cbc:EndpointID/@schemeID')->item(0)?->nodeValue)->toBe('0201')
        ->and(paResponseValue($xml, '/*/cac:BuyerCustomerParty/cac:Party/cac:PartyName/cbc:Name'))->toBe('ASL Roma 1');
});

it('leaves out the endpoint and the name a party does not have', function (): void {
    $xml = paResponseXml(NsoResponseAction::Accept, null, [], ['name' => null, 'endpoint_id' => null], ['name' => 'ASL', 'endpoint_id' => 'no-scheme']);
    $xp = paResponseQuery($xml, '/');

    expect($xp->query('/*/cac:SellerSupplierParty/cac:Party/*')->length)->toBe(0)
        ->and($xp->query('/*/cac:BuyerCustomerParty/cac:Party/cbc:EndpointID')->length)->toBe(0)
        ->and(paResponseValue($xml, '/*/cac:BuyerCustomerParty/cac:Party/cac:PartyName/cbc:Name'))->toBe('ASL');
});

it('escapes the text of the note', function (): void {
    $xml = paResponseXml(NsoResponseAction::Reject, 'Price < cost & "terms"');

    expect(paResponseValue($xml, '/*/cbc:Note'))->toBe('Price < cost & "terms"');
});

it('produces a document the NSO parser reads back, in the same cycle of the order', function (): void {
    $response = (new NsoUblOrderParser)->parse(paResponseXml(NsoResponseAction::Change, null, [['line_id' => '1', 'quantity' => '8', 'unit_price' => '24.50']]));
    $cancellation = (new NsoUblOrderParser)->parse(paResponseXml(NsoResponseAction::Cancel, 'Withdrawn'));

    expect($response->kind)->toBe(NsoDocumentKind::OrderResponse)
        ->and($response->relatedOrderId)->toBe('ORD-100')
        ->and($response->supplierEndpointId)->toBe('9906:00811720580')
        ->and($response->buyer['endpoint_id'])->toBe('0201:UFABCD')
        ->and($response->lines)->toHaveCount(1)
        ->and($response->lines[0]['quantity'])->toBe('8')
        ->and($cancellation->kind)->toBe(NsoDocumentKind::OrderCancellation)
        ->and($cancellation->relatedOrderId)->toBe('ORD-100');
});
