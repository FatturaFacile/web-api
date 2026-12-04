<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\Section;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Consolidated financial statements from the final balances by group account (debit minus credit, presentation currency): balance sheet (Stato
 * Patrimoniale / Bilanz), income statement (Conto Economico / Erfolgsrechnung), cash flow statement by the indirect method (OIC 10 / Swiss GAAP FER 4)
 * and the statement of changes in consolidated equity with CTA and minority interests.
 *
 * Cash flow: net result, non-cash charges (depreciation, goodwill amortization and impairment) and the change of the working capital and tax accounts give
 * the operating flow; the change of the investing and financing accounts the others; what remains of the change of cash is shown as exchange rate effect
 * and other movements. It needs the opening balances of the packages.
 */
final class StatementBuilder
{
    private const array AssetSections = [Section::Cash, Section::Receivables, Section::Inventory, Section::FixedAssets, Section::Intangibles, Section::Investments, Section::OtherAssets];

    private const array LiabilitySections = [Section::Payables, Section::Loans, Section::TaxLiabilities, Section::Provisions, Section::OtherLiabilities];

    private const array IncomeSections = [Section::Revenue, Section::CostOfSales, Section::OperatingCosts, Section::Financial, Section::Taxes];

    /**
     * @param  array<string, string>  $final  Final balance by group account
     * @param  array<string, string>  $opening  Opening balance by group account (balance sheet accounts)
     * @param  array<string, array{nature: AccountNature, name: string|null}>  $hints  Nature and name of the accounts outside the preset
     * @return array{balance_sheet: array<string, mixed>, income_statement: array<string, mixed>, cash_flow: array<string, mixed>, equity_changes: array<string, mixed>}
     */
    public function build(array $final, array $opening, array $hints = []): array
    {
        $result = $this->income($final, $hints);

        return [
            'balance_sheet' => $this->balanceSheet($final, $hints, $result),
            'income_statement' => $result['statement'],
            'cash_flow' => $this->cashFlow($final, $opening, $hints, $result),
            'equity_changes' => $this->equityChanges($final, $opening, $result),
        ];
    }

    /**
     * @param  array<string, string>  $final
     * @param  array<string, array{nature: AccountNature, name: string|null}>  $hints
     * @return array{statement: array<string, mixed>, net_income: string, nci: string, group: string}
     */
    private function income(array $final, array $hints): array
    {
        $rows = [];
        $netIncome = Dec::zero();

        foreach (self::IncomeSections as $section) {
            $accounts = $this->accountsOf($final, $hints, $section);
            $subtotal = Dec::zero();

            if ($accounts === []) {
                continue;
            }

            $rows[] = $this->row('section_'.$section->value, 'CONS.ROW.SECTION_'.strtoupper($section->value), null, null, 0, 'subtotal', Dec::zero());
            $header = array_key_last($rows);

            foreach ($accounts as $code => $balance) {
                $amount = Dec::neg($balance);
                $subtotal = Dec::add($subtotal, $amount);
                $rows[] = $this->accountRow((string) $code, $hints, 1, $amount);
            }

            $rows[$header]['amount'] = $subtotal;
            $netIncome = Dec::add($netIncome, $subtotal);
        }

        $nci = Dec::norm($final[GroupChart::NciResultAllocation] ?? '0');
        $group = Dec::sub($netIncome, $nci);

        $rows[] = $this->row('net_income', 'CONS.ROW.NET_INCOME', null, null, 0, 'total', $netIncome);
        $rows[] = $this->row('nci_result', 'CONS.ROW.NCI_RESULT', null, GroupChart::NciResultAllocation, 1, 'line', $nci);
        $rows[] = $this->row('net_income_group', 'CONS.ROW.NET_INCOME_GROUP', null, null, 0, 'total', $group);

        return [
            'statement' => ['rows' => $rows, 'net_income' => $netIncome, 'net_income_nci' => $nci, 'net_income_group' => $group],
            'net_income' => $netIncome,
            'nci' => $nci,
            'group' => $group,
        ];
    }

