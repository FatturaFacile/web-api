<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * What an out-of-tolerance delivery does: only warn, or hold the posting until a buyer authorises it.
 */
enum EnforcementMode: string
{
    case Warn = 'warn';
    case BlockRequireBuyerApproval = 'block_require_buyer_approval';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
