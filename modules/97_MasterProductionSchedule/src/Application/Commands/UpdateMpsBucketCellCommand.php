<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Commands;

use Modules\MasterProductionSchedule\Domain\Enums\MpsCellField;

/**
 * Inline edit of one cell of the matrix: the confirmed receipt, the forecast (a null value gives the cell back to the
 * automatic calculation) or the manual lock of the bucket. A frozen bucket needs `managementOverride` and a `note`.
 */
final readonly class UpdateMpsBucketCellCommand
{
    public function __construct(
        public string $tenantId,
        public string $bucketId,
        public MpsCellField $field,
        public ?float $value,
        public bool $locked = false,
        public bool $managementOverride = false,
        public ?string $note = null,
        public ?string $userId = null,
    ) {}
}
