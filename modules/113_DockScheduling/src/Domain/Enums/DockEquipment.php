<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Handling equipment available at a dock.
 */
enum DockEquipment: string
{
    case Forklift = 'forklift';
    case PalletJack = 'pallet_jack';
    case DockLeveler = 'dock_leveler';
    case ColdSeal = 'cold_seal';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
