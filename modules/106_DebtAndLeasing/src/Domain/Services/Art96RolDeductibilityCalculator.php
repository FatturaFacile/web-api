<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Services;

/**
 * Art. 96 TUIR: net interest expense is deductible up to 30 % of the ROL (Risultato Operativo Lordo) plus the
 * interest income. The non-deductible excess is carried forward without time limit; the unused 30 % ROL
 * capacity is carried forward for the following five periods (oldest used first, after the capacity of the year).
 */
final readonly class Art96RolDeductibilityCalculator
{
    public const string ROL_CAP_PERCENT = '30';

    public const int SURPLUS_VALIDITY_YEARS = 5;

    public function __construct(private FinancialActuarialEngine $engine = new FinancialActuarialEngine) {}

    /**
     * @param  list<array{fiscal_year: int, interest_expense: string, interest_income: string, rol: string}>  $years  ascending
     * @param  string  $openingExcessInterest  non-deductible interest carried forward from earlier periods
     * @param  array<int, string>  $openingSurplus  unused ROL capacity by the fiscal year it arose in
     * @return list<array{
     *     fiscal_year: int, rol: string, rol_capacity: string, interest_expense: string, interest_income: string,
     *     opening_excess_interest: string, surplus_used: string, deductible_interest: string, non_deductible_interest: string,
     *     closing_excess_interest: string, surplus_generated: string, closing_surplus: string
     * }>
     */
    public function simulate(array $years, string $openingExcessInterest = '0.00', array $openingSurplus = []): array
    {
        $scale = FinancialActuarialEngine::MONEY_SCALE;
        $calc = FinancialActuarialEngine::CALC_SCALE;
        $excess = $this->engine->round($openingExcessInterest);
        $surplus = [];
        foreach ($openingSurplus as $year => $amount) {
            $surplus[(int) $year] = $this->engine->round($amount);
        }

        $rows = [];
        foreach ($years as $input) {
            $year = $input['fiscal_year'];
            foreach (array_keys($surplus) as $vintage) {
                if ($year - $vintage > self::SURPLUS_VALIDITY_YEARS) {
                    unset($surplus[$vintage]);
                }
            }
            ksort($surplus);

            $rol = bccomp($input['rol'], '0', $scale) > 0 ? $input['rol'] : '0.00';
            $capacity = $this->engine->round(bcmul($rol, bcdiv(self::ROL_CAP_PERCENT, '100', $calc), $calc));
            $expense = $this->engine->round($input['interest_expense']);
            $income = $this->engine->round($input['interest_income']);
            $totalExpense = bcadd($expense, $excess, $scale);
            $netExpense = bcsub($totalExpense, $income, $scale);
            if (bccomp($netExpense, '0', $scale) < 0) {
                $netExpense = '0.00';
            }

            $fromCapacity = bccomp($netExpense, $capacity, $scale) < 0 ? $netExpense : $capacity;
            $stillNeeded = bcsub($netExpense, $fromCapacity, $scale);
            $surplusUsed = '0.00';
            foreach ($surplus as $vintage => $available) {
                if (bccomp($stillNeeded, '0', $scale) <= 0) {
                    break;
                }
                $take = bccomp($stillNeeded, $available, $scale) < 0 ? $stillNeeded : $available;
                $surplusUsed = bcadd($surplusUsed, $take, $scale);
                $stillNeeded = bcsub($stillNeeded, $take, $scale);
                $surplus[$vintage] = bcsub($available, $take, $scale);
            }
            $surplus = array_filter($surplus, static fn (string $amount): bool => bccomp($amount, '0', 2) > 0);

            $deductibleNet = bcadd($fromCapacity, $surplusUsed, $scale);
            // Interest income offsets expense first; whatever interest expense it covers is always deductible.
            $coveredByIncome = bccomp($totalExpense, $income, $scale) < 0 ? $totalExpense : $income;
            $deductible = bcadd($deductibleNet, $coveredByIncome, $scale);
            $closingExcess = bcsub($totalExpense, $deductible, $scale);

            $generated = bcsub($capacity, $fromCapacity, $scale);
            if (bccomp($generated, '0', $scale) > 0) {
                $surplus[$year] = $generated;
            }

            $rows[] = [
                'fiscal_year' => $year,
                'rol' => $rol,
                'rol_capacity' => $capacity,
                'interest_expense' => $expense,
                'interest_income' => $income,
                'opening_excess_interest' => $excess,
                'surplus_used' => $surplusUsed,
                'deductible_interest' => $deductible,
                'non_deductible_interest' => $closingExcess,
                'closing_excess_interest' => $closingExcess,
                'surplus_generated' => bccomp($generated, '0', $scale) > 0 ? $generated : '0.00',
                'closing_surplus' => array_reduce($surplus, static fn (string $carry, string $amount): string => bcadd($carry, $amount, 2), '0.00'),
            ];
            $excess = $closingExcess;
        }

        return $rows;
    }
}
