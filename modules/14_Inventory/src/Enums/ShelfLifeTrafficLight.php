<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

/**
 * Traffic-light class of a lot by remaining days: green above 90, yellow 30 to 90, red 0 to 29, black when expired.
 */
enum ShelfLifeTrafficLight: string
{
    case Green = 'green';
    case Yellow = 'yellow';
    case Red = 'red';
    case Black = 'black';

    public const int GREEN_ABOVE_DAYS = 90;

    public const int YELLOW_FROM_DAYS = 30;

    public static function fromRemainingDays(int $remainingDays): self
    {
        return match (true) {
            $remainingDays < 0 => self::Black,
            $remainingDays < self::YELLOW_FROM_DAYS => self::Red,
            $remainingDays <= self::GREEN_ABOVE_DAYS => self::Yellow,
            default => self::Green,
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
