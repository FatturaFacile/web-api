<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Contracts;

use DateTimeImmutable;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\ValueObjects\LeaseTerms;
use Modules\DebtAndLeasing\Domain\ValueObjects\LoanTerms;

/**
 * Jurisdiction specific rules for debt and lease accounting (CH: CO / Swiss GAAP FER 13, IT: OIC 12 / TUIR).
 */
interface DebtAndLeasingAccountingStrategyInterface
{
    public function jurisdiction(): Jurisdiction;

    /**
     * Hard legal constraints of the loan; every violation is a stable code (translated by the API layer).
     *
     * @return list<string>
     */
    public function validateLoan(LoanTerms $terms): array;

    /**
     * Annual index rate (percent) of a floating loan for one interest period.
     *
     * @param  array<string, string>  $fixings  'Y-m-d' => percent
     */
    public function indexRate(InterestType $type, array $fixings, DateTimeImmutable $from, DateTimeImmutable $to, int $lookbackDays = 5, bool $observationShift = false): string;

    /**
     * Accounting treatment of a lease contract for this jurisdiction.
     *
     * @return array<string, mixed>
     */
    public function leaseTreatment(LeaseTerms $terms): array;

    /**
     * Non blocking findings about a loan (usury, rank rules).
     *
     * @return list<array{code: string, severity: string, params: array<string, string|int>}>
     */
    public function complianceFindings(LoanTerms $terms, string $effectiveRatePercent, ?string $referenceTegmPercent = null): array;
}
