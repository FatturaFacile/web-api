<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Enums;

/**
 * Lifecycle of a standard cost rollup version: simulated (editable), frozen and active (immutable) or archived.
 */
enum RollupStatus: string
{
    case Simulated = 'simulated';
    case FrozenActive = 'frozen_active';
    case Archived = 'archived';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
