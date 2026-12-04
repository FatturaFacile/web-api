<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Commands;

/**
 * Archives a frozen version so that another version can become the active standard of the period.
 */
final readonly class ArchiveStandardCostRollupVersionCommand
{
    public function __construct(public string $versionId) {}
}
