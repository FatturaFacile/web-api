<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Queries;

use Modules\DebtAndLeasing\Domain\Enums\Jurisdiction;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Domain\Strategies\DebtStrategyResolver;
use Modules\DebtAndLeasing\Models\AmortizationInstallment;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;

/**
 * Art. 96 TUIR simulation: interest of the Italian loans and of the leases (implicit interest) against 30 % of the ROL.
 * The interest expense of a year defaults to the sum of the interest shares of the schedules due in that year.
 */
final readonly class GetRolDeductibilityQuery
{
    public function __construct(private DebtStrategyResolver $strategies, private FinancialActuarialEngine $engine) {}

    /**
     * @param  list<array{fiscal_year: int, rol: string, interest_income?: string|null, interest_expense?: string|null}>  $years
     * @param  array<int, string>  $openingSurplus
     * @return array{years: list<array<string, int|string>>, scheduled_interest: array<int, string>}
     */
    public function __invoke(array $years, string $openingExcessInterest = '0.00', array $openingSurplus = []): array
    {
        $loanIds = FinancialLoanOrMortgage::query()->where('jurisdiction', Jurisdiction::IT->value)->pluck('id')->all();
        $leaseIds = LeasingContractSchedule::query()->pluck('id')->all();
        $ids = [...$loanIds, ...$leaseIds];

        $input = [];
        $scheduled = [];
        foreach ($years as $year) {
            $fiscalYear = $year['fiscal_year'];
            $interest = $ids === []
                ? '0.00'
                : $this->engine->round((string) AmortizationInstallment::query()
                    ->whereIn('owner_id', $ids)
                    ->whereDate('due_date', '>=', sprintf('%04d-01-01', $fiscalYear))
                    ->whereDate('due_date', '<=', sprintf('%04d-12-31', $fiscalYear))
                    ->sum('interest_share'));
            $scheduled[$fiscalYear] = $interest;
            $input[] = [
                'fiscal_year' => $fiscalYear,
                'interest_expense' => (string) ($year['interest_expense'] ?? $interest),
                'interest_income' => (string) ($year['interest_income'] ?? '0'),
                'rol' => $year['rol'],
            ];
        }

        return [
            'years' => $this->strategies->italian()->rolDeductibility($input, $openingExcessInterest, $openingSurplus),
            'scheduled_interest' => $scheduled,
        ];
    }
}
