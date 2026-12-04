<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Services;

use DOMDocument;
use DOMElement;
use DOMXPath;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Enums\NsoDocumentKind;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Domain\ValueObjects\NsoParsedOrder;

/**
 * Reads the UBL 2.1 documents of the NSO (Nodo Smistamento Ordini, PEPPOL network of the SSN): Order, OrderResponse, OrderChange and OrderCancellation.
 * Only well formed documents without a DOCTYPE are read (no external entity, no network access). The cycle (simple, complete, pre-agreed) comes from the
 * profile of the document unless the caller states it.
 *
 * @phpstan-import-type Line from NsoParsedOrder
 */
final class NsoUblOrderParser
{
    private const string CAC = 'urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2';

    private const string CBC = 'urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2';

    private const array ROOTS = [
        'Order' => NsoDocumentKind::Order,
        'OrderResponse' => NsoDocumentKind::OrderResponse,
        'OrderChange' => NsoDocumentKind::OrderChange,
        'OrderCancellation' => NsoDocumentKind::OrderCancellation,
    ];

    /**
     * @throws NsoOrderException when the XML is not a readable NSO document
     */
    public function parse(string $xml, ?NsoCycle $cycle = null): NsoParsedOrder
    {
        $document = $this->load($xml);
        $root = $document->documentElement;
        $kind = $root !== null ? (self::ROOTS[$root->localName] ?? null) : null;

        if ($root === null || $kind === null) {
            throw new NsoOrderException('unsupported_document');
        }

        $xp = new DOMXPath($document);
        $xp->registerNamespace('cac', self::CAC);
        $xp->registerNamespace('cbc', self::CBC);

        $orderId = $this->text($xp, '/*/cbc:ID');
        $issueDate = $this->text($xp, '/*/cbc:IssueDate');

        if ($orderId === null) {
            throw new NsoOrderException('order_id_missing');
        }

        if ($issueDate === null || preg_match('/^\d{4}-\d{2}-\d{2}$/', $issueDate) !== 1) {
            throw new NsoOrderException('issue_date_invalid');
        }

        $profile = strtolower((string) $this->text($xp, '/*/cbc:ProfileID').' '.(string) $this->text($xp, '/*/cbc:CustomizationID'));
        [$cig, $cup, $commessa] = $this->references($xp);
        $lines = $this->lines($xp, $cig, $cup);

        return new NsoParsedOrder(
            kind: $kind,
            cycle: $cycle ?? $this->cycleOf($kind, $profile),
            orderId: mb_substr($orderId, 0, 60),
            issueDate: $issueDate,
            relatedOrderId: $kind === NsoDocumentKind::Order ? null : $this->text($xp, '/*/cac:OrderReference/cbc:ID'),
            currency: strtoupper($this->text($xp, '/*/cbc:DocumentCurrencyCode') ?? 'EUR'),
            note: $this->text($xp, '/*/cbc:Note'),
            buyer: $this->party($xp, '/*/cac:BuyerCustomerParty/cac:Party'),
            supplierEndpointId: $this->party($xp, '/*/cac:SellerSupplierParty/cac:Party')['endpoint_id'],
            supplierVat: $this->party($xp, '/*/cac:SellerSupplierParty/cac:Party')['vat'],
            delivery: $this->delivery($xp),
            commessa: $commessa,
            cig: $cig,
            cup: $cup,
            totalNet: $this->amount($xp, ['/*/cac:AnticipatedMonetaryTotal/cbc:LineExtensionAmount', '/*/cac:LegalMonetaryTotal/cbc:LineExtensionAmount'], $this->sum($lines)),
            totalGross: $this->amount($xp, ['/*/cac:AnticipatedMonetaryTotal/cbc:PayableAmount', '/*/cac:LegalMonetaryTotal/cbc:PayableAmount'], $this->grossOf($lines)),
            lines: $lines,
        );
    }

