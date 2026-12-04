<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\IcTag;

/**
 * One line of a reporting package: the balance is debit minus credit in the functional currency of the entity. A line tagged `ic_in_transit` is a memo line:
 * its balance is the magnitude of the item in transit and it never enters the trial balance.
 */
final readonly class TrialBalanceLine
{
    public function __construct(
        public string $accountCode,
        public string $accountName,
        public string $groupCode,
        public AccountNature $nature,
        public string $balance,
        public ?string $openingBalance = null,
        public ?string $counterpartyNodeId = null,
        public ?IcTag $icTag = null,
    ) {}

    public function isMemo(): bool
    {
        return $this->icTag?->isMemo() === true;
    }
}
