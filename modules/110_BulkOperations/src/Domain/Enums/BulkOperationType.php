<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Enums;

enum BulkOperationType: string
{
    case Import = 'import';
    case Export = 'export';
    case BulkUpdate = 'bulk_update';
    case Merge = 'merge';

    /** Only imports and bulk updates leave snapshots that can be restored; a merge repoints references and is final. */
    public function isReversible(): bool
    {
        return $this === self::Import || $this === self::BulkUpdate;
    }
}
