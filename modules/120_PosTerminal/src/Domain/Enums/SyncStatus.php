<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Enums;

use Modules\PosTerminal\Domain\Enums\Concerns\HasValues;

/**
 * Per-order outcome of an offline synchronisation batch.
 */
enum SyncStatus: string
{
    use HasValues;

    case SYNCED = 'synced';
    case ALREADY_SYNCED = 'already_synced';
    case CONFLICT = 'conflict';
    case FAILED = 'failed';
}
