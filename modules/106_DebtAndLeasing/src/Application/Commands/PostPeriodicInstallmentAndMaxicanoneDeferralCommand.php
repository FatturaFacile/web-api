<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;

/**
 * Posts a loan installment or a lease invoice to the Prima Nota (principal vs interest) and/or books the yearly risconto
 * attivo of the lease maxicanone.
 */
final readonly class PostPeriodicInstallmentAndMaxicanoneDeferralCommand
{
    public function __construct(
        public ScheduleOwnerType $ownerType,
        public string $ownerId,
        public bool $postInstallment = true,
        public ?int $installmentNumber = null,
        public ?string $postingDate = null,
        public bool $postMaxicanoneDeferral = false,
        public ?int $fiscalYear = null,
        public ?string $userId = null,
    ) {}
}
