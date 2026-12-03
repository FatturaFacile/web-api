<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\ValueObjects;

use DateTimeImmutable;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;

/**
 * Financial terms of a lease contract (amounts are numeric strings).
 *
 * The maxicanone is paid at the start date; the periodic installments fall due every period after the
 * start date; the redemption price is paid together with the last installment when the option is exercised.
 */
final readonly class LeaseTerms
{
    public function __construct(
        public string $assetValue,
        public string $initialDownPayment,
        public string $periodicInstallment,
        public int $installments,
        public string $redemptionAmount,
        public DateTimeImmutable $startDate,
        public DateTimeImmutable $endDate,
        public InstallmentFrequency $frequency = InstallmentFrequency::MONTHLY,
        public ?int $usefulLifeMonths = null,
    ) {}
}
