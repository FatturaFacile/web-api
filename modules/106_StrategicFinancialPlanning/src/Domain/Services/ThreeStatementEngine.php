<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Services;

use Modules\StrategicFinancialPlanning\Domain\Data\DebtFacility;
use Modules\StrategicFinancialPlanning\Domain\Data\EngineInput;
use Modules\StrategicFinancialPlanning\Domain\Enums\AmortizationType;
use Modules\StrategicFinancialPlanning\Domain\Enums\Jurisdiction;
use Modules\StrategicFinancialPlanning\Domain\Enums\RateBenchmark;

/**
 * Monthly three statement model (income statement, balance sheet, indirect cash flow) of a scenario.
 *
 * Everything is computed in integer cents and every balance sheet movement is carried by the cash flow statement, so
 * Assets = Liabilities + Equity holds to the cent in every month. The only circularity is the interest on the revolving
 * credit line and on the deposits: it depends on the average balance, which depends on the cash flow, which depends on that
 * interest. It is resolved per month by a fixed point iteration (tolerance 0.01 currency units, at most 50 iterations).
 * Taxes are accrued on the pre-tax result and paid quarterly, so they only move the cash through their payable.
 */
final class ThreeStatementEngine
{
    public const float TOLERANCE_CENTS = 1.0;

    public const int MAX_ITERATIONS = 50;

    private const int SEED_MONTHS = 8;

