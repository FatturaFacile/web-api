<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Events;

/**
 * A service visit was completed: its water log is stored, the van stock is deducted and the extra-contract consumables are staged for invoicing.
 */
final readonly class PoolServiceVisitCompleted
{
    public function __construct(
        public string $visitId,
        public string $installationId,
        public int $stockMovements,
        public int $billableLines,
    ) {}
}
