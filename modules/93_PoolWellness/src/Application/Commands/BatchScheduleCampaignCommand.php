<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Commands;

/**
 * Batch-schedule a spring opening, an autumn winterizing or the weekly rounds for the installations of a window, filtered by zone, postal code,
 * technician, crew and contract tier.
 */
final readonly class BatchScheduleCampaignCommand
{
    /**
     * @param  list<string>  $zones
     * @param  list<string>  $postalCodes
     * @param  list<string>  $technicianIds
     * @param  list<string>  $contractTiers
     */
    public function __construct(
        public string $campaignType,
        public string $from,
        public string $to,
        public array $zones = [],
        public array $postalCodes = [],
        public array $technicianIds = [],
        public ?string $crewLabel = null,
        public array $contractTiers = [],
        public ?string $assignTechnicianId = null,
        public ?string $assignCrewLabel = null,
    ) {}
}