    /**
     * @return array{months: list<array<string, mixed>>, meta: array<string, mixed>}
     */
    public function project(EngineInput $in): array
    {
        $horizon = $in->horizonMonths;
        $o = $in->opening;
        $drivers = $in->drivers;
        $italy = $in->jurisdiction === Jurisdiction::IT_OIC;
        $firstCalendarMonth = (int) $in->startMonth->format('n');
        $mix = $this->normalizedMix($in->revenueMix);

        $baseRevenue = $drivers->get('base_monthly_revenue');
        $baseCogs = $baseRevenue * (1 - $drivers->get('gross_margin_pct') / 100);
        $loading0 = 1 + ($drivers->get('employer_social_pct') + $drivers->get('pension_lpp_pct') + $drivers->get('tfr_rate_pct')) / 100;
        $baseGross = $drivers->get('base_monthly_personnel_cost') / max(0.01, $loading0);

        $volume = array_fill(0, count($mix), 1.0);
        $price = array_fill(0, count($mix), 1.0);
        $cogsIndex = 1.0;
        $opexIndex = 1.0;
        $salaryIndex = 1.0;

        [$capexOut, $capexDep] = $this->capexSchedules($in);
        $existingPpeMonths = max(1, (int) round($drivers->get('existing_ppe_remaining_months')));
        $existingPpe = $o->get('fixed_assets_net');
        $existingPpeMonthly = intdiv($existingPpe, $existingPpeMonths);

        $vatRate0 = $drivers->get('vat_rate_pct') / 100;
        $seed = static fn (float $value): array => array_fill(0, self::SEED_MONTHS, $value);
        $history = [
            'sales' => $seed($baseRevenue * (1 + $vatRate0)),
            'purchases' => $seed(($baseCogs + $drivers->get('opex_monthly')) * (1 + $vatRate0 * $drivers->get('vat_deductible_pct') / 100)),
            'cogs' => $seed($baseCogs),
        ];

        $debts = [];
        $debts[] = ['name' => 'existing', 'bal' => $o->get('term_debt'), 'initial' => $o->get('term_debt'), 'facility' => null];

        foreach ($in->debts as $facility) {
            $debts[] = ['name' => $facility->name, 'bal' => 0, 'initial' => Money::cents($facility->principal), 'facility' => $facility];
        }

        $state = [
            'cash' => $o->get('cash'), 'od' => $o->get('overdraft'), 'ar' => $o->get('receivables'), 'inv' => $o->get('inventory'),
            'ppe' => $o->get('fixed_assets_net'), 'ap' => $o->get('payables'), 'vat' => $o->get('vat_payable') - $o->get('vat_credit'),
            'tax' => $o->get('tax_payable'), 'prov' => $o->get('provision'), 'sc' => $o->get('share_capital'), 'lr' => $o->get('legal_reserves'),
            're' => $o->get('retained_earnings'), 'ytd' => $o->get('current_result'), 'nol' => $o->get('nol_opening'),
        ];
        $priorYearResult = $o->get('current_result');

        $months = [];
        $maxIterations = 0;

        for ($t = 1; $t <= $horizon; $t++) {
            $d = static fn (string $key): float => $drivers->get($key, $t);
            $calendarMonth = (($firstCalendarMonth - 1 + $t - 1) % 12) + 1;
            $period = $in->startMonth->addMonths($t - 1);

            if ($calendarMonth === 1) {
                $state['re'] += $state['ytd'];
                $priorYearResult = $state['ytd'];
                $state['ytd'] = 0;
            }

            $dividends = 0;

            if ($calendarMonth === 6 && $d('dividend_payout_pct') > 0) {
                $dividends = Money::round($d('dividend_payout_pct') / 100 * max(0, $priorYearResult));
                $state['re'] -= $dividends;
            }

            // Revenue, cost of sales and operating expenses.
            $volumeIndex = 0.0;
            $revenueIndex = 0.0;

            foreach ($mix as $i => $category) {
                $volume[$i] *= $this->monthlyFactor($d('volume_growth_pct') + $category['volume_growth_delta_pct']);
                $price[$i] *= $this->monthlyFactor($d('price_index_pct') + $category['price_index_delta_pct']);
                $volumeIndex += $category['share'] * $volume[$i];
                $revenueIndex += $category['share'] * $volume[$i] * $price[$i];
            }

            $cogsIndex *= $this->monthlyFactor($d('cogs_inflation_pct'));
            $opexIndex *= $this->monthlyFactor($d('opex_inflation_pct'));
            $salaryIndex *= $this->monthlyFactor($d('salary_inflation_pct'));

            $revenue = Money::round($baseRevenue * $revenueIndex * 100);
            $cogs = Money::round($baseCogs * $volumeIndex * $cogsIndex * 100);
            $opex = Money::round($d('opex_monthly') * $opexIndex * 100);

            // Personnel: existing staff, planned hires and exits, employer charges, pension (CH) and TFR (IT).
            $gross = $baseGross * $salaryIndex;

            foreach ($in->headcount as $line) {
                if ($line->activeIn($t)) {
                    $gross += $line->headcount * $line->grossAnnualSalary / 12 * $salaryIndex;
                }
            }

            $gross = max(0.0, $gross);
            $grossCents = Money::round($gross * 100);
            $charges = Money::round($gross * $d('employer_social_pct'));
            $pension = Money::round($gross * $d('pension_lpp_pct'));
            $tfrAccrual = Money::round($gross * $d('tfr_rate_pct'));
            $tfrRevaluation = $italy ? Money::round($state['prov'] * $d('tfr_revaluation_pct') / 100 / 12) : 0;
            $personnel = $grossCents + $charges + $pension + $tfrAccrual + $tfrRevaluation;

            $ebitda = $revenue - $cogs - $personnel - $opex;
            $depreciation = $capexDep[$t] + ($t <= $existingPpeMonths ? ($t === $existingPpeMonths ? $existingPpe - $existingPpeMonthly * ($existingPpeMonths - 1) : $existingPpeMonthly) : 0);
            $ebit = $ebitda - $depreciation;

            $fxIndex = 1 + $d('fx_delta_pct') / 100 * min(1.0, $t / 12);
            $fx = Money::round(($revenue * $d('foreign_revenue_share_pct') / 100 - ($cogs + $opex) * $d('foreign_cost_share_pct') / 100) * ($fxIndex - 1));

            // VAT / MWST.
            $vatRate = $d('vat_rate_pct') / 100;
            $vatOut = Money::round($revenue * $vatRate);
            $vatIn = Money::round(($cogs + $opex) * $vatRate * $d('vat_deductible_pct') / 100);
            $vatOpening = $state['vat'];
            $quarterly = $d('vat_quarterly') >= 0.5;
            $vatPaid = (! $quarterly || in_array($calendarMonth, [1, 4, 7, 10], true)) ? max(0, $vatOpening) : 0;
            $vatClosing = $vatOpening + $vatOut - $vatIn - $vatPaid;

            // Working capital.
            $history['sales'][] = $revenue / 100 * (1 + $vatRate);
            $history['purchases'][] = ($cogs + $opex) / 100 * (1 + $vatRate * $d('vat_deductible_pct') / 100);
            $history['cogs'][] = $cogs / 100;
            $receivables = Money::round($this->trailing($history['sales'], $d('dso')) * 100);
            $payables = Money::round($this->trailing($history['purchases'], $d('dpo')) * 100);
            $inventory = Money::round($this->trailing($history['cogs'], $d('dio')) * 100);

            // Debt service of the term facilities (interest on the opening balance, so it is not circular).
            $drawdowns = 0;
            $principalPaid = 0;
            $termInterest = 0;
            $debtBalances = [];

            foreach ($debts as $index => $debt) {
                [$draw, $principal, $interest, $closing] = $this->facilityStep($debt, $t, $d, $italy);
                $debts[$index]['bal'] = $closing;
                $drawdowns += $draw;
                $principalPaid += $principal;
                $termInterest += $interest;
                $debtBalances[] = $closing;
            }

            $termDebt = array_sum($debtBalances);

            $capex = $capexOut[$t];
            $taxPaid = in_array($calendarMonth, [3, 6, 9, 12], true) ? $state['tax'] : 0;

            $benchmark = $italy ? $d('euribor_pct') : $d('saron_pct');
            $overdraftRate = ($benchmark + $d('interest_shock_bps') / 100 + $d('overdraft_spread_bps') / 100) / 100 / 12;
            $depositRate = $d('deposit_rate_pct') / 100 / 12;
            $openNet = $state['cash'] - $state['od'];

            $fixed = compact(
                'revenue', 'cogs', 'personnel', 'opex', 'ebitda', 'depreciation', 'ebit', 'fx', 'termInterest', 'receivables', 'inventory', 'payables',
                'vatClosing', 'vatOpening', 'tfrAccrual', 'tfrRevaluation', 'drawdowns', 'principalPaid', 'dividends', 'capex', 'taxPaid', 'openNet',
            );

            // Fixed point iteration on the revolver interest and the deposit income.
            $overdraftInterest = 0;
            $depositIncome = 0;
            $iterations = 0;
            $statement = [];

            $usedOverdraftInterest = 0;
            $usedDepositIncome = 0;

            while ($iterations < self::MAX_ITERATIONS) {
                $iterations++;
                $usedOverdraftInterest = $overdraftInterest;
                $usedDepositIncome = $depositIncome;
                $statement = $this->settle($fixed, $state, $d, $italy, $usedOverdraftInterest, $usedDepositIncome);
                $closingNet = $statement['closing_net'];
                $overdraft = max(0, -$closingNet);
                $cash = max(0, $closingNet);
                $newOverdraftInterest = $overdraftRate * ($state['od'] + $overdraft) / 2;
                $newDepositIncome = $depositRate * ($state['cash'] + $cash) / 2;

                $converged = abs($newOverdraftInterest - $overdraftInterest) < self::TOLERANCE_CENTS && abs($newDepositIncome - $depositIncome) < self::TOLERANCE_CENTS;
                $overdraftInterest = Money::round($newOverdraftInterest);
                $depositIncome = Money::round($newDepositIncome);

                if ($converged) {
                    break;
                }
            }

            $maxIterations = max($maxIterations, $iterations);
            $closingNet = $statement['closing_net'];
            $overdraft = max(0, -$closingNet);
            $cash = max(0, $closingNet);

            $state['cash'] = $cash;
            $state['od'] = $overdraft;
            $state['ar'] = $receivables;
            $state['inv'] = $inventory;
            $state['ppe'] += $capex - $depreciation;
            $state['ap'] = $payables;
            $state['vat'] = $vatClosing;
            $state['tax'] = $statement['tax_closing'];
            $state['prov'] += $tfrAccrual + $tfrRevaluation;
            $state['ytd'] += $statement['net_income'];
            $state['nol'] = $statement['nol_closing'];

            $months[] = $this->emit($t, $period->format('Y-m'), $fixed, $statement, $state, $termDebt, $usedOverdraftInterest, $usedDepositIncome, $grossCents, $charges, $pension, $tfrAccrual + $tfrRevaluation, $iterations, $in->opening->get('credit_line_limit'), $d('overdraft_limit'), $d('min_cash_buffer'));
        }

        return [
            'months' => $months,
            'meta' => [
                'max_iterations' => $maxIterations,
                'tolerance' => self::TOLERANCE_CENTS / 100,
                'horizon_months' => $horizon,
                'all_balanced' => ! in_array(false, array_map(static fn (array $m): bool => $m['balance']['check'] === 0.0, $months), true),
            ],
        ];
    }

