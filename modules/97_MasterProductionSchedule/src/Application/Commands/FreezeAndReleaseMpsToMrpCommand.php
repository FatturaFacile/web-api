<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Commands;

/**
 * Validates the plan, freezes the buckets that carry a confirmed receipt and hands the receipts to MRP I and II (Mod 063) as
 * independent demand. `acknowledgeWarnings` accepts the negative PAB and RCCP overload findings of the validation; without it
 * they stop the release. `scheduleIds` limits the release to some items (all of the horizon when empty).
 */
final readonly class FreezeAndReleaseMpsToMrpCommand
{
    /**
     * @param  list<string>  $scheduleIds
     */
    public function __construct(
        public string $tenantId,
        public string $horizonId,
        public array $scheduleIds = [],
        public bool $acknowledgeWarnings = false,
        public ?string $userId = null,
    ) {}
}
