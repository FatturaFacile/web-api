<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Enums;

/**
 * Status of a billing run: DRAFT (sources reserved, no number) ─► GENERATED (numbered, artefacts stored) ─► ISSUED
 * (handed over to SDI, or published to the supplier for the Swiss procedure). A run that is not issued can be cancelled.
 */
enum RunStatus: string
{
    case Draft = 'DRAFT';
    case Generated = 'GENERATED';
    case Issued = 'ISSUED';
    case Cancelled = 'CANCELLED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $status): string => $status->value, self::cases());
    }
}