    /**
     * @param  array<string, string>  $final
     * @param  array<string, array{nature: AccountNature, name: string|null}>  $hints
     * @param  array{statement: array<string, mixed>, net_income: string, nci: string, group: string}  $income
     * @return array<string, mixed>
     */
    private function balanceSheet(array $final, array $hints, array $income): array
    {
        $rows = [];
        $assets = Dec::zero();
        $liabilities = Dec::zero();
        $equity = Dec::zero();

        foreach (self::AssetSections as $section) {
            $subtotal = $this->sectionRows($rows, $final, $hints, $section, false);
            $assets = Dec::add($assets, $subtotal);
        }

        $rows[] = $this->row('total_assets', 'CONS.ROW.TOTAL_ASSETS', null, null, 0, 'total', $assets);

        foreach (self::LiabilitySections as $section) {
            $subtotal = $this->sectionRows($rows, $final, $hints, $section, true);
            $liabilities = Dec::add($liabilities, $subtotal);
        }

        $rows[] = $this->row('total_liabilities', 'CONS.ROW.TOTAL_LIABILITIES', null, null, 0, 'total', $liabilities);

        $equity = Dec::add($equity, $this->sectionRows($rows, $final, $hints, Section::Equity, true));
        $rows[] = $this->row('result_group', 'CONS.ROW.RESULT_GROUP', null, null, 1, 'line', $income['group']);
        $equity = Dec::add($equity, $income['group']);
        $equity = Dec::add($equity, $this->sectionRows($rows, $final, $hints, Section::Nci, true));
        $rows[] = $this->row('total_equity', 'CONS.ROW.TOTAL_EQUITY', null, null, 0, 'total', $equity);

        $totalLiabilitiesEquity = Dec::add($liabilities, $equity);
        $rows[] = $this->row('total_liabilities_equity', 'CONS.ROW.TOTAL_LIABILITIES_EQUITY', null, null, 0, 'total', $totalLiabilitiesEquity);

        return [
            'rows' => $rows,
            'total_assets' => $assets,
            'total_liabilities_equity' => $totalLiabilitiesEquity,
            'is_balanced' => Dec::isZero(Dec::sub($assets, $totalLiabilitiesEquity)),
        ];
    }

    /**
     * Adds the section header and its accounts to the rows and returns the subtotal (natural sign: assets debit, the rest credit).
     *
     * @param  list<array<string, mixed>>  $rows
     * @param  array<string, string>  $final
     * @param  array<string, array{nature: AccountNature, name: string|null}>  $hints
     */
    private function sectionRows(array &$rows, array $final, array $hints, Section $section, bool $credit): string
    {
        $accounts = $this->accountsOf($final, $hints, $section);

        if ($accounts === []) {
            return Dec::zero();
        }

        $rows[] = $this->row('section_'.$section->value, 'CONS.ROW.SECTION_'.strtoupper($section->value), null, null, 0, 'subtotal', Dec::zero());
        $header = array_key_last($rows);
        $subtotal = Dec::zero();

        foreach ($accounts as $code => $balance) {
            $amount = $credit ? Dec::neg($balance) : Dec::norm($balance);
            $subtotal = Dec::add($subtotal, $amount);
            $rows[] = $this->accountRow((string) $code, $hints, 1, $amount);
        }

        $rows[$header]['amount'] = $subtotal;

        return $subtotal;
    }

