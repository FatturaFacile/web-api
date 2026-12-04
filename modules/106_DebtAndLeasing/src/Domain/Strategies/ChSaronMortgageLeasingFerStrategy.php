<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Strategies;

use Modules\DebtAndLeasing\Domain\Enums\AmortizationMethod;
use Modules\DebtAndLeasing\Domain\Enums\AmortizationMode;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Enums\MortgageRank;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\ValueObjects\LeaseTerms;
use Modules\DebtAndLeasing\Domain\ValueObjects\LoanTerms;

/**
 * Switzerland (CO / Swiss GAAP FER 13): mortgages (fixed rate and SARON compounded) with the first/second rank
 * rules, and the lease on the balance sheet (right-of-use asset + lease liability).
 */
final class ChSaronMortgageLeasingFerStrategy extends AbstractDebtAndLeasingStrategy
{
    /** The second-rank mortgage must be amortized within 15 years (or before retirement). */
    public const int SECOND_RANK_MAX_AMORTIZATION_MONTHS = 180;

    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::CH;
    }

    public function validateLoan(LoanTerms $terms): array
    {
        $violations = $this->commonLoanViolations($terms);

        if ($terms->loanType->jurisdiction() !== Jurisdiction::CH) {
            $violations[] = 'loan_type_not_swiss';
        }

        if ($terms->mortgageRank === MortgageRank::NONE) {
            $violations[] = 'swiss_mortgage_requires_rank';
        }

        if ($terms->mortgageRank === MortgageRank::SECOND_RANK) {
            if ($terms->method !== AmortizationMethod::SWISS_DIRECT_INDIRECT) {
                $violations[] = 'second_rank_requires_amortization';
            }
            $months = $terms->amortizationMonths;
            if ($months === null || $months < 1) {
                $violations[] = 'second_rank_requires_amortization';
            } elseif ($months > self::SECOND_RANK_MAX_AMORTIZATION_MONTHS) {
                $violations[] = 'second_rank_amortization_exceeds_15_years';
            }
            if ($terms->amortizingAmount === null || bccomp($terms->amortizingAmount, '0', 6) <= 0) {
                $violations[] = 'second_rank_requires_amortization';
            }
            if ($months !== null && $months > 0 && $terms->disbursementDate !== null && $terms->borrowerRetirementDate !== null) {
                $amortizationEnd = $terms->disbursementDate->modify(sprintf('+%d months', $months));
                if ($amortizationEnd > $terms->borrowerRetirementDate) {
                    $violations[] = 'second_rank_amortization_after_retirement';
                }
            }
        }

        return array_values(array_unique($violations));
    }

    /**
     * Lease on balance sheet: the right-of-use asset and the lease liability are capitalized at the implicit
     * rate; each installment is split into interest and liability reduction, plus the straight-line depreciation.
     */
    public function leaseTreatment(LeaseTerms $terms): array
    {
        $schedule = $this->leases->liabilitySchedule($terms);
        $assetValue = $this->engine->round($terms->assetValue);
        $count = $terms->installments;
        $depreciationPerPeriod = $this->engine->round(bcdiv($assetValue, (string) $count, FinancialActuarialEngine::CALC_SCALE));
        $depreciated = '0.00';
        $periods = [];
        foreach ($schedule['rows'] as $row) {
            $isLast = $row['installment_number'] === $count;
            $depreciation = $isLast ? bcsub($assetValue, $depreciated, FinancialActuarialEngine::MONEY_SCALE) : $depreciationPerPeriod;
            $depreciated = bcadd($depreciated, $depreciation, FinancialActuarialEngine::MONEY_SCALE);
            $periods[] = $row + [
                'depreciation' => $depreciation,
                'right_of_use_net_book_value' => bcsub($assetValue, $depreciated, FinancialActuarialEngine::MONEY_SCALE),
                'total_expense' => bcadd($depreciation, $row['interest'], FinancialActuarialEngine::MONEY_SCALE),
            ];
        }

        return [
            'treatment' => 'on_balance_sheet',
            'standard' => 'swiss_gaap_fer_13',
            'implicit_rate_percent' => $schedule['annual_rate_percent'],
            'initial_recognition' => [
                'right_of_use_asset' => $assetValue,
                'lease_liability' => $schedule['financed_amount'],
                'initial_payment' => $this->engine->round($terms->initialDownPayment),
            ],
            'periods' => $periods,
        ];
    }

    public function complianceFindings(LoanTerms $terms, string $effectiveRatePercent, ?string $referenceTegmPercent = null): array
    {
        $findings = [];
        if ($terms->mortgageRank === MortgageRank::SECOND_RANK && $terms->amortizationMonths !== null) {
            $findings[] = [
                'code' => 'second_rank_amortization_deadline',
                'severity' => 'info',
                'params' => ['months' => $terms->amortizationMonths, 'max_months' => self::SECOND_RANK_MAX_AMORTIZATION_MONTHS],
            ];
        }
        if ($terms->amortizationMode === AmortizationMode::INDIRECT && $terms->method === AmortizationMethod::SWISS_DIRECT_INDIRECT) {
            $findings[] = ['code' => 'indirect_amortization_pillar', 'severity' => 'info', 'params' => []];
        }

        return $findings;
    }
}
