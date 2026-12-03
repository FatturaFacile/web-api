<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Commands;

/** Reverse a consolidated run with opposite postings; the original postings stay untouched. */
final readonly class ReverseAllocationRunCommand
{
    public function __construct(public string $runId, public string $reason, public ?string $userId = null) {}
}
