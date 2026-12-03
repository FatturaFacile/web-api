<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Adapters;

use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;
use Modules\Treasury\Services\Sdd\Pain008SchemaValidator;

/**
 * ISO 20022 customer direct debit initiation (pain.008.001.02): wraps the treasury validator.
 */
final class Pain008SchemaAdapter implements XmlSchemaValidatorInterface
{
    public function __construct(private readonly Pain008SchemaValidator $validator) {}

    public function schema(): string
    {
        return 'pain.008';
    }

    public function version(): string
    {
        return Pain008SchemaValidator::SCHEMA;
    }

    public function errors(string $xml): array
    {
        return array_values($this->validator->errors($xml));
    }
}
