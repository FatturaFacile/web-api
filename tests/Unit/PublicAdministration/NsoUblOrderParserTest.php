<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Enums\NsoDocumentKind;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Domain\Services\NsoUblOrderParser;

const PA_UBL_CAC = 'urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2';
const PA_UBL_CBC = 'urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2';

/**
 * A small UBL 2.1 document of the NSO. Every part can be replaced by name; the defaults make a valid simple order of one line.
 *
 * @param  array<string, string>  $parts  id, date, profile, customization, header, buyer, seller, lines, totals
 */
function paUbl(string $root = 'Order', array $parts = []): string
{
    $parts += [
        'id' => '<cbc:ID>ORD-100</cbc:ID>',
        'date' => '<cbc:IssueDate>2027-01-15</cbc:IssueDate>',
        'profile' => '<cbc:ProfileID>urn:fdc:peppol.eu:poacc:bis:ordering:3</cbc:ProfileID>',
        'customization' => '',
        'header' => '',
        'buyer' => paUblParty('BuyerCustomerParty', '<cbc:EndpointID schemeID="0201">UFABCD</cbc:EndpointID>', 'ASL Roma 1'),
        'seller' => paUblParty('SellerSupplierParty', '<cbc:EndpointID schemeID="9906">00811720580</cbc:EndpointID>', 'Rossi Srl', 'IT00811720580'),
        'lines' => paUblLine(),
        'totals' => '',
    ];

    return '<?xml version="1.0" encoding="UTF-8"?>'
        .'<'.$root.' xmlns="urn:oasis:names:specification:ubl:schema:xsd:'.$root.'-2" xmlns:cac="'.PA_UBL_CAC.'" xmlns:cbc="'.PA_UBL_CBC.'">'
        .'<cbc:UBLVersionID>2.1</cbc:UBLVersionID>'.$parts['customization'].$parts['profile'].$parts['id'].$parts['date']
        .'<cbc:DocumentCurrencyCode>eur</cbc:DocumentCurrencyCode>'
        .$parts['header'].$parts['buyer'].$parts['seller'].$parts['totals'].$parts['lines']
        .'</'.$root.'>';
}

function paUblParty(string $wrapper, string $endpoint, string $name, ?string $vat = null, string $identification = '', ?string $legalId = null): string
{
    return '<cac:'.$wrapper.'><cac:Party>'.$endpoint.$identification
        .'<cac:PartyName><cbc:Name>'.$name.' (trade)</cbc:Name></cac:PartyName>'
        .($vat !== null ? '<cac:PartyTaxScheme><cbc:CompanyID>'.$vat.'</cbc:CompanyID></cac:PartyTaxScheme>' : '')
        .'<cac:PartyLegalEntity><cbc:RegistrationName>'.$name.'</cbc:RegistrationName>'.($legalId !== null ? '<cbc:CompanyID>'.$legalId.'</cbc:CompanyID>' : '').'</cac:PartyLegalEntity>'
        .'</cac:Party></cac:'.$wrapper.'>';
}

function paUblLine(string $id = '1', string $quantity = '10', string $price = '25.00', string $total = '250.00', string $item = ''): string
{
    return '<cac:OrderLine><cac:LineItem>'
        .($id !== '' ? '<cbc:ID>'.$id.'</cbc:ID>' : '')
        .($quantity !== '' ? '<cbc:Quantity unitCode="C62">'.$quantity.'</cbc:Quantity>' : '')
        .($total !== '' ? '<cbc:LineExtensionAmount currencyID="EUR">'.$total.'</cbc:LineExtensionAmount>' : '')
        .'<cac:Price><cbc:PriceAmount currencyID="EUR">'.$price.'</cbc:PriceAmount></cac:Price>'
        .'<cac:Item><cbc:Name>Siringa</cbc:Name><cac:ClassifiedTaxCategory><cbc:Percent>22</cbc:Percent></cac:ClassifiedTaxCategory>'.$item.'</cac:Item>'
        .'</cac:LineItem></cac:OrderLine>';
}

function paUblErrorCode(string $xml): string
{
    try {
        (new NsoUblOrderParser)->parse($xml);
    } catch (NsoOrderException $e) {
        return $e->errorCode;
    }

    return 'none';
}

