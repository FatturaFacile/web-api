<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Galvanic finish of a metal frame (surface treatments of Mod 371).
 */
enum GalvanicFinish: string
{
    case GOLD_24K = 'GOLD_24K';
    case RUTHENIUM = 'RUTHENIUM';
    case PALLADIUM = 'PALLADIUM';
    case ROSE_GOLD = 'ROSE_GOLD';
    case BLACK_PVD = 'BLACK_PVD';
    case NONE = 'NONE';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
