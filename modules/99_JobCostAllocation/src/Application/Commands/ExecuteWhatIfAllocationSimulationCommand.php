<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Commands;

/** Run the monthly allocation as a draft (what-if): nothing is posted. */
final readonly class ExecuteWhatIfAllocationSimulationCommand
{
    public function __construct(public int $year, public int $month, public ?string $notes = null, public ?string $userId = null) {}
}