it('reads the header of a simple order', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'header' => '<cbc:Note>Urgent delivery</cbc:Note><cac:Delivery><cac:DeliveryLocation><cbc:Name>Pharmacy</cbc:Name><cac:Address><cbc:StreetName>Via Roma 1</cbc:StreetName><cbc:CityName>Roma</cbc:CityName><cbc:PostalZone>00100</cbc:PostalZone><cac:Country><cbc:IdentificationCode>IT</cbc:IdentificationCode></cac:Country></cac:Address></cac:DeliveryLocation><cac:RequestedDeliveryPeriod><cbc:StartDate>2027-02-01</cbc:StartDate></cac:RequestedDeliveryPeriod></cac:Delivery>',
    ]));

    expect($order->kind)->toBe(NsoDocumentKind::Order)
        ->and($order->cycle)->toBe(NsoCycle::Simple)
        ->and($order->orderId)->toBe('ORD-100')
        ->and($order->issueDate)->toBe('2027-01-15')
        ->and($order->relatedOrderId)->toBeNull()
        ->and($order->currency)->toBe('EUR')
        ->and($order->note)->toBe('Urgent delivery')
        ->and($order->delivery)->toBe(['name' => 'Pharmacy', 'street' => 'Via Roma 1', 'postal_code' => '00100', 'city' => 'Roma', 'country' => 'IT', 'requested_date' => '2027-02-01'])
        ->and($order->lines)->toHaveCount(1);
});

it('derives the ordering cycle from the profile of the document', function (string $profile, NsoCycle $cycle): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', ['profile' => '<cbc:ProfileID>'.$profile.'</cbc:ProfileID>']));

    expect($order->cycle)->toBe($cycle);
})->with([
    'simple ordering' => ['urn:fdc:peppol.eu:poacc:bis:ordering:3', NsoCycle::Simple],
    'complete ordering (order agreement)' => ['urn:fdc:peppol.eu:poacc:bis:order_agreement:3', NsoCycle::Complete],
    'complete ordering by name' => ['Ordinazione completa', NsoCycle::Complete],
    'pre-agreed ordering (Italian)' => ['urn:www.nso-ordini.it:profile:preconcordato:1', NsoCycle::PreAgreed],
    'pre-agreed ordering (English)' => ['urn:example:pre-agreed:1', NsoCycle::PreAgreed],
    'pre-agreed with underscore' => ['urn:example:pre_agreed:1', NsoCycle::PreAgreed],
]);

it('reads the cycle from the customization identifier too', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'profile' => '',
        'customization' => '<cbc:CustomizationID>urn:example:preconcordato</cbc:CustomizationID>',
    ]));

    expect($order->cycle)->toBe(NsoCycle::PreAgreed);
});

it('lets the caller state the cycle', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', ['profile' => '<cbc:ProfileID>urn:example:order_agreement</cbc:ProfileID>']), NsoCycle::PreAgreed);

    expect($order->cycle)->toBe(NsoCycle::PreAgreed);
});

it('reads the answers and changes of the complete cycle with the order they refer to', function (string $root, NsoDocumentKind $kind): void {
    $order = (new NsoUblOrderParser)->parse(paUbl($root, [
        'header' => '<cac:OrderReference><cbc:ID>ORD-77</cbc:ID></cac:OrderReference>',
    ]));

    expect($order->kind)->toBe($kind)
        ->and($order->cycle)->toBe(NsoCycle::Complete)
        ->and($order->relatedOrderId)->toBe('ORD-77');
})->with([
    'order response' => ['OrderResponse', NsoDocumentKind::OrderResponse],
    'order change' => ['OrderChange', NsoDocumentKind::OrderChange],
    'order cancellation' => ['OrderCancellation', NsoDocumentKind::OrderCancellation],
]);

it('reads the parties and their endpoints, the IPA code of the buyer among them', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'buyer' => paUblParty(
            'BuyerCustomerParty',
            '<cbc:EndpointID schemeID="0201">ABC123</cbc:EndpointID>',
            'ASL Roma 1',
            'it01234567897',
            '<cac:PartyIdentification><cbc:ID schemeID="0201">ufabcd</cbc:ID></cac:PartyIdentification>',
            'rssmra85t10a562s',
        ),
    ]));

    expect($order->buyer)->toBe([
        'name' => 'ASL Roma 1',
        'vat' => '01234567897',
        'fiscal_code' => 'RSSMRA85T10A562S',
        'ipa_code' => 'UFABCD',
        'endpoint_id' => '0201:ABC123',
    ])->and($order->supplierEndpointId)->toBe('9906:00811720580')
        ->and($order->supplierVat)->toBe('00811720580');
});

it('takes the IPA code from an endpoint of the IPA scheme and ignores other schemes', function (): void {
    $parser = new NsoUblOrderParser;

    expect($parser->parse(paUbl())->buyer['ipa_code'])->toBe('UFABCD')
        ->and($parser->parse(paUbl('Order', ['buyer' => paUblParty('BuyerCustomerParty', '<cbc:EndpointID schemeID="9906">01234567897</cbc:EndpointID>', 'ASL')]))->buyer['ipa_code'])->toBeNull();
});