    /**
     * Income statement, taxes and cash flow of the month for a given revolver interest and deposit income (cents).
     *
     * @param  array<string, int>  $f
     * @param  array<string, int>  $state
     * @return array<string, mixed>
     */
    private function settle(array $f, array $state, callable $d, bool $italy, int $overdraftInterest, int $depositIncome): array
    {
        $ebt = $f['ebit'] + $f['fx'] - $f['termInterest'] - $overdraftInterest + $depositIncome;

        $nol = $state['nol'];
        $limit = $d('nol_limit_pct') / 100;
        $taxable = $ebt;

        if ($ebt < 0) {
            $nol += -$ebt;
            $taxable = 0;
        } elseif ($nol > 0) {
            $offset = min($nol, Money::round($ebt * $limit));
            $taxable = $ebt - $offset;
            $nol -= $offset;
        }

        $tax = $italy
            ? Money::round($taxable * $d('ires_pct') / 100) + Money::round(max(0, $f['ebit'] + $f['personnel']) * $d('irap_pct') / 100)
            : Money::round($taxable * $d('ch_tax_pct') / 100);

        $netIncome = $ebt - $tax;
        $taxClosing = $state['tax'] + $tax - $f['taxPaid'];

        $interestExpense = $f['termInterest'] + $overdraftInterest;
        $netInterest = $interestExpense - $depositIncome;

        $deltaReceivables = $f['receivables'] - $state['ar'];
        $deltaInventory = $f['inventory'] - $state['inv'];
        $deltaPayables = $f['payables'] - $state['ap'];
        $deltaVat = $f['vatClosing'] - $f['vatOpening'];
        $deltaTaxes = $taxClosing - $state['tax'];
        $deltaProvision = $f['tfrAccrual'] + $f['tfrRevaluation'];

        $beforeWorkingCapital = $netIncome + $f['depreciation'] + $deltaProvision + $netInterest;
        $operating = $beforeWorkingCapital - $deltaReceivables - $deltaInventory + $deltaPayables + $deltaVat + $deltaTaxes;
        $investing = -$f['capex'];
        $financing = $f['drawdowns'] - $f['principalPaid'] - $netInterest - $f['dividends'];
        $netFlow = $operating + $investing + $financing;

        return [
            'ebt' => $ebt, 'tax' => $tax, 'net_income' => $netIncome, 'tax_closing' => $taxClosing, 'nol_closing' => $nol,
            'interest_expense' => $interestExpense, 'net_interest' => $netInterest,
            'delta_receivables' => $deltaReceivables, 'delta_inventory' => $deltaInventory, 'delta_payables' => $deltaPayables, 'delta_vat' => $deltaVat,
            'delta_taxes' => $deltaTaxes, 'delta_provision' => $deltaProvision, 'before_working_capital' => $beforeWorkingCapital,
            'operating' => $operating, 'investing' => $investing, 'financing' => $financing, 'net_flow' => $netFlow,
            'closing_net' => $f['openNet'] + $netFlow,
        ];
    }

