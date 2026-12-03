<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Commands;

/**
 * Locks a simulated rollup version into the frozen active standard of its fiscal year and publishes its unit costs to the items.
 */
final readonly class FreezeStandardCostRollupVersionCommand
{
    public function __construct(public string $versionId, public ?string $frozenBy = null) {}
}
