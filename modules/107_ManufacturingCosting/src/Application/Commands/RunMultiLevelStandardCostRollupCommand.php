<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Application\Commands;

use Modules\ManufacturingCosting\Domain\Enums\ValuationStandard;

/**
 * Runs a bottom-up multi-level standard cost rollup into a new simulated version, or recalculates an existing simulated one.
 */
final readonly class RunMultiLevelStandardCostRollupCommand
{
    /**
     * @param  list<string>  $itemIds  items to roll up (every manufactured item with an effective BOM when empty)
     */
    public function __construct(
        public string $code,
        public string $name,
        public int $fiscalYear,
        public string $effectiveFrom,
        public ?string $effectiveTo,
        public ValuationStandard $valuationStandard,
        public ?string $currencyCode = null,
        public array $itemIds = [],
        public ?string $notes = null,
        public ?string $versionId = null,
        public ?string $createdBy = null,
    ) {}
}