    /**
     * @param  array<string, string>  $final
     * @param  array<string, string>  $opening
     * @param  array<string, array{nature: AccountNature, name: string|null}>  $hints
     * @param  array{statement: array<string, mixed>, net_income: string, nci: string, group: string}  $income
     * @return array<string, mixed>
     */
    private function cashFlow(array $final, array $opening, array $hints, array $income): array
    {
        if ($opening === []) {
            return ['available' => false, 'reason_key' => 'CONS.ERR.CASH_FLOW_NO_OPENING', 'rows' => [], 'opening_cash' => Dec::zero(), 'closing_cash' => Dec::norm($final[GroupChart::Cash] ?? '0'), 'net_change' => Dec::zero()];
        }

        $openingCash = Dec::norm($opening[GroupChart::Cash] ?? '0');
        $closingCash = Dec::norm($final[GroupChart::Cash] ?? '0');
        $netChange = Dec::sub($closingCash, $openingCash);

        $nonCash = Dec::add(Dec::add(Dec::norm($final[GroupChart::Depreciation] ?? '0'), Dec::norm($final[GroupChart::GoodwillAmortization] ?? '0')), Dec::norm($final[GroupChart::GoodwillImpairment] ?? '0'));

        $working = Dec::zero();
        $investing = Dec::zero();
        $financing = Dec::zero();

        $codes = array_unique([...array_keys($final), ...array_keys($opening)]);
        sort($codes);

        foreach ($codes as $code) {
            $code = (string) $code;
            $nature = GroupChart::describe($code, $hints[$code]['nature'] ?? AccountNature::Asset);

            if (! $nature['nature']->isBalanceSheet() || $code === GroupChart::Cash) {
                continue;
            }

            $delta = Dec::sub($final[$code] ?? '0', $opening[$code] ?? '0');

            match ($nature['cash_flow_class']) {
                'operating_wc', 'tax' => $working = Dec::sub($working, $delta),
                'investing' => $investing = Dec::sub($investing, $delta),
                'financing' => $financing = Dec::sub($financing, $delta),
                default => null,
            };
        }

        // Charges that are not cash were deducted from the result and sit in the investing accounts as a reduction of their carrying value.
        $investing = Dec::sub($investing, $nonCash);

        $operating = Dec::add(Dec::add($income['net_income'], $nonCash), $working);
        $other = Dec::sub($netChange, Dec::add(Dec::add($operating, $investing), $financing));

        $rows = [
            $this->row('net_income', 'CONS.ROW.CF_NET_INCOME', null, null, 1, 'line', $income['net_income']),
            $this->row('non_cash', 'CONS.ROW.CF_NON_CASH', null, null, 1, 'line', $nonCash),
            $this->row('working_capital', 'CONS.ROW.CF_WORKING_CAPITAL', null, null, 1, 'line', $working),
            $this->row('operating', 'CONS.ROW.CF_OPERATING', null, null, 0, 'subtotal', $operating),
            $this->row('investing', 'CONS.ROW.CF_INVESTING', null, null, 0, 'subtotal', $investing),
            $this->row('financing', 'CONS.ROW.CF_FINANCING', null, null, 0, 'subtotal', $financing),
            $this->row('fx_other', 'CONS.ROW.CF_FX_OTHER', null, null, 0, 'subtotal', $other),
            $this->row('net_change', 'CONS.ROW.CF_NET_CHANGE', null, null, 0, 'total', $netChange),
            $this->row('opening_cash', 'CONS.ROW.CF_OPENING_CASH', null, null, 0, 'line', $openingCash),
            $this->row('closing_cash', 'CONS.ROW.CF_CLOSING_CASH', null, null, 0, 'total', $closingCash),
        ];

        return ['available' => true, 'reason_key' => null, 'rows' => $rows, 'opening_cash' => $openingCash, 'closing_cash' => $closingCash, 'net_change' => $netChange];
    }

