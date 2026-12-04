<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * What the optimization suggests for an item in a warehouse: nothing, an internal transfer from a warehouse with excess stock, or a purchase order.
 */
enum SuggestedAction: string
{
    case Ok = 'OK';
    case InternalTransfer = 'INTERNAL_TRANSFER';
    case ExternalPo = 'EXTERNAL_PO';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