    /**
     * @param  array<string, int>  $f
     * @param  array<string, mixed>  $s
     * @param  array<string, int>  $state
     * @return array<string, mixed>
     */
    private function emit(int $t, string $period, array $f, array $s, array $state, int $termDebt, int $overdraftInterest, int $depositIncome, int $gross, int $charges, int $pension, int $tfr, int $iterations, int $openingLimit, float $limitDriver, float $bufferDriver): array
    {
        $m = Money::decimal(...);
        $vatPayable = max(0, $state['vat']);
        $vatCredit = max(0, -$state['vat']);
        $assets = $state['cash'] + $state['ar'] + $state['inv'] + $vatCredit + $state['ppe'];
        $liabilities = $state['od'] + $state['ap'] + $vatPayable + $state['tax'] + $state['prov'] + $termDebt;
        $equity = $state['sc'] + $state['lr'] + $state['re'] + $state['ytd'];
        $limit = $limitDriver > 0 ? Money::cents($limitDriver) : $openingLimit;
        $principalAndInterest = $f['principalPaid'] + $s['interest_expense'];

        return [
            'index' => $t,
            'period' => $period,
            'iterations' => $iterations,
            'income' => [
                'revenue' => $m($f['revenue']), 'cogs' => $m($f['cogs']), 'gross_margin' => $m($f['revenue'] - $f['cogs']),
                'personnel' => $m($f['personnel']), 'personnel_gross' => $m($gross), 'personnel_charges' => $m($charges), 'personnel_pension' => $m($pension),
                'personnel_tfr' => $m($tfr), 'opex' => $m($f['opex']), 'ebitda' => $m($f['ebitda']), 'depreciation' => $m($f['depreciation']),
                'ebit' => $m($f['ebit']), 'interest_expense' => $m($s['interest_expense']), 'interest_income' => $m($depositIncome),
                'fx_result' => $m($f['fx']), 'ebt' => $m($s['ebt']), 'taxes' => $m($s['tax']), 'net_income' => $m($s['net_income']),
            ],
            'balance' => [
                'cash' => $m($state['cash']), 'receivables' => $m($state['ar']), 'inventory' => $m($state['inv']), 'vat_credit' => $m($vatCredit),
                'fixed_assets_net' => $m($state['ppe']), 'total_assets' => $m($assets),
                'overdraft' => $m($state['od']), 'payables' => $m($state['ap']), 'vat_payable' => $m($vatPayable), 'tax_payable' => $m($state['tax']),
                'provision' => $m($state['prov']), 'term_debt' => $m($termDebt), 'total_liabilities' => $m($liabilities),
                'share_capital' => $m($state['sc']), 'legal_reserves' => $m($state['lr']), 'retained_earnings' => $m($state['re']),
                'current_net_income' => $m($state['ytd']), 'total_equity' => $m($equity), 'total_liabilities_equity' => $m($liabilities + $equity),
                'check' => $m($assets - $liabilities - $equity),
            ],
            'cashflow' => [
                'net_income' => $m($s['net_income']), 'depreciation' => $m($f['depreciation']), 'provision_change' => $m($s['delta_provision']),
                'interest_addback' => $m($s['net_interest']), 'before_working_capital' => $m($s['before_working_capital']),
                'delta_receivables' => $m(-$s['delta_receivables']), 'delta_inventory' => $m(-$s['delta_inventory']), 'delta_payables' => $m($s['delta_payables']),
                'delta_vat' => $m($s['delta_vat']), 'delta_taxes' => $m($s['delta_taxes']), 'operating' => $m($s['operating']),
                'capex' => $m(-$f['capex']), 'investing' => $m($s['investing']),
                'drawdowns' => $m($f['drawdowns']), 'principal_repayments' => $m(-$f['principalPaid']), 'interest_paid' => $m(-$s['net_interest']),
                'dividends' => $m(-$f['dividends']), 'financing' => $m($s['financing']), 'net_cash_flow' => $m($s['net_flow']),
                'opening_cash' => $m($f['openNet']), 'closing_cash' => $m($s['closing_net']), 'taxes_paid' => $m($f['taxPaid']),
            ],
            'debt' => [
                'principal' => $m($f['principalPaid']), 'interest' => $m($s['interest_expense']), 'revolver_interest' => $m($overdraftInterest),
                'debt_service' => $m($principalAndInterest), 'net_financial_position' => $m($termDebt + $state['od'] - $state['cash']),
                'liquidity' => $m($state['cash'] - $state['od'] + $limit), 'credit_limit' => $m($limit), 'min_cash_buffer' => round($bufferDriver, 2),
            ],
        ];
    }

