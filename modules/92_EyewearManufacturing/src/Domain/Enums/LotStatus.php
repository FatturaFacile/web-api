<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * State of a production lot.
 */
enum LotStatus: string
{
    case PLANNED = 'PLANNED';
    case IN_PRODUCTION = 'IN_PRODUCTION';
    case COMPLETED = 'COMPLETED';
    case CANCELLED = 'CANCELLED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
