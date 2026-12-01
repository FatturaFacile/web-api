<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * ISO 9001 vendor rating tier. A is the preferred / strategic supplier, B qualified / standard, C conditional / under
 * observation; BLOCKED is a score below the C threshold or any critical compliance block of the dossier.
 */
enum VendorRatingTier: string
{
    case A = 'A';
    case B = 'B';
    case C = 'C';
    case Blocked = 'BLOCKED';

    /**
     * Higher is better: used to tell an upgrade from a downgrade.
     */
    public function rank(): int
    {
        return match ($this) {
            self::A => 3,
            self::B => 2,
            self::C => 1,
            self::Blocked => 0,
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $tier): string => $tier->value, self::cases());
    }
}