    /**
     * One month of a term facility: [drawdown, principal repaid, interest, closing balance] in cents.
     *
     * @param  array{name: string, bal: int, initial: int, facility: DebtFacility|null}  $debt
     * @return array{0: int, 1: int, 2: int, 3: int}
     */
    private function facilityStep(array $debt, int $t, callable $d, bool $italy): array
    {
        $facility = $debt['facility'];
        $balance = $debt['bal'];

        if ($facility === null) {
            $rate = $d('existing_debt_rate_pct') / 100 / 12;
            $remaining = max(1, (int) round($d('existing_debt_remaining_months'))) - $t + 1;

            if ($balance <= 0 || $remaining < 1) {
                return [0, 0, 0, $balance];
            }

            $interest = Money::round($balance * $rate);
            $principal = $remaining === 1 ? $balance : $this->annuityPrincipal($balance, $rate, $remaining, $interest);

            return [0, $principal, $interest, $balance - $principal];
        }

        if ($t < $facility->startMonth) {
            return [0, 0, 0, 0];
        }

        if ($t === $facility->startMonth) {
            return [$debt['initial'], 0, 0, $debt['initial']];
        }

        $end = $facility->startMonth + $facility->durationMonths;

        if ($balance <= 0 || $t > $end) {
            return [0, 0, 0, $balance];
        }

        $annual = match ($facility->benchmark) {
            RateBenchmark::FIXED => $facility->fixedRatePct,
            RateBenchmark::EURIBOR => $d('euribor_pct') + $d('interest_shock_bps') / 100 + $facility->spreadBps / 100,
            RateBenchmark::SARON => $d('saron_pct') + $d('interest_shock_bps') / 100 + $facility->spreadBps / 100,
        };
        $rate = max(0.0, $annual) / 100 / 12;
        $interest = Money::round($balance * $rate);
        $remaining = $end - $t + 1;

        $principal = match ($facility->amortization) {
            AmortizationType::FRENCH => $remaining === 1 ? $balance : $this->annuityPrincipal($balance, $rate, $remaining, $interest),
            AmortizationType::ITALIAN => $remaining === 1 ? $balance : min($balance, intdiv($debt['initial'], max(1, $facility->durationMonths))),
            AmortizationType::BULLET => $remaining === 1 ? $balance : 0,
        };

        return [0, $principal, $interest, $balance - $principal];
    }

