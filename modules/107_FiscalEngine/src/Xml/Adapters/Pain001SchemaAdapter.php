<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Adapters;

use App\Services\Banking\Iso20022\Pain001SchemaValidator;
use App\Services\Banking\Iso20022\Pain001Version;
use DOMDocument;
use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;

/**
 * ISO 20022 customer credit transfer (pain.001.001.03 and .09): wraps the application validator and picks the schema version
 * from the namespace of the document.
 */
final class Pain001SchemaAdapter implements XmlSchemaValidatorInterface
{
    public function __construct(private readonly Pain001SchemaValidator $validator) {}

    public function schema(): string
    {
        return 'pain.001';
    }

    public function version(): string
    {
        return 'pain.001.001.03 / pain.001.001.09';
    }

    public function errors(string $xml): array
    {
        $namespace = $this->namespaceOf($xml);

        foreach (Pain001Version::cases() as $version) {
            if ($version->namespace() === $namespace) {
                return array_values($this->validator->errors($xml, $version));
            }
        }

        return [__('fiscal_engine.errors.pain_version_unsupported', ['namespace' => $namespace ?? ''])];
    }

    private function namespaceOf(string $xml): ?string
    {
        $previous = libxml_use_internal_errors(true);

        try {
            $document = new DOMDocument;

            return $document->loadXML($xml, LIBXML_NONET) ? $document->documentElement?->namespaceURI : null;
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }
}
