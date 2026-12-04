<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\Sdd;

use DOMDocument;
use Illuminate\Validation\ValidationException;

/**
 * Validates a pain.008.001.02 document against the schema bundled in `resources/schemas/iso20022`.
 */
final class Pain008SchemaValidator
{
    public const string SCHEMA = 'pain.008.001.02.xsd';

    /**
     * @throws ValidationException listing the schema violations
     */
    public function validate(string $xml): void
    {
        $errors = $this->errors($xml);

        if ($errors !== []) {
            throw ValidationException::withMessages(['xml' => $errors]);
        }
    }

    /**
     * @return list<string> schema violations, empty when the document is valid
     */
    public function errors(string $xml): array
    {
        $previous = libxml_use_internal_errors(true);
        libxml_clear_errors();

        try {
            $document = new DOMDocument;

            if (! $document->loadXML($xml, LIBXML_NONET)) {
                return ['The document is not well-formed XML.'];
            }

            if ($document->schemaValidate(resource_path('schemas/iso20022/'.self::SCHEMA))) {
                return [];
            }

            return array_values(array_unique(array_map(
                static fn ($error): string => trim($error->message).' (line '.$error->line.')',
                libxml_get_errors()
            )));
        } finally {
            libxml_clear_errors();
            libxml_use_internal_errors($previous);
        }
    }
}
