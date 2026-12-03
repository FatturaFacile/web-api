<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Contracts;

/**
 * Checks an XML document against one schema (an XSD, or a structural profile derived from the parser that consumes it) before the
 * document is signed or transmitted. An adapter wraps the validator a module already owns; it never changes the original.
 */
interface XmlSchemaValidatorInterface
{
    /**
     * Stable identifier of the schema family (fatturapa, lipe, suissetax, ebill, pain.001, pain.008, pagopa-rt, pagopa-fdr, xbrl).
     */
    public function schema(): string;

    /**
     * Schema version label reported with the result (the XSD file or profile version).
     */
    public function version(): string;

    /**
     * @return list<string> the schema violations, empty when the document is valid
     */
    public function errors(string $xml): array;
}
