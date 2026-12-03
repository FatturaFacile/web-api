<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;

/**
 * Consolidation view of a node of the ownership tree, with the ownership percentages already resolved (0..100 scale).
 */
final readonly class NodeInfo
{
    public function __construct(
        public string $id,
        public string $name,
        public ?string $parentId,
        public string $functionalCurrency,
        public string $directPct,
        public string $effectivePct,
        public string $nciPct,
        public ConsolidationMethod $method,
        public ?string $acquisitionDate,
        public string $acquisitionCost,
        public string $netEquityAtAcquisition,
        public string $fairValueStepUp,
        public GoodwillPolicy $goodwillPolicy,
        public ?int $goodwillYears,
        public string $taxRatePct,
    ) {}

    /**
     * Share of the trial balance that enters the aggregate (0..1 scale): the whole for full consolidation, the effective ownership for proportional, nothing
     * for the equity method (the investment is carried at equity by the phase 3 entries).
     */
    public function share(): string
    {
        return match ($this->method) {
            ConsolidationMethod::Full => '1.000000000000',
            ConsolidationMethod::Proportional => bcdiv($this->effectivePct, '100', 12),
            ConsolidationMethod::EquityMethod => '0.000000000000',
        };
    }

    public function isHolding(): bool
    {
        return $this->parentId === null;
    }
}