it('keeps an endpoint that already carries its scheme', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'buyer' => paUblParty('BuyerCustomerParty', '<cbc:EndpointID schemeID="0201">0201:ABC123</cbc:EndpointID>', 'ASL'),
    ]));

    expect($order->buyer['endpoint_id'])->toBe('0201:ABC123');
});

it('reads the CIG and the CUP of the header from the typed document references', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'header' => '<cac:AdditionalDocumentReference><cbc:ID>z1a2b3c4d5</cbc:ID><cbc:DocumentTypeCode>CIG</cbc:DocumentTypeCode></cac:AdditionalDocumentReference>'
            .'<cac:AdditionalDocumentReference><cbc:ID>j12f20000230001</cbc:ID><cbc:DocumentDescription>CUP</cbc:DocumentDescription></cac:AdditionalDocumentReference>',
    ]));

    expect($order->cig)->toBe('Z1A2B3C4D5')->and($order->cup)->toBe('J12F20000230001')->and($order->commessa)->toBeNull();
});

it('reads a code typed by the scheme of its identifier', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'header' => '<cac:AdditionalDocumentReference><cbc:ID schemeID="CIG">8123456789</cbc:ID></cac:AdditionalDocumentReference>',
    ]));

    expect($order->cig)->toBe('8123456789');
});

it('reads the CUP from the project reference and the commessa from the contract', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'header' => '<cac:ProjectReference><cbc:ID>J12F20000230001</cbc:ID></cac:ProjectReference><cac:Contract><cbc:ID>COM-2027</cbc:ID></cac:Contract>',
    ]));

    expect($order->cup)->toBe('J12F20000230001')->and($order->commessa)->toBe('COM-2027')->and($order->cig)->toBeNull()
        ->and($order->triplet()->agreementCode())->toBe('#COM-2027#');
});

it('takes a contract identifier shaped like a CIG as the CIG when none is stated', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', ['header' => '<cac:Contract><cbc:ID>8123456789</cbc:ID></cac:Contract>']));

    expect($order->cig)->toBe('8123456789')->and($order->commessa)->toBeNull();
});

it('reads the identification codes and the references of a line', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'header' => '<cac:AdditionalDocumentReference><cbc:ID>Z1A2B3C4D5</cbc:ID><cbc:DocumentTypeCode>CIG</cbc:DocumentTypeCode></cac:AdditionalDocumentReference><cac:ProjectReference><cbc:ID>J12F20000230001</cbc:ID></cac:ProjectReference>',
        'lines' => paUblLine('1', '10', '25.00', '250.00',
            '<cbc:Description>Syringe 5 ml</cbc:Description>'
            .'<cac:BuyersItemIdentification><cbc:ID>BUY-1</cbc:ID></cac:BuyersItemIdentification>'
            .'<cac:SellersItemIdentification><cbc:ID>SKU-1</cbc:ID></cac:SellersItemIdentification>'
            .'<cac:StandardItemIdentification><cbc:ID schemeID="0160">8001234567890</cbc:ID></cac:StandardItemIdentification>'
            .'<cac:CommodityClassification><cbc:ItemClassificationCode listID="CPV">33141320</cbc:ItemClassificationCode></cac:CommodityClassification>'
            .'<cac:AdditionalItemProperty><cbc:Name>AIC</cbc:Name><cbc:Value>012345678</cbc:Value></cac:AdditionalItemProperty>'
            .'<cac:AdditionalItemProperty><cbc:Name>DM</cbc:Name><cbc:Value>1234567/R</cbc:Value></cac:AdditionalItemProperty>'
            .'<cac:AdditionalItemProperty><cbc:Name>CIG</cbc:Name><cbc:Value>8123456789</cbc:Value></cac:AdditionalItemProperty>',
        ),
    ]));

    expect($order->lines)->toBe([[
        'line_id' => '1',
        'description' => 'Syringe 5 ml',
        'item_name' => 'Siringa',
        'quantity' => '10',
        'unit_code' => 'C62',
        'unit_price' => '25.00',
        'line_total' => '250.00',
        'vat_rate' => '22',
        'aic_code' => '012345678',
        'dm_code' => '1234567/R',
        'cpv_code' => '33141320',
        'gtin' => '8001234567890',
        'supplier_item_code' => 'SKU-1',
        'buyer_item_code' => 'BUY-1',
        'cig' => '8123456789',
        'cup' => 'J12F20000230001',
    ]]);
});

