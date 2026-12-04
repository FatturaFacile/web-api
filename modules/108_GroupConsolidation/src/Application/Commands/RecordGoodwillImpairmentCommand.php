<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Commands;

/**
 * Records a goodwill write-down (IFRS 3 impairment test, OIC 17 / Swiss GAAP FER 30 impairment) of an entity for a fiscal year.
 */
final readonly class RecordGoodwillImpairmentCommand
{
    public function __construct(
        public string $perimeterId,
        public string $nodeId,
        public string $amount,
        public string $reason,
        public ?int $fiscalYear = null,
        public ?string $userId = null,
    ) {}
}
