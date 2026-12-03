<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Validators;

use DOMDocument;
use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;

/**
 * Shared XSD plumbing of the validators this module owns: safe loading (no network, no entities) and de-duplicated libxml messages.
 */
abstract class AbstractXsdValidator implements XmlSchemaValidatorInterface
{
    /**
     * Absolute path of an XSD bundled with this module (resources/xsd).
     */
    public static function xsdPath(string $file): string
    {
        return dirname(__DIR__, 3).'/resources/xsd/'.$file;
    }

    /**
     * @return list<string>
     */
    protected function validateAgainst(string $xml, string $xsdFile): array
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

            return $this->validateDocument($document, $xsdFile);
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }

    /**
     * Validates a canonical document built in memory (no loading step), with libxml errors kept internal.
     *
     * @return list<string>
     */
    protected function validateCanonical(DOMDocument $canonical, string $xsdFile): array
    {
        $previous = libxml_use_internal_errors(true);
        libxml_clear_errors();

        try {
            return $this->validateDocument($canonical, $xsdFile);
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }

    /**
     * Appends a text element when the value is present (an absent value leaves the element out, so the schema decides whether it was required).
     */
    protected function append(DOMDocument $document, \DOMElement $parent, string $name, ?string $value): ?\DOMElement
    {
        if ($value === null) {
            return null;
        }

        $element = $document->createElement($name);
        $element->appendChild($document->createTextNode($value));
        $parent->appendChild($element);

        return $element;
    }

    /**
     * @return list<string>
     */
    protected function validateDocument(DOMDocument $document, string $xsdFile): array
    {
        if ($document->schemaValidate(self::xsdPath($xsdFile))) {
            return [];
        }

        $messages = array_map(
            static fn (\LibXMLError $error): string => trim($error->message).' (line '.$error->line.')',
            libxml_get_errors(),
        );

        return array_values(array_unique($messages !== [] ? $messages : [__('fiscal_engine.errors.xsd_validation_failed')]));
    }
}