    /**
     * @param  array<string, string>  $final
     * @param  array<string, string>  $opening
     * @param  array{statement: array<string, mixed>, net_income: string, nci: string, group: string}  $income
     * @return array<string, mixed>
     */
    private function equityChanges(array $final, array $opening, array $income): array
    {
        $columns = ['share_capital', 'reserves', 'retained', 'cta', 'consolidation_reserve', 'nci'];
        $sources = [
            'share_capital' => [GroupChart::ShareCapital],
            'reserves' => [GroupChart::Reserves, GroupChart::Dividends],
            'retained' => [GroupChart::RetainedEarnings],
            'cta' => [GroupChart::Cta],
            'consolidation_reserve' => [GroupChart::ConsolidationReserve],
            'nci' => [GroupChart::NciEquity],
        ];

        $pick = static function (array $balances, array $codes): string {
            $sum = Dec::zero();

            foreach ($codes as $code) {
                $code = (string) $code;
                $sum = Dec::add($sum, Dec::neg($balances[$code] ?? '0'));
            }

            return $sum;
        };

        $openingRow = [];
        $closingRow = [];

        foreach ($columns as $column) {
            $openingRow[$column] = $pick($opening, $sources[$column]);
            $closingRow[$column] = $pick($final, $sources[$column]);
        }

        // The result of the period is carried by the retained earnings column of the group; the minority share is already part of the minority interests.
        $closingRow['retained'] = Dec::add($closingRow['retained'], $income['group']);

        $resultRow = array_fill_keys($columns, Dec::zero());
        $resultRow['retained'] = $income['group'];
        $resultRow['nci'] = $income['nci'];

        $ctaRow = array_fill_keys($columns, Dec::zero());
        $ctaRow['cta'] = Dec::sub($closingRow['cta'], $openingRow['cta']);

        $otherRow = [];

        foreach ($columns as $column) {
            $otherRow[$column] = Dec::sub(Dec::sub(Dec::sub($closingRow[$column], $openingRow[$column]), $resultRow[$column]), $ctaRow[$column]);
        }

        $make = static fn (string $key, string $label, array $cells): array => [
            'key' => $key,
            'label_key' => $label,
            'cells' => $cells,
            'total' => Dec::sum($cells),
        ];

        return [
            'columns' => array_map(static fn (string $column): array => ['key' => $column, 'label_key' => 'CONS.COL.EQ_'.strtoupper($column)], $columns),
            'rows' => [
                $make('opening', 'CONS.ROW.EQ_OPENING', $openingRow),
                $make('result', 'CONS.ROW.EQ_RESULT', $resultRow),
                $make('cta', 'CONS.ROW.EQ_CTA', $ctaRow),
                $make('other', 'CONS.ROW.EQ_OTHER', $otherRow),
                $make('closing', 'CONS.ROW.EQ_CLOSING', $closingRow),
            ],
        ];
    }

    /**
     * Accounts of a section in code order, zero balances left out.
     *
     * @param  array<string, string>  $final
     * @param  array<string, array{nature: AccountNature, name: string|null}>  $hints
     * @return array<string, string>
     */
    private function accountsOf(array $final, array $hints, Section $section): array
    {
        $accounts = [];

        foreach ($final as $code => $balance) {
            if (Dec::isZero($balance)) {
                continue;
            }

            $nature = $hints[$code]['nature'] ?? $this->defaultNature($code);

            if (GroupChart::describe((string) $code, $nature)['section'] === $section) {
                $accounts[(string) $code] = $balance;
            }
        }

        ksort($accounts);

        return $accounts;
    }

    private function defaultNature(string|int $code): AccountNature
    {
        return GroupChart::definitions()[(string) $code]['nature'] ?? AccountNature::Asset;
    }

    /**
     * @param  array<string, array{nature: AccountNature, name: string|null}>  $hints
     * @return array<string, mixed>
     */
    private function accountRow(string $code, array $hints, int $level, string $amount): array
    {
        $known = GroupChart::isKnown($code);

        return $this->row('account_'.$code, $known ? GroupChart::labelKey($code) : null, $known ? null : ($hints[$code]['name'] ?? $code), $code, $level, 'line', $amount);
    }

    /**
     * @return array<string, mixed>
     */
    private function row(string $key, ?string $labelKey, ?string $label, ?string $accountCode, int $level, string $kind, string $amount): array
    {
        return ['key' => $key, 'label_key' => $labelKey, 'label' => $label, 'account_code' => $accountCode, 'level' => $level, 'kind' => $kind, 'amount' => $amount];
    }
}
