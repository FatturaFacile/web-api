<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Material of the frame front.
 */
enum FrameMaterial: string
{
    case CELLULOSE_ACETATE = 'CELLULOSE_ACETATE';
    case METAL = 'METAL';
    case TITANIUM = 'TITANIUM';
    case INJECTION = 'INJECTION';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
