<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * Life cycle of a consolidated demand run: draft (calculated, can be discarded), approved by the coordinator, ordered (the purchase requisition draft
 * exists) or cancelled.
 */
enum ConsortiumRunStatus: string
{
    case Draft = 'DRAFT';
    case Approved = 'APPROVED';
    case Ordered = 'ORDERED';
    case Cancelled = 'CANCELLED';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
