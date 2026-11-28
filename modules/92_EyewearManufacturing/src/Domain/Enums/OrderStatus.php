<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * State of a trade fair order.
 */
enum OrderStatus: string
{
    case SUBMITTED = 'SUBMITTED';
    case CONFIRMED = 'CONFIRMED';
    case CANCELLED = 'CANCELLED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
