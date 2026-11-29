<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Commands;

/**
 * Confirm the execution of a whole pattern: stock is deducted and the reusable remnants are registered in the WMS.
 */
final readonly class ConfirmCuttingPatternExecutionAndRegisterRemnantsCommand
{
    public function __construct(
        public string $jobId,
        public string $patternId,
        public ?string $location = null,
        public ?string $warehouseId = null,
    ) {}
}
