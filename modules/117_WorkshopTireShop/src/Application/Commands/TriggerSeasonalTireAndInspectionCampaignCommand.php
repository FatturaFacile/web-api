<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Commands;

use Carbon\CarbonImmutable;

/**
 * Runs the seasonal tire and inspection campaign of the current company for a day: the scheduler (daily) or a manual run, optionally a dry run that
 * only lists the customers that would be reminded.
 */
final readonly class TriggerSeasonalTireAndInspectionCampaignCommand
{
    public function __construct(
        public string $trigger = 'scheduler',
        public bool $dryRun = false,
        public ?CarbonImmutable $today = null,
        public ?string $userId = null,
    ) {
    }
}
