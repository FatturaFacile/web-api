<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

enum LotComplianceStatus: string
{
    case Released = 'released';
    case Quarantine = 'quarantine';
    case Blocked = 'blocked';
    case Expired = 'expired';

    public function isRestricted(): bool
    {
        return match ($this) {
            self::Quarantine, self::Blocked, self::Expired => true,
            self::Released => false,
        };
    }

    /**
     * @return list<string>
     */
    public static function restrictedValues(): array
    {
        return [
            self::Quarantine->value,
            self::Blocked->value,
            self::Expired->value,
        ];
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
