<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\ValueObjects;

use DateTimeImmutable;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\DayCountConvention;
use Modules\DebtAndLeasing\Domain\Enums\InstallmentFrequency;

/**
 * Inputs of an amortization schedule (amounts and rates are numeric strings).
 */
final readonly class ScheduleSpec
{
    public function __construct(
        public string $principal,
        public DateTimeImmutable $disbursementDate,
        public DateTimeImmutable $firstInstallmentDate,
        public int $installments,
        public InstallmentFrequency $frequency,
        public AmortizationMethod $method,
        public DayCountConvention $dayCount,
        public string $fixedAnnualRatePercent,
        public AmortizationMode $amortizationMode = AmortizationMode::DIRECT,
        public ?string $amortizingAmount = null,
        public ?int $amortizationInstallments = null,
        public string $feesPerInstallment = '0.00',
        /** Number of installments already behind (a recalculation keeps numbering and the date anchor). */
        public int $installmentOffset = 0,
        /** Date anchor of the installments (the original first installment date); defaults to the first installment date. */
        public ?DateTimeImmutable $anchorDate = null,
    ) {}
}
