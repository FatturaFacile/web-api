<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Support;

use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Enums\SyncStatus;

/**
 * How a conflict policy closed an offline event without a supervisor: dropped (`Discarded`) or applied again (`Resolved`, with the
 * outcome of the second attempt), and the note recorded in the sync log.
 */
final readonly class AutoResolution
{
    public function __construct(
        public ConflictPolicy $policy,
        public SyncStatus $status,
        public string $note,
        public ?ScanOutcome $outcome = null,
    ) {}

    public function applied(): bool
    {
        return $this->outcome !== null;
    }
}