    private function annuityPrincipal(int $balance, float $rate, int $remaining, int $interest): int
    {
        $payment = $rate > 0 ? $balance * $rate / (1 - (1 + $rate) ** -$remaining) : $balance / $remaining;

        return max(0, min($balance, Money::round($payment) - $interest));
    }

    /**
     * Capex cash out and depreciation per month (index 1..horizon), straight line, the last month takes the rounding remainder.
     *
     * @return array{0: array<int, int>, 1: array<int, int>}
     */
    private function capexSchedules(EngineInput $in): array
    {
        $out = array_fill(1, $in->horizonMonths, 0);
        $dep = array_fill(1, $in->horizonMonths, 0);

        foreach ($in->capex as $item) {
            $amount = Money::cents($item->amount);

            if ($item->month >= 1 && $item->month <= $in->horizonMonths) {
                $out[$item->month] += $amount;
            } else {
                continue;
            }

            $life = max(1, $item->usefulLifeMonths);
            $monthly = intdiv($amount, $life);
            $start = max($item->month, $item->depreciationStartMonth);

            for ($i = 0; $i < $life; $i++) {
                $month = $start + $i;

                if ($month > $in->horizonMonths) {
                    break;
                }

                $dep[$month] += $i === $life - 1 ? $amount - $monthly * ($life - 1) : $monthly;
            }
        }

        return [$out, $dep];
    }

    /**
     * @param  list<array{category: string, share_pct: float, volume_growth_delta_pct: float, price_index_delta_pct: float}>  $mix
     * @return list<array{share: float, volume_growth_delta_pct: float, price_index_delta_pct: float}>
     */
    private function normalizedMix(array $mix): array
    {
        $total = array_sum(array_column($mix, 'share_pct'));

        if ($mix === [] || $total <= 0) {
            return [['share' => 1.0, 'volume_growth_delta_pct' => 0.0, 'price_index_delta_pct' => 0.0]];
        }

        return array_map(static fn (array $row): array => [
            'share' => $row['share_pct'] / $total,
            'volume_growth_delta_pct' => $row['volume_growth_delta_pct'],
            'price_index_delta_pct' => $row['price_index_delta_pct'],
        ], $mix);
    }

    private function monthlyFactor(float $annualPct): float
    {
        return max(0.01, 1 + $annualPct / 100) ** (1 / 12);
    }

    /**
     * Balance that covers the given number of days of a monthly flow: whole months back from the current one plus a fraction.
     *
     * @param  list<float>  $series  monthly flows, the last element is the current month
     */
    private function trailing(array $series, float $days): float
    {
        $days = max(0.0, $days);
        $full = (int) floor($days / 30);
        $fraction = ($days - $full * 30) / 30;
        $last = count($series) - 1;
        $sum = 0.0;

        for ($i = 0; $i < $full; $i++) {
            $sum += $series[$last - $i];
        }

        if ($fraction > 0) {
            $sum += $fraction * $series[$last - $full];
        }

        return $sum;
    }
}
