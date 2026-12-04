<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

/**
 * Daily check (scheduled and on demand) of the guarantees: expiry, renewal notice deadlines, release requests at project
 * completion and the utilization of the guarantee facilities.
 */
final readonly class CheckBankGuaranteeExpiriesAndReleaseAlertsCommand
{
    public function __construct(
        public string $asOf,
        public ?string $userId = null,
    ) {}
}
