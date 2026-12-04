<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Enums;

enum BulkOperationStatus: string
{
    case Pending = 'pending';
    case Validating = 'validating';
    case Processing = 'processing';
    case Completed = 'completed';
    case Failed = 'failed';
    case RolledBack = 'rolled_back';

    public function isFinished(): bool
    {
        return in_array($this, [self::Completed, self::Failed, self::RolledBack], true);
    }
}
