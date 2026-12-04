<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Exceptions;

use DomainException;

/**
 * A product carries a material or tariff code that has no tariff valid on the date of the document: billing it without the contribution would be wrong.
 */
final class MissingTariffException extends DomainException
{
    public function __construct(public readonly string $scheme, public readonly string $tariffCode, public readonly string $date)
    {
        parent::__construct("No {$scheme} tariff [{$tariffCode}] is valid on {$date}.");
    }
}
