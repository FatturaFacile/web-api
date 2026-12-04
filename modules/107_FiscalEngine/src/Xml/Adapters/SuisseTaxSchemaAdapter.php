<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Adapters;

use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;
use Modules\SwissVat\Services\SuisseTaxXsdValidator;

/**
 * SuisseTax VAT declaration (eCH-0217 v2): wraps the XSD check of the Swiss VAT module (the business and quadratura rules stay there).
 */
final class SuisseTaxSchemaAdapter implements XmlSchemaValidatorInterface
{
    public function __construct(private readonly SuisseTaxXsdValidator $validator) {}

    public function schema(): string
    {
        return 'suissetax';
    }

    public function version(): string
    {
        return 'eCH-0217 v2.0';
    }

    public function errors(string $xml): array
    {
        return $this->validator->xsdErrors($xml);
    }
}
