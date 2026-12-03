<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Strategies;

use DateTimeImmutable;
use DomainException;
use Modules\DebtAndLeasing\Domain\Contracts\DebtAndLeasingAccountingStrategyInterface;
use Modules\DebtAndLeasing\Domain\Enums\InterestType;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Services\LeaseFinancialMethodCalculator;
use Modules\DebtAndLeasing\Domain\ValueObjects\LoanTerms;

/**
 * Rules shared by the jurisdictions: index rate resolution and the coherence of loan type and interest type.
 */
abstract class AbstractDebtAndLeasingStrategy implements DebtAndLeasingAccountingStrategyInterface
{
    protected FinancialActuarialEngine $engine;

    protected LeaseFinancialMethodCalculator $leases;

    public function __construct(?FinancialActuarialEngine $engine = null)
    {
        $this->engine = $engine ?? new FinancialActuarialEngine;
        $this->leases = new LeaseFinancialMethodCalculator($this->engine);
    }

    public function indexRate(InterestType $type, array $fixings, DateTimeImmutable $from, DateTimeImmutable $to, int $lookbackDays = 5, bool $observationShift = false): string
    {
        return match ($type) {
            InterestType::FIXED => '0.000000',
            InterestType::FLOATING_SARON_COMPOUND => $this->engine->compoundedSaron($fixings, $from, $to, $lookbackDays, $observationShift)['compounded_rate_percent'],
            InterestType::FLOATING_EURIBOR_3M, InterestType::FLOATING_EURIBOR_6M => $this->fixingSetInAdvance($fixings, $from),
        };
    }

    /**
     * EURIBOR is set in advance: the last fixing on or before the first day of the period (flat forward after the last one).
     *
     * @param  array<string, string>  $fixings
     */
    protected function fixingSetInAdvance(array $fixings, DateTimeImmutable $from): string
    {
        $target = $from->format('Y-m-d');
        $found = null;
        foreach ($fixings as $date => $value) {
            if ($date <= $target && ($found === null || $date > $found)) {
                $found = $date;
            }
        }
        if ($found === null) {
            throw new DomainException('missing_fixing');
        }

        return $this->engine->round((string) $fixings[$found], FinancialActuarialEngine::RATE_SCALE);
    }

    /**
     * @return list<string>
     */
    protected function commonLoanViolations(LoanTerms $terms): array
    {
        $violations = [];
        $saron = $terms->interestType === InterestType::FLOATING_SARON_COMPOUND;
        if ($terms->loanType === LoanType::SWISS_SARON_MORTGAGE && ! $saron) {
            $violations[] = 'saron_mortgage_requires_saron_index';
        }
        if ($terms->loanType === LoanType::SWISS_FIXED_RATE_MORTGAGE && $terms->interestType !== InterestType::FIXED) {
            $violations[] = 'fixed_mortgage_requires_fixed_rate';
        }
        if ($saron && $terms->loanType !== LoanType::SWISS_SARON_MORTGAGE) {
            $violations[] = 'saron_index_requires_saron_mortgage';
        }
        if ($terms->durationMonths < 1) {
            $violations[] = 'invalid_duration';
        }

        return $violations;
    }
}
