<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Enums;

/**
 * Status of the cost ledger of a production order.
 */
enum LedgerStatus: string
{
    case Open = 'open';
    case WipActive = 'wip_active';
    case SettledClosed = 'settled_closed';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
