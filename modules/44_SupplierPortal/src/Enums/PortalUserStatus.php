<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * Status of a supplier portal user: invited (no login yet), active or suspended.
 */
enum PortalUserStatus: string
{
    case Invited = 'INVITED';
    case Active = 'ACTIVE';
    case Suspended = 'SUSPENDED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
