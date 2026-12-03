<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * Result of the verification of a Codice Univoco Ufficio against the IPA registry.
 */
enum IpaLookupStatus: string
{
    case Verified = 'verified';
    case NotFound = 'not_found';
    case Inactive = 'inactive';
    case Unavailable = 'unavailable';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
