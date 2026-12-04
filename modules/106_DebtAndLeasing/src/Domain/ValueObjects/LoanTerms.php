<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\ValueObjects;

use DateTimeImmutable;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\MortgageRank;

/**
 * The legally relevant terms of a loan or mortgage, as the compliance strategies see them.
 */
final readonly class LoanTerms
{
    public function __construct(
        public LoanType $loanType,
        public MortgageRank $mortgageRank,
        public AmortizationMethod $method,
        public AmortizationMode $amortizationMode,
        public InterestType $interestType,
        public string $principal,
        public int $durationMonths,
        public ?int $amortizationMonths = null,
        public ?string $amortizingAmount = null,
        public ?DateTimeImmutable $disbursementDate = null,
        public ?DateTimeImmutable $borrowerRetirementDate = null,
    ) {}
}
