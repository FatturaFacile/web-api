<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use DOMDocument;
use DOMElement;
use Modules\Sustainability\Support\DisclosureCatalog;

/**
 * Renders the XBRL instance document of a disclosure package: one reporting context for the period, units for tonnes of CO2e,
 * ratios and the currency, and a fact for every metric the ERP holds a value for, tagged with the concept of the taxonomy of the
 * selected standard (ESRS, EFRAG VSME or the Swiss Art. 964a CO climate taxonomy). Metrics without data are omitted, never
 * reported as zero.
 */
final class EsgXbrlRenderer
{
    private const string XbrliNs = 'http://www.xbrl.org/2003/instance';

    private const string LinkNs = 'http://www.xbrl.org/2003/linkbase';

    private const string XlinkNs = 'http://www.w3.org/1999/xlink';

    private const string Iso4217Ns = 'http://www.xbrl.org/2003/iso4217';

    /**
     * @param  array<string, mixed>  $payload  see EsgDisclosureDataBuilder::build()
     */
    public function xml(array $payload, string $tenantId): string
    {
        $taxonomy = DisclosureCatalog::taxonomy((string) $payload['standard']);
        $period = $payload['period'];

        $document = new DOMDocument('1.0', 'UTF-8');
        $document->formatOutput = true;

        $root = $document->createElementNS(self::XbrliNs, 'xbrli:xbrl');
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:link', self::LinkNs);
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:xlink', self::XlinkNs);
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:iso4217', self::Iso4217Ns);
        $root->setAttributeNS('http://www.w3.org/2000/xmlns/', 'xmlns:'.$taxonomy['prefix'], $taxonomy['namespace']);
        $document->appendChild($root);

        $schemaRef = $document->createElementNS(self::LinkNs, 'link:schemaRef');
        $schemaRef->setAttributeNS(self::XlinkNs, 'xlink:type', 'simple');
        $schemaRef->setAttributeNS(self::XlinkNs, 'xlink:href', $taxonomy['entry_point']);
        $root->appendChild($schemaRef);

        $root->appendChild($this->context($document, $tenantId, (string) $period['starts_on'], (string) $period['ends_on']));
        $root->appendChild($this->unit($document, 'tCO2e', $taxonomy['prefix'].':tCO2e'));
        $root->appendChild($this->unit($document, 'pure', 'xbrli:pure'));
        $root->appendChild($this->unit($document, 'tCO2ePerMillion', $taxonomy['prefix'].':tCO2ePerMillionOfNetRevenue'));
        $root->appendChild($this->unit($document, 'tCO2ePerFte', $taxonomy['prefix'].':tCO2ePerFullTimeEquivalent'));
        $root->appendChild($this->unit($document, 'currency', 'iso4217:'.(string) $period['currency']));

        $seen = [];
        foreach (DisclosureCatalog::sections((string) $payload['standard']) as $section) {
            foreach ($section['metrics'] as $metric) {
                $value = $payload['metrics'][$metric] ?? null;
                if ($value === null || isset($seen[$metric])) {
                    continue;
                }

                $seen[$metric] = true;
                $root->appendChild($this->fact($document, $taxonomy['prefix'], $taxonomy['namespace'], $metric, (string) $value));
            }
        }

        return (string) $document->saveXML();
    }

    private function context(DOMDocument $document, string $tenantId, string $start, string $end): DOMElement
    {
        $context = $document->createElementNS(self::XbrliNs, 'xbrli:context');
        $context->setAttribute('id', 'c1');

        $entity = $document->createElementNS(self::XbrliNs, 'xbrli:entity');
        $identifier = $document->createElementNS(self::XbrliNs, 'xbrli:identifier', $tenantId);
        $identifier->setAttribute('scheme', 'urn:fatturafacile:tenant');
        $entity->appendChild($identifier);
        $context->appendChild($entity);

        $period = $document->createElementNS(self::XbrliNs, 'xbrli:period');
        $period->appendChild($document->createElementNS(self::XbrliNs, 'xbrli:startDate', $start));
        $period->appendChild($document->createElementNS(self::XbrliNs, 'xbrli:endDate', $end));
        $context->appendChild($period);

        return $context;
    }

    private function unit(DOMDocument $document, string $id, string $measure): DOMElement
    {
        $unit = $document->createElementNS(self::XbrliNs, 'xbrli:unit');
        $unit->setAttribute('id', $id);
        $unit->appendChild($document->createElementNS(self::XbrliNs, 'xbrli:measure', $measure));

        return $unit;
    }

    private function fact(DOMDocument $document, string $prefix, string $namespace, string $metric, string $value): DOMElement
    {
        [, $element, $unit, $decimals] = DisclosureCatalog::Concepts[$metric];

        $fact = $document->createElementNS($namespace, $prefix.':'.$element);
        $fact->appendChild($document->createTextNode($value));
        $fact->setAttribute('contextRef', 'c1');

        if ($unit !== null) {
            $fact->setAttribute('unitRef', $unit);
            $fact->setAttribute('decimals', (string) $decimals);
        }

        return $fact;
    }
}
