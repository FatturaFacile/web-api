<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Xml\Adapters;

use Modules\FiscalEngine\Contracts\XmlSchemaValidatorInterface;
use Modules\GeneralLedger\Services\Tax\LipeXsdValidator;

/**
 * LIPE quarterly VAT settlement communication: wraps the IVP18 profile validator of the general ledger.
 */
final class LipeSchemaAdapter implements XmlSchemaValidatorInterface
{
    public function schema(): string
    {
        return 'lipe';
    }

    public function version(): string
    {
        return 'IVP18';
    }

    public function errors(string $xml): array
    {
        return LipeXsdValidator::errors($xml);
    }
}
