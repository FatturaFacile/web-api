<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Support;

use Modules\SoftwareMspOperations\Domain\ValueObjects\DeductionBreakdown;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;

/**
 * Result of booking the time of a ticket on a contract: the ledger entry, how the hours were computed, the hours really taken from the balance and
 * whether the balance could not cover them all (the rest is billable).
 */
final readonly class LedgerOutcome
{
    public function __construct(
        public TicketTimeDeduction $entry,
        public DeductionBreakdown $breakdown,
        public string $requestedHours,
        public string $appliedHours,
        public bool $shortfall,
    ) {}

    /**
     * Share (0-1, 6 decimals) of the worked time the balance paid: 1 when the whole time was covered or free (grace), less when the balance ran out.
     */
    public function coveredRatio(): string
    {
        if (bccomp($this->requestedHours, '0', 4) <= 0) {
            return '1';
        }

        return bcdiv($this->appliedHours, $this->requestedHours, 6);
    }
}
