<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Services;

use DOMDocument;
use DOMElement;
use Modules\PublicAdministration\Domain\Enums\NsoResponseAction;

/**
 * Builds the UBL 2.1 answer of the supplier to an NSO order: an OrderResponse (accepted AP, rejected RE, accepted with changes CA, with the lines as the supplier
 * confirms them) or an OrderCancellation. The profile and customization identifiers are the ones of the received order, so the answer stays in its cycle.
 */
final class NsoOrderResponseBuilder
{
    private const string CAC = 'urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2';

    private const string CBC = 'urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2';

    public const array CODES = ['accept' => 'AP', 'reject' => 'RE', 'change' => 'CA'];

    /**
     * @param  array{name: ?string, endpoint_id: ?string}  $supplier
     * @param  array{name: ?string, endpoint_id: ?string}  $buyer
     * @param  list<array{line_id: string, quantity: string, unit_price: string}>  $lines  the lines as confirmed (change only)
     */
    public function build(NsoResponseAction $action, string $orderId, string $orderDate, string $responseDate, string $currency, array $supplier, array $buyer, ?string $note = null, array $lines = []): string
    {
        $cancel = $action === NsoResponseAction::Cancel;
        $dom = new DOMDocument('1.0', 'UTF-8');
        $dom->formatOutput = true;
        $root = $dom->createElementNS(
            'urn:oasis:names:specification:ubl:schema:xsd:'.($cancel ? 'OrderCancellation' : 'OrderResponse').'-2',
            $cancel ? 'OrderCancellation' : 'OrderResponse',
        );
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:cac', self::CAC);
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:cbc', self::CBC);
        $dom->appendChild($root);

        $this->add($dom, $root, 'cbc:UBLVersionID', '2.1');
        $this->add($dom, $root, 'cbc:ID', 'R-'.$orderId);
        $this->add($dom, $root, 'cbc:IssueDate', $responseDate);

        if ($cancel) {
            $this->add($dom, $root, 'cbc:CancellationNote', (string) $note);
        } else {
            $this->add($dom, $root, 'cbc:OrderResponseCode', self::CODES[$action->value]);

            if ($note !== null && $note !== '') {
                $this->add($dom, $root, 'cbc:Note', $note);
            }

            $this->add($dom, $root, 'cbc:DocumentCurrencyCode', $currency);
        }

        $reference = $dom->createElementNS(self::CAC, 'cac:OrderReference');
        $this->add($dom, $reference, 'cbc:ID', $orderId);
        $this->add($dom, $reference, 'cbc:IssueDate', $orderDate);
        $root->appendChild($reference);

        $root->appendChild($this->party($dom, 'cac:SellerSupplierParty', $supplier));
        $root->appendChild($this->party($dom, 'cac:BuyerCustomerParty', $buyer));

        if ($action === NsoResponseAction::Change) {
            foreach ($lines as $line) {
                $wrapper = $dom->createElementNS(self::CAC, 'cac:OrderLine');
                $item = $dom->createElementNS(self::CAC, 'cac:LineItem');
                $this->add($dom, $item, 'cbc:ID', $line['line_id']);
                $quantity = $this->add($dom, $item, 'cbc:Quantity', self::plain($line['quantity']));
                $quantity->setAttribute('unitCode', 'C62');
                $price = $dom->createElementNS(self::CAC, 'cac:Price');
                $this->add($dom, $price, 'cbc:PriceAmount', $line['unit_price'])->setAttribute('currencyID', $currency);
                $item->appendChild($price);
                $wrapper->appendChild($item);
                $root->appendChild($wrapper);
            }
        }

        return (string) $dom->saveXML();
    }

    /**
     * @param  array{name: ?string, endpoint_id: ?string}  $party
     */
    private function party(DOMDocument $dom, string $name, array $party): DOMElement
    {
        $wrapper = $dom->createElementNS(self::CAC, $name);
        $element = $dom->createElementNS(self::CAC, 'cac:Party');

        if (($party['endpoint_id'] ?? null) !== null && str_contains((string) $party['endpoint_id'], ':')) {
            [$scheme, $value] = explode(':', (string) $party['endpoint_id'], 2);
            $this->add($dom, $element, 'cbc:EndpointID', $value)->setAttribute('schemeID', $scheme);
        }

        if (($party['name'] ?? null) !== null) {
            $partyName = $dom->createElementNS(self::CAC, 'cac:PartyName');
            $this->add($dom, $partyName, 'cbc:Name', (string) $party['name']);
            $element->appendChild($partyName);
        }

        $wrapper->appendChild($element);

        return $wrapper;
    }

    /**
     * A quantity without the trailing zeros of the fixed scale (8.0000 is written 8, 2.5000 is written 2.5).
     */
    private static function plain(string $value): string
    {
        return str_contains($value, '.') ? rtrim(rtrim($value, '0'), '.') : $value;
    }

    private function add(DOMDocument $dom, DOMElement $parent, string $name, string $value): DOMElement
    {
        $element = $dom->createElementNS(str_starts_with($name, 'cac:') ? self::CAC : self::CBC, $name);
        $element->appendChild($dom->createTextNode($value));
        $parent->appendChild($element);

        return $element;
    }
}
