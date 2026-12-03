<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Enums;

enum GpdSyncStatus: string
{
    case Draft = 'draft';
    case PendingPublish = 'pending_publish';
    case Published = 'published';
    case Updated = 'updated';
    case Cancelled = 'cancelled';
    case Expired = 'expired';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
