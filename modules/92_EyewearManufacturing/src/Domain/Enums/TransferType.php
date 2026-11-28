<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Kind of delivery note of a stage transfer: direct to the next workshop (triangulation), back to the house or none.
 */
enum TransferType: string
{
    case NONE = 'NONE';
    case TRIANGULATION = 'TRIANGULATION';
    case RETURN_TO_HOUSE = 'RETURN_TO_HOUSE';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
