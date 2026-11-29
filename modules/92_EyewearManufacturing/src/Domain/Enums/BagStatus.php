<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * State of an agent sample bag.
 */
enum BagStatus: string
{
    case OPEN = 'OPEN';
    case RECONCILED = 'RECONCILED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
