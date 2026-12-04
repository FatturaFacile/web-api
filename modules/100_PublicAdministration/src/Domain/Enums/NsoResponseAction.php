<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * Answers of the supplier to an NSO order.
 */
enum NsoResponseAction: string
{
    case Accept = 'accept';
    case Reject = 'reject';
    case Change = 'change';
    case Cancel = 'cancel';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
