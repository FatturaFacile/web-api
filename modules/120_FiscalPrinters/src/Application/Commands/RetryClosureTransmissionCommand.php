<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Commands;

/**
 * Send a Pending or Rejected closure to the Agenzia delle Entrate again, and complete the register and ledger entries it is missing.
 */
final readonly class RetryClosureTransmissionCommand
{
    public function __construct(
        public string $closureId,
        public ?string $userId = null,
    ) {}
}
