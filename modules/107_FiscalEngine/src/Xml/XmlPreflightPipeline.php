<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml;

use DOMDocument;

/**
 * Preventive schema pipeline: every document that is going to be signed or sent to an authority is validated first, so a malformed
 * file never reaches the signature provider or the channel. The pipeline picks the validator in the adapter registry; it can be
 * switched off globally or per schema in config/fiscal_engine.php (preflight.enabled, preflight.disabled_schemas).
 */
final class XmlPreflightPipeline
{
    public function __construct(private readonly XmlSchemaValidatorRegistry $registry) {}

    public function enabled(string $schema): bool
    {
        return (bool) config('fiscal_engine.preflight.enabled', true)
            && ! in_array($schema, (array) config('fiscal_engine.preflight.disabled_schemas', []), true);
    }

    /**
     * Validates the document and reports the violations (a disabled schema reports "not checked" and no errors).
     */
    public function check(string $schema, string $xml): XmlPreflightReport
    {
        $validator = $this->registry->get($schema);

        if (! $this->enabled($schema)) {
            return new XmlPreflightReport($schema, $validator->version(), false, []);
        }

        return new XmlPreflightReport($schema, $validator->version(), true, array_values($validator->errors($xml)));
    }

    /**
     * @throws XmlPreflightException when the document violates its schema
     */
    public function assertValid(string $schema, string $xml): XmlPreflightReport
    {
        $report = $this->check($schema, $xml);

        if (! $report->valid()) {
            throw new XmlPreflightException($report);
        }

        return $report;
    }

    /**
     * Recognises the schema family of a document from its root element and namespace; null when it is not one of the registered ones.
     */
    public function detect(string $xml): ?string
    {
        $previous = libxml_use_internal_errors(true);

        try {
            $document = new DOMDocument;

            if (! $document->loadXML($xml, LIBXML_NONET)) {
                return null;
            }

            $root = $document->documentElement;
            $namespace = (string) $root?->namespaceURI;
            $name = (string) $root?->localName;

            return match (true) {
                $name === 'FatturaElettronica' => 'fatturapa',
                $name === 'Fornitura' && str_contains($namespace, 'agenziaentrate.gov.it') => 'lipe',
                str_contains($namespace, 'eCH-0217') => 'suissetax',
                $namespace === 'urn:swiss-ebill:invoice:1' => 'ebill',
                $name === 'Document' && str_contains($namespace, 'pain.001') => 'pain.001',
                $name === 'Document' && str_contains($namespace, 'pain.008') => 'pain.008',
                $name === 'xbrl' && str_contains($namespace, 'xbrl.org/2003/instance') => 'xbrl',
                in_array($name, ['RT', 'ricevutaTelematica', 'paaSILInviaRT'], true) => 'pagopa-rt',
                in_array($name, ['FlussoRiversamento', 'flussoRiversamento', 'FDR'], true) => 'pagopa-fdr',
                default => null,
            };
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }
}
