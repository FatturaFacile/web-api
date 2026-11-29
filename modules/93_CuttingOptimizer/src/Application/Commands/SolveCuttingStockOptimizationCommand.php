<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Commands;

/**
 * Run the 1D / 2D solver of a job. A simulation (quote what-if) never reserves stock.
 */
final readonly class SolveCuttingStockOptimizationCommand
{
    public function __construct(public string $jobId, public ?bool $simulate = null, public int $seed = 1) {}
}
