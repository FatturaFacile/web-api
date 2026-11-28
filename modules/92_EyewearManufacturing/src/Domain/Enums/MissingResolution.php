<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * How the frames that are not returned from a sample bag are charged: an invoice or a deduction from the agent commissions.
 */
enum MissingResolution: string
{
    case INVOICE = 'INVOICE';
    case COMMISSION_DEDUCTION = 'COMMISSION_DEDUCTION';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
