<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Languages of the driver on the carrier portal and the gate kiosk.
 */
enum DriverLanguage: string
{
    case It = 'it';
    case De = 'de';
    case Fr = 'fr';
    case En = 'en';
    case Pl = 'pl';
    case Ro = 'ro';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
