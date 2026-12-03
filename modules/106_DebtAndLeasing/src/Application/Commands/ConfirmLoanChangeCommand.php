<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

/**
 * Confirms a simulation: early settlement (no new rate) or renegotiation (new rate / new remaining installments).
 */
final readonly class ConfirmLoanChangeCommand
{
    public function __construct(
        public string $loanId,
        public string $effectiveDate,
        public ?string $penaltyPercent = null,
        public ?string $newRatePercent = null,
        public ?int $newRemainingInstallments = null,
        public string $renegotiationCost = '0.00',
        public ?string $userId = null,
    ) {}
}
