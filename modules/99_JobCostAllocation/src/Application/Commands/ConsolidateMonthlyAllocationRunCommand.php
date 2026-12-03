<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Commands;

/** Lock a simulated month into immutable analytical postings and job snapshots. */
final readonly class ConsolidateMonthlyAllocationRunCommand
{
    public function __construct(public string $runId, public ?string $userId = null) {}
}
