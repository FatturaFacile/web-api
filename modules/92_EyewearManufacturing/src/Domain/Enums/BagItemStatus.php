<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Position of one frame of a sample bag.
 */
enum BagItemStatus: string
{
    case IN_CONSIGNMENT = 'IN_CONSIGNMENT';
    case RETURNED_GOOD = 'RETURNED_GOOD';
    case RETURNED_OUTLET_SECOND_CHOICE = 'RETURNED_OUTLET_SECOND_CHOICE';
    case SOLD_TO_OPTICIAN = 'SOLD_TO_OPTICIAN';
    case GIFTED = 'GIFTED';
    case MISSING_UNACCOUNTED = 'MISSING_UNACCOUNTED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function isReturned(): bool
    {
        return in_array($this, [self::RETURNED_GOOD, self::RETURNED_OUTLET_SECOND_CHOICE], true);
    }
}
