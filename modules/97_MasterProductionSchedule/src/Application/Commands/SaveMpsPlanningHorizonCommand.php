<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Commands;

use Modules\MasterProductionSchedule\Domain\Enums\BucketGranularity;
use Modules\MasterProductionSchedule\Domain\Enums\NetDemandConsumptionRule;

/**
 * Creates or updates a planning horizon (`id` null creates it). A missing horizon end defaults to the end of the three time
 * fences counted from the anchor date.
 */
final readonly class SaveMpsPlanningHorizonCommand
{
    public function __construct(
        public string $tenantId,
        public ?string $id,
        public string $code,
        public string $name,
        public bool $isActive,
        public string $horizonStart,
        public ?string $horizonEnd,
        public string $anchorDate,
        public BucketGranularity $granularity,
        public int $frozenDays,
        public int $slushyDays,
        public int $liquidDays,
        public NetDemandConsumptionRule $rule,
        public int $backwardBuckets,
        public int $forwardBuckets,
        public ?string $workingCalendarId,
    ) {}
}
