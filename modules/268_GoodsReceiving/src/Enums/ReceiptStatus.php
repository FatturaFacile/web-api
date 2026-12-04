<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Enums;

/**
 * Lifecycle of a goods receipt: draft ─► (post) ─► posted | in_quality_inspection | pending_tolerance_approval ─► (approve) draft ─► posted.
 */
enum ReceiptStatus: string
{
    case Draft = 'draft';
    case PendingToleranceApproval = 'pending_tolerance_approval';
    case InQualityInspection = 'in_quality_inspection';
    case Posted = 'posted';
    case Cancelled = 'cancelled';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function isEditable(): bool
    {
        return $this === self::Draft;
    }
}
