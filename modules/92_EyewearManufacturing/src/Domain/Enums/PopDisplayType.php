<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Point of sale material given with a B2B order.
 */
enum PopDisplayType: string
{
    case COUVETTE = 'COUVETTE';
    case WINDOW_DISPLAY = 'WINDOW_DISPLAY';
    case BRANDED_CASE = 'BRANDED_CASE';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
