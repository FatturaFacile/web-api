<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Commands;

/**
 * Runs the consolidation of a perimeter: current rate translation of every entity and, unless only the translation is wanted, the three elimination phases;
 * optionally finalizes the perimeter right after.
 */
final readonly class ExecuteMultiCurrencyGroupConsolidationCommand
{
    public function __construct(
        public string $perimeterId,
        public bool $finalize = false,
        public bool $translateOnly = false,
        public ?string $userId = null,
    ) {}
}
