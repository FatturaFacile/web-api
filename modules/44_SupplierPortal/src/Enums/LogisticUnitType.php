<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * Kind of logistic unit identified by an SSCC on a shipping notice.
 */
enum LogisticUnitType: string
{
    case Pallet = 'pallet';
    case Box = 'box';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
