<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Log a farrier session: the next 5 / 6 week cycle date is recalculated on the dossier and an unbilled expense is queued.
 */
final readonly class LogFarrierShoeingSessionCommand
{
    public function __construct(
        public string $dossierId,
        public string $performedOn,
        public string $serviceType,
        public ?int $intervalWeeks = null,
        public ?string $farrierName = null,
        public ?string $notes = null,
        public float $feeNet = 0.0,
        public ?float $vatRate = null,
    ) {}
}
