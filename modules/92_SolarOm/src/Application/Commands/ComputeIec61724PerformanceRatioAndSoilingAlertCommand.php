<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Commands;

use Carbon\CarbonImmutable;

/**
 * Recomputes the IEC 61724-1 figures of a plant over a date range (the soiling window when no range is given) and raises the
 * washing proposal when soiling costs more than a washing.
 */
final readonly class ComputeIec61724PerformanceRatioAndSoilingAlertCommand
{
    public function __construct(
        public string $plantId,
        public ?CarbonImmutable $from = null,
        public ?CarbonImmutable $to = null,
        public ?string $userId = null,
    ) {}
}