it('recognises the AIC and the device registry code by the scheme of the identification or the list of the classification', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'lines' => paUblLine('1', '1', '5.00', '5.00',
            '<cac:StandardItemIdentification><cbc:ID schemeID="AIC">987654321</cbc:ID></cac:StandardItemIdentification>'
            .'<cac:StandardItemIdentification><cbc:ID schemeID="RDM">7654321</cbc:ID></cac:StandardItemIdentification>')
        .paUblLine('2', '1', '5.00', '5.00',
            '<cac:StandardItemIdentification><cbc:ID>8001234567890</cbc:ID></cac:StandardItemIdentification>'
            .'<cac:CommodityClassification><cbc:ItemClassificationCode listID="AIC">111222333</cbc:ItemClassificationCode></cac:CommodityClassification>'
            .'<cac:CommodityClassification><cbc:ItemClassificationCode listID="BDR">555</cbc:ItemClassificationCode></cac:CommodityClassification>'),
    ]));

    expect($order->lines[0]['aic_code'])->toBe('987654321')
        ->and($order->lines[0]['dm_code'])->toBe('7654321')
        ->and($order->lines[1]['gtin'])->toBe('8001234567890')
        ->and($order->lines[1]['aic_code'])->toBe('111222333')
        ->and($order->lines[1]['dm_code'])->toBe('555');
});

it('numbers a line without identifier and fills in the missing amounts', function (): void {
    $order = (new NsoUblOrderParser)->parse(paUbl('Order', [
        'lines' => paUblLine('', '', '2.50', '').paUblLine('', '4', '2.50', ''),
    ]));

    expect($order->lines[0]['line_id'])->toBe('1')
        ->and($order->lines[0]['quantity'])->toBe('1')
        ->and($order->lines[0]['line_total'])->toBe('2.50')
        ->and($order->lines[1]['line_id'])->toBe('2')
        ->and($order->lines[1]['line_total'])->toBe('10.00');
});

it('adds up the lines when the document states no monetary total, and reads the totals when it does', function (): void {
    $parser = new NsoUblOrderParser;
    $computed = $parser->parse(paUbl('Order', ['lines' => paUblLine('1', '2', '50.00', '100.00').paUblLine('2', '1', '100.00', '100.00')]));
    $stated = $parser->parse(paUbl('Order', [
        'totals' => '<cac:AnticipatedMonetaryTotal><cbc:LineExtensionAmount>300.00</cbc:LineExtensionAmount><cbc:PayableAmount>366.00</cbc:PayableAmount></cac:AnticipatedMonetaryTotal>',
    ]));

    expect($computed->totalNet)->toBe('200.00')->and($computed->totalGross)->toBe('244.00')
        ->and($stated->totalNet)->toBe('300.00')->and($stated->totalGross)->toBe('366.00');
});

it('refuses a document without an order identifier or with a bad issue date', function (): void {
    expect(paUblErrorCode(paUbl('Order', ['id' => '<cbc:ID>  </cbc:ID>'])))->toBe('order_id_missing')
        ->and(paUblErrorCode(paUbl('Order', ['id' => ''])))->toBe('order_id_missing')
        ->and(paUblErrorCode(paUbl('Order', ['date' => '<cbc:IssueDate>15/01/2027</cbc:IssueDate>'])))->toBe('issue_date_invalid')
        ->and(paUblErrorCode(paUbl('Order', ['date' => ''])))->toBe('issue_date_invalid');
});

it('refuses a document that is not well formed XML', function (string $xml): void {
    expect(paUblErrorCode($xml))->toBe('xml_invalid');
})->with([
    'text' => ['not xml'],
    'empty' => [''],
    'unclosed' => ['<Order xmlns="urn:oasis:names:specification:ubl:schema:xsd:Order-2"><cbc:ID>'],
]);

it('refuses a document with a DOCTYPE, so no entity is ever expanded or fetched', function (): void {
    $external = '<?xml version="1.0"?><!DOCTYPE Order [<!ENTITY xxe SYSTEM "file:///etc/passwd">]>'
        .'<Order xmlns="urn:oasis:names:specification:ubl:schema:xsd:Order-2" xmlns:cbc="'.PA_UBL_CBC.'"><cbc:ID>&xxe;</cbc:ID><cbc:IssueDate>2027-01-15</cbc:IssueDate></Order>';
    $internal = '<?xml version="1.0"?><!DOCTYPE Order [<!ENTITY a "aaaaaaaaaa"><!ENTITY b "&a;&a;&a;&a;">]>'
        .'<Order xmlns="urn:oasis:names:specification:ubl:schema:xsd:Order-2" xmlns:cbc="'.PA_UBL_CBC.'"><cbc:ID>&b;</cbc:ID><cbc:IssueDate>2027-01-15</cbc:IssueDate></Order>';

    expect(paUblErrorCode($external))->toBe('xml_invalid')->and(paUblErrorCode($internal))->toBe('xml_invalid');
});

it('refuses a document that is not an order of the NSO', function (): void {
    $invoice = '<?xml version="1.0"?><Invoice xmlns="urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"><ID>1</ID></Invoice>';

    expect(paUblErrorCode($invoice))->toBe('unsupported_document');
});
