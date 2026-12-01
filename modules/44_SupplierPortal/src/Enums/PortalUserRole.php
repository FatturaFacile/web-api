<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * Role of a user inside the organisation of a supplier on the portal. OWNER and ADMIN manage the other users.
 */
enum PortalUserRole: string
{
    case Owner = 'OWNER';
    case Admin = 'ADMIN';
    case Accounting = 'ACCOUNTING';
    case Logistics = 'LOGISTICS';
    case Quality = 'QUALITY';

    public function managesUsers(): bool
    {
        return $this === self::Owner || $this === self::Admin;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
