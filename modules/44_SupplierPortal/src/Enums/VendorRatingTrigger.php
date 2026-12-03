<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * What produced a vendor rating snapshot.
 */
enum VendorRatingTrigger: string
{
    case Event = 'EVENT';
    case Scheduled = 'SCHEDULED';
    case Manual = 'MANUAL';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $trigger): string => $trigger->value, self::cases());
    }
}
