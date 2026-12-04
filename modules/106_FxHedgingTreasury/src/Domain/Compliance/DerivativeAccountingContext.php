<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\HedgePurpose;

/**
 * Change of one valuation of a derivative, in the reporting currency. The carrying amount is what the books show (the fair value, except a
 * speculative derivative without an observable market under Art. 960b CO); the effective and ineffective changes add up to the change of the
 * carrying amount.
 */
final readonly class DerivativeAccountingContext
{
    public function __construct(
        public HedgePurpose $purpose,
        public string $previousCarrying,
        public string $newCarrying,
        public string $effectiveChange,
        public string $ineffectiveChange,
        public string $description,
    ) {}
}
