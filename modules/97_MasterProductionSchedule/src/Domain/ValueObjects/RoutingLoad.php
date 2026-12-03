<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\ValueObjects;

/**
 * Time one unit (and one lot) of an item takes at a critical work centre.
 */
final readonly class RoutingLoad
{
    public function __construct(
        public string $workCenterId,
        public float $setupHoursPerLot,
        public float $runHoursPerUnit,
    ) {}
}
