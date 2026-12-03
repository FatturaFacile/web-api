<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Validators;

use DOMDocument;
use DOMElement;
use DOMXPath;

/**
 * XBRL 2.1 instance (statutory financial statements). Validates the fixed XBRL vocabulary against the versioned profile
 * resources/xsd/xbrl-instance-profile-v1.xsd, then the rules a schema profile cannot state: a schemaRef to the taxonomy entry point,
 * at least one context, and every fact pointing to an existing context and unit. Taxonomy, calculation and dimension checks stay
 * with the statutory financials module.
 */
final class XbrlInstanceValidator extends AbstractXsdValidator
{
    public const string PROFILE = 'xbrl-instance-profile-v1.xsd';

    private const string XbrliNs = 'http://www.xbrl.org/2003/instance';

    private const string LinkNs = 'http://www.xbrl.org/2003/linkbase';

    private const string XlinkNs = 'http://www.w3.org/1999/xlink';

    public function schema(): string
    {
        return 'xbrl';
    }

    public function version(): string
    {
        return 'XBRL 2.1 instance profile v1';
    }

    public function errors(string $xml): array
    {
        $previous = libxml_use_internal_errors(true);
        libxml_clear_errors();

        try {
            if (stripos($xml, '<!DOCTYPE') !== false || stripos($xml, '<!ENTITY') !== false) {
                return [__('fiscal_engine.errors.xml_doctype_refused')];
            }

            $document = new DOMDocument;

            if (! $document->loadXML($xml, LIBXML_NONET | LIBXML_NOBLANKS)) {
                return [__('fiscal_engine.errors.xml_malformed')];
            }

            $errors = $this->validateDocument($document, self::PROFILE);

            return array_values(array_unique([...$errors, ...$this->referenceErrors($document)]));
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }

    /**
     * @return list<string>
     */
    private function referenceErrors(DOMDocument $document): array
    {
        $xpath = new DOMXPath($document);
        $xpath->registerNamespace('xbrli', self::XbrliNs);
        $xpath->registerNamespace('link', self::LinkNs);
        $errors = [];

        $refs = $xpath->query('/xbrli:xbrl/link:schemaRef');

        if ($refs === false || $refs->length === 0) {
            $errors[] = __('fiscal_engine.errors.xbrl_schema_ref_missing');
        } else {
            foreach ($refs as $ref) {
                if ($ref instanceof DOMElement && trim($ref->getAttributeNS(self::XlinkNs, 'href')) === '') {
                    $errors[] = __('fiscal_engine.errors.xbrl_schema_ref_href_missing');
                }
            }
        }

        $contexts = $this->ids($xpath, '/xbrli:xbrl/xbrli:context');
        $units = $this->ids($xpath, '/xbrli:xbrl/xbrli:unit');

        if ($contexts === []) {
            $errors[] = __('fiscal_engine.errors.xbrl_context_missing');
        }

        $facts = $xpath->query('/xbrli:xbrl/*[namespace-uri()!="'.self::XbrliNs.'" and namespace-uri()!="'.self::LinkNs.'"]');

        foreach ($facts !== false ? $facts : [] as $fact) {
            if (! $fact instanceof DOMElement) {
                continue;
            }

            $name = $fact->prefix !== '' ? $fact->prefix.':'.$fact->localName : (string) $fact->localName;
            $context = $fact->getAttribute('contextRef');

            if ($context === '' || ! isset($contexts[$context])) {
                $errors[] = __('fiscal_engine.errors.xbrl_fact_context', ['fact' => $name, 'context' => $context]);
            }

            $unit = $fact->getAttribute('unitRef');

            if ($unit !== '' && ! isset($units[$unit])) {
                $errors[] = __('fiscal_engine.errors.xbrl_fact_unit', ['fact' => $name, 'unit' => $unit]);
            }
        }

        return $errors;
    }

    /**
     * @return array<string, true>
     */
    private function ids(DOMXPath $xpath, string $query): array
    {
        $ids = [];
        $nodes = $xpath->query($query);

        foreach ($nodes !== false ? $nodes : [] as $node) {
            if ($node instanceof DOMElement && $node->getAttribute('id') !== '') {
                $ids[$node->getAttribute('id')] = true;
            }
        }

        return $ids;
    }
}
