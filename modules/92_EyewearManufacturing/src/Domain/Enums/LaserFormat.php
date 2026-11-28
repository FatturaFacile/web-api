<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * File format of the laser engraving job.
 */
enum LaserFormat: string
{
    case CSV = 'CSV';
    case JSON = 'JSON';
    case XML = 'XML';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
