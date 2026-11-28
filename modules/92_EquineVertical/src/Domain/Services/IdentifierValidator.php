<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

/**
 * Format checks of the equine identifiers: UELN (15 characters, country code first) and the ISO 11784 / 11785 microchip (15 digits).
 */
final class IdentifierValidator
{
    public function isValidUeln(string $code): bool
    {
        return preg_match((string) config('equine_vertical.identifiers.ueln_pattern'), $code) === 1;
    }

    public function isValidMicrochip(string $code): bool
    {
        return preg_match((string) config('equine_vertical.identifiers.microchip_pattern'), $code) === 1;
    }
}
