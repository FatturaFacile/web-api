<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

/**
 * Which date governs a lot: the mandatory expiry date (Data di Scadenza / Verfallsdatum) or the best-before date
 * (TMC / Mindesthaltbarkeitsdatum MHD).
 */
enum ExpiryBasis: string
{
    case ExpiryDate = 'expiry_date';
    case BestBeforeDate = 'best_before_date';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