    private function load(string $xml): DOMDocument
    {
        $previous = libxml_use_internal_errors(true);

        try {
            $document = new DOMDocument;

            if (trim($xml) === '' || ! $document->loadXML($xml, LIBXML_NONET | LIBXML_NOBLANKS)) {
                throw new NsoOrderException('xml_invalid');
            }

            if ($document->doctype !== null) {
                throw new NsoOrderException('xml_invalid');
            }

            return $document;
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }

    private function cycleOf(NsoDocumentKind $kind, string $profile): NsoCycle
    {
        if (preg_match('/pre[-_ ]?(concord|agreed)/', $profile) === 1) {
            return NsoCycle::PreAgreed;
        }

        if ($kind !== NsoDocumentKind::Order || str_contains($profile, 'order_agreement') || str_contains($profile, 'complet')) {
            return NsoCycle::Complete;
        }

        return NsoCycle::Simple;
    }

    /**
     * @return array<string, ?string>
     */
    private function party(DOMXPath $xp, string $base): array
    {
        $endpointNode = $this->first($xp, $base.'/cbc:EndpointID');
        $endpoint = $this->endpoint($endpointNode);
        $vat = $this->text($xp, $base.'/cac:PartyTaxScheme/cbc:CompanyID');
        $legalId = $this->text($xp, $base.'/cac:PartyLegalEntity/cbc:CompanyID');
        $ipa = null;

        foreach ($xp->query($base.'/cac:PartyIdentification/cbc:ID') ?: [] as $node) {
            if ($node instanceof DOMElement && $node->getAttribute('schemeID') === '0201' && PaCodeValidator::isValidIpaCode($node->textContent)) {
                $ipa = PaCodeValidator::normalize($node->textContent);
            }
        }

        if ($ipa === null && $endpointNode instanceof DOMElement && $endpointNode->getAttribute('schemeID') === '0201' && PaCodeValidator::isValidIpaCode($endpointNode->textContent)) {
            $ipa = PaCodeValidator::normalize($endpointNode->textContent);
        }

        return [
            'name' => $this->text($xp, $base.'/cac:PartyLegalEntity/cbc:RegistrationName') ?? $this->text($xp, $base.'/cac:PartyName/cbc:Name'),
            'vat' => $vat !== null ? strtoupper((string) preg_replace('/^IT/i', '', $vat)) : null,
            'fiscal_code' => $legalId !== null ? strtoupper($legalId) : null,
            'ipa_code' => $ipa,
            'endpoint_id' => $endpoint,
        ];
    }

    private function endpoint(?DOMElement $node): ?string
    {
        if ($node === null || trim($node->textContent) === '') {
            return null;
        }

        $value = trim($node->textContent);
        $scheme = $node->getAttribute('schemeID');

        return $scheme !== '' && ! str_contains($value, ':') ? $scheme.':'.$value : $value;
    }

    /**
     * @return array<string, ?string>
     */
    private function delivery(DOMXPath $xp): array
    {
        $base = '/*/cac:Delivery';

        return [
            'name' => $this->text($xp, $base.'/cac:DeliveryLocation/cbc:Name') ?? $this->text($xp, $base.'/cac:DeliveryParty/cac:PartyName/cbc:Name'),
            'street' => $this->text($xp, $base.'/cac:DeliveryLocation/cac:Address/cbc:StreetName'),
            'postal_code' => $this->text($xp, $base.'/cac:DeliveryLocation/cac:Address/cbc:PostalZone'),
            'city' => $this->text($xp, $base.'/cac:DeliveryLocation/cac:Address/cbc:CityName'),
            'country' => $this->text($xp, $base.'/cac:DeliveryLocation/cac:Address/cac:Country/cbc:IdentificationCode'),
            'requested_date' => $this->text($xp, $base.'/cac:RequestedDeliveryPeriod/cbc:StartDate') ?? $this->text($xp, $base.'/cac:RequestedDeliveryPeriod/cbc:EndDate'),
        ];
    }

    /**
     * CIG, CUP and agreement code (commessa) stated on the header: as typed document references, as the project reference (CUP) or as the contract identifier.
     *
     * @return array{0: ?string, 1: ?string, 2: ?string}
     */
    private function references(DOMXPath $xp): array
    {
        $cig = null;
        $cup = null;

        foreach ($xp->query('/*/cac:AdditionalDocumentReference') ?: [] as $reference) {
            if (! $reference instanceof DOMElement) {
                continue;
            }

            $kind = strtoupper($this->childText($xp, $reference, 'cbc:DocumentTypeCode').' '.$this->childText($xp, $reference, 'cbc:DocumentDescription').' '.$this->idScheme($xp, $reference));
            $value = PaCodeValidator::normalize($this->childText($xp, $reference, 'cbc:ID'));

            if ($value === '') {
                continue;
            }

            if (str_contains($kind, 'CIG')) {
                $cig ??= $value;
            } elseif (str_contains($kind, 'CUP')) {
                $cup ??= $value;
            }
        }

        $project = PaCodeValidator::normalize($this->text($xp, '/*/cac:ProjectReference/cbc:ID'));
        $cup ??= $project !== '' ? $project : null;

        $contract = trim((string) $this->text($xp, '/*/cac:Contract/cbc:ID'));
        $commessa = null;

        if ($contract !== '') {
            if ($cig === null && PaCodeValidator::isValidCig($contract)) {
                $cig = PaCodeValidator::normalize($contract);
            } else {
                $commessa = $contract;
            }
        }

        return [$cig, $cup, $commessa];
    }

    private function idScheme(DOMXPath $xp, DOMElement $reference): string
    {
        $id = $xp->query('cbc:ID', $reference)->item(0);

        return $id instanceof DOMElement ? $id->getAttribute('schemeID') : '';
    }

    /**
     * @return list<Line>
     */
    private function lines(DOMXPath $xp, ?string $headerCig, ?string $headerCup): array
    {
        $lines = [];

        foreach ($xp->query('/*/cac:OrderLine/cac:LineItem') ?: [] as $node) {
            if (! $node instanceof DOMElement) {
                continue;
            }

            $quantityNode = $xp->query('cbc:Quantity', $node)->item(0);
            $quantity = $quantityNode instanceof DOMElement ? $this->number($quantityNode->textContent, '1') : '1';
            $price = $this->number($this->childText($xp, $node, 'cac:Price/cbc:PriceAmount'), '0');
            $total = $this->childText($xp, $node, 'cbc:LineExtensionAmount');
            $properties = $this->properties($xp, $node);
            $identifiers = $this->identifiers($xp, $node, $properties);

            $lines[] = [
                'line_id' => mb_substr($this->childText($xp, $node, 'cbc:ID') !== '' ? $this->childText($xp, $node, 'cbc:ID') : (string) (count($lines) + 1), 0, 20),
                'description' => $this->nullable($this->childText($xp, $node, 'cac:Item/cbc:Description')),
                'item_name' => $this->nullable($this->childText($xp, $node, 'cac:Item/cbc:Name')),
                'quantity' => $quantity,
                'unit_code' => $quantityNode instanceof DOMElement && $quantityNode->getAttribute('unitCode') !== '' ? $quantityNode->getAttribute('unitCode') : null,
                'unit_price' => $price,
                'line_total' => $total !== '' ? $this->number($total, '0') : number_format((float) $quantity * (float) $price, 2, '.', ''),
                'vat_rate' => $this->number($this->childText($xp, $node, 'cac:Item/cac:ClassifiedTaxCategory/cbc:Percent'), '0'),
                'aic_code' => $identifiers['aic'],
                'dm_code' => $identifiers['dm'],
                'cpv_code' => $identifiers['cpv'],
                'gtin' => $identifiers['gtin'],
                'supplier_item_code' => $this->nullable($this->childText($xp, $node, 'cac:Item/cac:SellersItemIdentification/cbc:ID')),
                'buyer_item_code' => $this->nullable($this->childText($xp, $node, 'cac:Item/cac:BuyersItemIdentification/cbc:ID')),
                'cig' => $this->code($properties['CIG'] ?? null) ?? $headerCig,
                'cup' => $this->code($properties['CUP'] ?? null) ?? $headerCup,
            ];
        }

        return $lines;
    }

    /**
     * @return array<string, string> the additional item properties, by upper case name
     */
    private function properties(DOMXPath $xp, DOMElement $line): array
    {
        $properties = [];

        foreach ($xp->query('cac:Item/cac:AdditionalItemProperty', $line) ?: [] as $property) {
            if ($property instanceof DOMElement) {
                $properties[strtoupper($this->childText($xp, $property, 'cbc:Name'))] = $this->childText($xp, $property, 'cbc:Value');
            }
        }

        return $properties;
    }

    /**
     * The classification of the item: AIC (9 digits), DM (Repertorio dei dispositivi medici), CPV, GTIN.
     *
     * @param  array<string, string>  $properties
     * @return array{aic: ?string, dm: ?string, cpv: ?string, gtin: ?string}
     */
    private function identifiers(DOMXPath $xp, DOMElement $line, array $properties): array
    {
        $found = ['aic' => $this->nullable($properties['AIC'] ?? ''), 'dm' => $this->nullable($properties['DM'] ?? $properties['RDM'] ?? $properties['BDR'] ?? ''), 'cpv' => null, 'gtin' => null];

        foreach ($xp->query('cac:Item/cac:StandardItemIdentification/cbc:ID', $line) ?: [] as $node) {
            if (! $node instanceof DOMElement) {
                continue;
            }

            $value = trim($node->textContent);
            $scheme = strtoupper($node->getAttribute('schemeID'));

            if ($scheme === 'AIC') {
                $found['aic'] ??= $value;
            } elseif (in_array($scheme, ['DM', 'RDM', 'BDR'], true)) {
                $found['dm'] ??= $value;
            } elseif ($scheme === '0160' || preg_match('/^\d{8}$|^\d{12,14}$/', $value) === 1) {
                $found['gtin'] ??= $value;
            }
        }

        foreach ($xp->query('cac:Item/cac:CommodityClassification/cbc:ItemClassificationCode', $line) ?: [] as $node) {
            if (! $node instanceof DOMElement) {
                continue;
            }

            $list = strtoupper($node->getAttribute('listID'));
            $value = trim($node->textContent);

            if ($list === 'CPV') {
                $found['cpv'] ??= $value;
            } elseif ($list === 'AIC') {
                $found['aic'] ??= $value;
            } elseif (in_array($list, ['DM', 'RDM', 'BDR'], true)) {
                $found['dm'] ??= $value;
            }
        }

        return $found;
    }

    /**
     * @param  list<string>  $paths
     */
    private function amount(DOMXPath $xp, array $paths, string $fallback): string
    {
        foreach ($paths as $path) {
            $value = $this->text($xp, $path);

            if ($value !== null) {
                return $this->number($value, $fallback);
            }
        }

        return $fallback;
    }

    /**
     * @param  list<Line>  $lines
     */
    private function sum(array $lines): string
    {
        return number_format(array_sum(array_map(static fn (array $line): float => (float) $line['line_total'], $lines)), 2, '.', '');
    }

    /**
     * @param  list<Line>  $lines
     */
    private function grossOf(array $lines): string
    {
        return number_format(array_sum(array_map(static fn (array $line): float => (float) $line['line_total'] * (1 + (float) $line['vat_rate'] / 100), $lines)), 2, '.', '');
    }

    private function number(string $value, string $default): string
    {
        $value = trim($value);

        return is_numeric($value) ? $value : $default;
    }

    private function nullable(string $value): ?string
    {
        $value = trim($value);

        return $value === '' ? null : $value;
    }

    private function code(?string $value): ?string
    {
        $code = PaCodeValidator::normalize($value);

        return $code === '' ? null : $code;
    }

    private function first(DOMXPath $xp, string $path, ?DOMElement $context = null): ?DOMElement
    {
        $node = $xp->query($path, $context)->item(0);

        return $node instanceof DOMElement ? $node : null;
    }

    private function text(DOMXPath $xp, string $path): ?string
    {
        $node = $this->first($xp, $path);
        $value = $node !== null ? trim($node->textContent) : '';

        return $value === '' ? null : $value;
    }

    private function childText(DOMXPath $xp, DOMElement $context, string $path): string
    {
        $node = $xp->query($path, $context)->item(0);

        return $node !== null ? trim($node->textContent) : '';
    }
}
