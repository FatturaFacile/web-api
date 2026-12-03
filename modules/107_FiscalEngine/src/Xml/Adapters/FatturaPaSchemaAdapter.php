<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Adapters;

use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;
use Modules\SDI\Services\FatturaPaSchemaValidator;

/**
 * FatturaPA (FPR12, FPA12, FSM10): wraps the official Agenzia delle Entrate schema validator of the SDI module.
 */
final class FatturaPaSchemaAdapter implements XmlSchemaValidatorInterface
{
    public function __construct(private readonly FatturaPaSchemaValidator $validator) {}

    public function schema(): string
    {
        return 'fatturapa';
    }

    public function version(): string
    {
        return 'FatturaPA 1.2.3';
    }

    public function errors(string $xml): array
    {
        return $this->validator->errors($xml);
    }
}
