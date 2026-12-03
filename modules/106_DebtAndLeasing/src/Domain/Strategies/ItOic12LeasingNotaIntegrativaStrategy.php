<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Strategies;

use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Services\Art96RolDeductibilityCalculator;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Services\FiscalYearCalendar;
use Modules\DebtAndLeasing\Domain\ValueObjects\LeaseTerms;
use Modules\DebtAndLeasing\Domain\ValueObjects\LoanTerms;

/**
 * Italy (OIC 12 / Art. 2427 n. 22 c.c. / Art. 96 TUIR): patrimonial method for leases with the multi-year
 * deferral of the maxicanone, the Nota Integrativa reconciliation, the usury (TEGM) check and the ROL
 * interest deductibility.
 */
final class ItOic12LeasingNotaIntegrativaStrategy extends AbstractDebtAndLeasingStrategy
{
    /** Usury threshold = TEGM x 1.25 + 4 points, capped at TEGM + 8 points (L. 108/1996, as amended by DL 70/2011). */
    public const string USURY_MULTIPLIER = '1.25';

    public const string USURY_ADDITION = '4';

    public const string USURY_MAX_SPREAD = '8';

    /** A rate at or above this share of the threshold is reported as close to usury. */
    public const string USURY_WARNING_SHARE = '0.90';

    private Art96RolDeductibilityCalculator $rol;

    public function __construct(?FinancialActuarialEngine $engine = null, private readonly int $fiscalYearEndMonth = 12)
    {
        parent::__construct($engine);
        $this->rol = new Art96RolDeductibilityCalculator($this->engine);
    }

    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::IT;
    }

    public function validateLoan(LoanTerms $terms): array
    {
        $violations = $this->commonLoanViolations($terms);
        if ($terms->loanType->jurisdiction() !== Jurisdiction::IT) {
            $violations[] = 'loan_type_not_italian';
        }
        if ($terms->method === AmortizationMethod::SWISS_DIRECT_INDIRECT) {
            $violations[] = 'swiss_amortization_not_allowed';
        }

        return array_values(array_unique($violations));
    }

    /**
     * Patrimonial method: installments are expensed, the maxicanone is deferred pro rata temporis on the
     * exact contract days, the remaining commitments are disclosed in the Nota Integrativa.
     */
    public function leaseTreatment(LeaseTerms $terms): array
    {
        $calendar = new FiscalYearCalendar($this->fiscalYearEndMonth);
        $liability = $this->leases->liabilitySchedule($terms);
        $remaining = bcadd(bcmul($this->engine->round($terms->periodicInstallment), (string) $terms->installments, FinancialActuarialEngine::MONEY_SCALE), $this->engine->round($terms->redemptionAmount), FinancialActuarialEngine::MONEY_SCALE);

        return [
            'treatment' => 'off_balance_sheet_commitment',
            'standard' => 'oic_12',
            'implicit_rate_percent' => $liability['annual_rate_percent'],
            'total_contract_days' => $this->leases->totalContractDays($terms->startDate, $terms->endDate),
            'maxicanone_deferral' => $this->leases->maxicanoneDeferral($terms, $calendar),
            'total_commitments' => $remaining,
        ];
    }

    /**
     * Art. 2427 n. 22 c.c. table by fiscal year (patrimonial method against the financial method).
     *
     * @return list<array<string, int|string>>
     */
    public function notaIntegrativa(LeaseTerms $terms, string $taxRatePercent = '24'): array
    {
        return $this->leases->notaIntegrativaTable($terms, new FiscalYearCalendar($this->fiscalYearEndMonth), $taxRatePercent);
    }

    /**
     * Banca d'Italia usury threshold from the average global effective rate (TEGM).
     */
    public function usuryThreshold(string $tegmPercent): string
    {
        $scale = FinancialActuarialEngine::CALC_SCALE;
        $multiplied = bcadd(bcmul($tegmPercent, self::USURY_MULTIPLIER, $scale), self::USURY_ADDITION, $scale);
        $capped = bcadd($tegmPercent, self::USURY_MAX_SPREAD, $scale);

        return $this->engine->round(bccomp($multiplied, $capped, $scale) <= 0 ? $multiplied : $capped, FinancialActuarialEngine::RATE_SCALE);
    }

    public function complianceFindings(LoanTerms $terms, string $effectiveRatePercent, ?string $referenceTegmPercent = null): array
    {
        if ($referenceTegmPercent === null) {
            return [['code' => 'tegm_reference_missing', 'severity' => 'info', 'params' => []]];
        }
        $threshold = $this->usuryThreshold($referenceTegmPercent);
        $params = ['effective_rate' => $effectiveRatePercent, 'threshold' => $threshold, 'tegm' => $referenceTegmPercent];
        if (bccomp($effectiveRatePercent, $threshold, FinancialActuarialEngine::RATE_SCALE) > 0) {
            return [['code' => 'usury_threshold_exceeded', 'severity' => 'critical', 'params' => $params]];
        }
        $warning = bcmul($threshold, self::USURY_WARNING_SHARE, FinancialActuarialEngine::CALC_SCALE);
        if (bccomp($effectiveRatePercent, $warning, FinancialActuarialEngine::RATE_SCALE) >= 0) {
            return [['code' => 'usury_threshold_close', 'severity' => 'warning', 'params' => $params]];
        }

        return [['code' => 'usury_threshold_respected', 'severity' => 'info', 'params' => $params]];
    }

    /**
     * Art. 96 TUIR interest deductibility with carry-forwards.
     *
     * @param  list<array{fiscal_year: int, interest_expense: string, interest_income: string, rol: string}>  $years
     * @param  array<int, string>  $openingSurplus
     * @return list<array<string, int|string>>
     */
    public function rolDeductibility(array $years, string $openingExcessInterest = '0.00', array $openingSurplus = []): array
    {
        return $this->rol->simulate($years, $openingExcessInterest, $openingSurplus);
    }
}
