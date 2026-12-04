<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * One line of a consolidation journal: the amount is debit minus credit in the presentation currency.
 */
final readonly class JournalLineDraft
{
    public function __construct(
        public string $accountCode,
        public ?string $nodeId,
        public string $amount,
        public ?string $counterpartyNodeId = null,
        public ?string $fxRate = null,
        public ?string $formula = null,
        public ?string $sourceRef = null,
        public bool $isVariance = false,
    ) {}

    public function debit(): string
    {
        return Dec::isPositive($this->amount) ? Dec::norm($this->amount) : Dec::zero();
    }

    public function credit(): string
    {
        return Dec::isNegative($this->amount) ? Dec::abs($this->amount) : Dec::zero();
    }
}
