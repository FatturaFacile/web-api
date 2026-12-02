<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Queries;

use Modules\DebtAndLeasing\Application\Services\LoanScheduleService;
use Modules\DebtAndLeasing\Application\Services\RateFixingRepository;
use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Enums\LoanType;
use Modules\DebtAndLeasing\Domain\Enums\ReferenceBenchmark;
use Modules\DebtAndLeasing\Domain\Strategies\DebtStrategyResolver;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;

/**
 * Legal rules and findings of a loan: hard violations of the jurisdiction and the usury (TEGM) / Swiss rank findings.
 */
final readonly class GetLoanComplianceQuery
{
    public function __construct(
        private LoanScheduleService $schedules,
        private DebtStrategyResolver $strategies,
        private RateFixingRepository $fixings,
    ) {}

    /**
     * @return array{violations: list<string>, findings: list<array{code: string, severity: string, params: array<string, string|int>}>, effective_rate_percent: string|null, usury_threshold_percent: string|null}
     */
    public function __invoke(FinancialLoanOrMortgage $loan): array
    {
        $strategy = $this->strategies->forJurisdiction($loan->jurisdiction);
        $effective = $loan->taeg_isc_percent === null ? null : (string) $loan->taeg_isc_percent;
        $tegm = null;
        if ($loan->jurisdiction === Jurisdiction::IT) {
            $category = $loan->loan_type === LoanType::MORTGAGE_IT ? 'mortgage' : 'loan';
            $tegm = $this->fixings->latest(ReferenceBenchmark::TEGM_IT, $loan->disbursement_date, $category);
        }

        return [
            'violations' => $this->schedules->violations($loan),
            'findings' => $effective === null ? [] : $strategy->complianceFindings($this->schedules->terms($loan), $effective, $tegm),
            'effective_rate_percent' => $effective,
            'usury_threshold_percent' => $loan->tegm_usury_threshold_percent === null ? null : (string) $loan->tegm_usury_threshold_percent,
        ];
    }
}
