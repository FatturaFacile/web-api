<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use PhpOffice\PhpSpreadsheet\Cell\Coordinate;
use PhpOffice\PhpSpreadsheet\Cell\DataType;
use PhpOffice\PhpSpreadsheet\Spreadsheet;
use PhpOffice\PhpSpreadsheet\Style\Fill;
use PhpOffice\PhpSpreadsheet\Worksheet\Worksheet;
use PhpOffice\PhpSpreadsheet\Writer\Xlsx;
use RuntimeException;

/**
 * Executive bank model (.xlsx): summary and covenant dashboard, assumptions, income statement, balance sheet, cash flow and debt / DSCR
 * schedule. The statements carry live formulas (subtotals, the balance check, the cash flow built from the balance sheet movements, the
 * 6 and 12 month DSCR), so a bank or an auditor can change an input and follow the model. Labels and cell notes come from the seeded dictionary.
 */
final class ExcelModelExporter
{
    private const int FIRST_COLUMN = 3;

    private const string INPUT_FILL = 'FFF2CC';

    private const string HEADER_FILL = 'D9E1F2';

    private const string NUMBER_FORMAT = '#,##0.00;[Red]-#,##0.00';

    private const array STATUS_FILL = ['green' => 'C6EFCE', 'amber' => 'FFEB9C', 'red' => 'FFC7CE'];

    /**
     * Row layouts: key => [kind, annual]. kind v = value (input), f = formula; annual s = sum, l = last month, n = none.
     *
     * @var array<string, array<string, array{0: string, 1: string}>>
     */
    private const array LAYOUT = [
        'income' => [
            'revenue' => ['v', 's'], 'cogs' => ['v', 's'], 'gross_margin' => ['f', 's'], 'personnel_gross' => ['v', 's'], 'personnel_charges' => ['v', 's'],
            'personnel_pension' => ['v', 's'], 'personnel_tfr' => ['v', 's'], 'personnel' => ['f', 's'], 'opex' => ['v', 's'], 'ebitda' => ['f', 's'],
            'depreciation' => ['v', 's'], 'ebit' => ['f', 's'], 'interest_expense' => ['v', 's'], 'interest_income' => ['v', 's'], 'fx_result' => ['v', 's'],
            'ebt' => ['f', 's'], 'taxes' => ['v', 's'], 'net_income' => ['f', 's'],
        ],
        'balance' => [
            'cash' => ['v', 'l'], 'receivables' => ['v', 'l'], 'inventory' => ['v', 'l'], 'vat_credit' => ['v', 'l'], 'fixed_assets_net' => ['v', 'l'],
            'total_assets' => ['f', 'l'], 'overdraft' => ['v', 'l'], 'payables' => ['v', 'l'], 'vat_payable' => ['v', 'l'], 'tax_payable' => ['v', 'l'],
            'provision' => ['v', 'l'], 'term_debt' => ['v', 'l'], 'total_liabilities' => ['f', 'l'], 'share_capital' => ['v', 'l'], 'legal_reserves' => ['v', 'l'],
            'retained_earnings' => ['v', 'l'], 'current_net_income' => ['v', 'l'], 'total_equity' => ['f', 'l'], 'total_liabilities_equity' => ['f', 'l'], 'check' => ['f', 'l'],
        ],
        'cashflow' => [
            'net_income' => ['f', 's'], 'depreciation' => ['f', 's'], 'provision_change' => ['f', 's'], 'interest_addback' => ['f', 's'], 'before_working_capital' => ['f', 's'],
            'delta_receivables' => ['f', 's'], 'delta_inventory' => ['f', 's'], 'delta_payables' => ['f', 's'], 'delta_vat' => ['f', 's'], 'delta_taxes' => ['f', 's'],
            'operating' => ['f', 's'], 'capex' => ['f', 's'], 'investing' => ['f', 's'], 'drawdowns' => ['v', 's'], 'principal_repayments' => ['v', 's'],
            'interest_paid' => ['f', 's'], 'dividends' => ['v', 's'], 'financing' => ['f', 's'], 'net_cash_flow' => ['f', 's'], 'opening_cash' => ['f', 'n'],
            'closing_cash' => ['f', 'l'], 'taxes_paid' => ['v', 's'],
        ],
        'debt' => [
            'principal' => ['v', 's'], 'interest' => ['v', 's'], 'revolver_interest' => ['v', 's'], 'debt_service' => ['f', 's'], 'operating_cash_flow' => ['f', 's'],
            'dscr_6m' => ['f', 'n'], 'dscr_12m' => ['f', 'n'], 'net_financial_position' => ['f', 'l'], 'liquidity' => ['v', 'l'], 'credit_limit' => ['v', 'l'],
        ],
    ];

    private const array BOLD = [
        'income' => ['gross_margin', 'personnel', 'ebitda', 'ebit', 'ebt', 'net_income'],
        'balance' => ['total_assets', 'total_liabilities', 'total_equity', 'total_liabilities_equity', 'check'],
        'cashflow' => ['before_working_capital', 'operating', 'investing', 'financing', 'net_cash_flow', 'closing_cash'],
        'debt' => ['debt_service', 'dscr_6m', 'dscr_12m', 'net_financial_position'],
    ];

    /** @var array<string, array<string, int>> */
    private array $rows = [];

    /**
     * @param  array<string, mixed>  $simulation  result of SimulationService::simulate
     * @param  array<string, mixed>  $comparison  result of SimulationService::compare
     * @param  array<string, mixed>  $plan  plan resource data (headcount, capex, debts, covenants)
     * @return string the binary content of the workbook
     */
    public function build(array $simulation, array $comparison, array $plan, string $locale): string
    {
        $t = static fn (string $key, array $params = []): string => StrategicPlanningTexts::get($key, $locale, $params);
        $spreadsheet = new Spreadsheet;
        $months = $simulation['months'];
        $count = count($months);
        $this->layoutRows();

        $names = [
            'summary' => $this->sheetName($t('sfp.export.sheet.summary')),
            'assumptions' => $this->sheetName($t('sfp.export.sheet.assumptions')),
            'income' => $this->sheetName($t('sfp.export.sheet.income')),
            'balance' => $this->sheetName($t('sfp.export.sheet.balance')),
            'cashflow' => $this->sheetName($t('sfp.export.sheet.cashflow')),
            'debt' => $this->sheetName($t('sfp.export.sheet.debt')),
        ];

        $summary = $spreadsheet->getActiveSheet();
        $summary->setTitle($names['summary']);
        $assumptions = $spreadsheet->createSheet()->setTitle($names['assumptions']);
        $sheets = [];

        foreach (['income', 'balance', 'cashflow', 'debt'] as $key) {
            $sheets[$key] = $spreadsheet->createSheet()->setTitle($names[$key]);
        }

        $this->statementSheets($sheets, $names, $simulation, $months, $count, $t);
        $this->assumptionsSheet($assumptions, $simulation, $plan, $t);
        $this->summarySheet($summary, $names, $simulation, $comparison, $count, $t);

        $path = tempnam(sys_get_temp_dir(), 'sfpxl');

        if ($path === false) {
            throw new RuntimeException('A temporary file for the financial model could not be created.');
        }

        try {
            (new Xlsx($spreadsheet))->save($path);
            $content = file_get_contents($path);
        } finally {
            @unlink($path);
        }

        if ($content === false) {
            throw new RuntimeException('The financial model could not be read back.');
        }

        return $content;
    }

    private function layoutRows(): void
    {
        $this->rows = [];

        foreach (self::LAYOUT as $sheet => $lines) {
            $row = 5;

            foreach (array_keys($lines) as $key) {
                $this->rows[$sheet][$key] = $row++;
            }
        }
    }

    /**
     * @param  array<string, Worksheet>  $sheets
     * @param  array<string, string>  $names
     * @param  array<string, mixed>  $simulation
     * @param  list<array<string, mixed>>  $months
     */
    private function statementSheets(array $sheets, array $names, array $simulation, array $months, int $count, callable $t): void
    {
        $opening = (array) ($simulation['opening'] ?? []);
        $annualStart = self::FIRST_COLUMN + $count + 1;
        $years = (int) ceil($count / 12);

        foreach ($sheets as $sheetKey => $sheet) {
            $sheet->setCellValue('A1', $t('sfp.export.title').' — '.$t('sfp.stmt.'.$sheetKey));
            $sheet->getStyle('A1')->getFont()->setBold(true)->setSize(14);
            $this->text($sheet, 'A2', $this->scenarioLabel($simulation, $t));
            $this->text($sheet, 'A4', $t('sfp.view.line'));
            $this->text($sheet, 'B4', $sheetKey === 'balance' ? $t('sfp.plan.opening') : '');

            foreach ($months as $i => $month) {
                $this->text($sheet, $this->col(self::FIRST_COLUMN + $i).'4', (string) $month['period']);
            }

            for ($y = 0; $y < $years; $y++) {
                $this->text($sheet, $this->col($annualStart + $y).'4', $t('sfp.view.year').' '.($y + 1));
            }

            $header = 'A4:'.$this->col($annualStart + $years - 1).'4';
            $sheet->getStyle($header)->getFont()->setBold(true);
            $sheet->getStyle($header)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB(self::HEADER_FILL);
            $sheet->getColumnDimension('A')->setWidth(52);
            $sheet->getColumnDimension('B')->setWidth(14);
            $sheet->freezePane('C5');

            foreach (self::LAYOUT[$sheetKey] as $key => [$kind, $annual]) {
                $row = $this->rows[$sheetKey][$key];
                $label = $sheetKey === 'debt' && $key === 'operating_cash_flow' ? $t('sfp.line.cashflow.operating') : $t("sfp.line.{$sheetKey}.{$key}");
                $this->text($sheet, "A{$row}", $label);

                if (in_array($key, self::BOLD[$sheetKey], true)) {
                    $sheet->getStyle("A{$row}:".$this->col($annualStart + $years - 1).$row)->getFont()->setBold(true);
                }

                if ($sheetKey === 'balance' && $kind === 'v') {
                    $openingKey = $key === 'current_net_income' ? 'current_result' : $key;
                    $sheet->setCellValue("B{$row}", (float) ($opening[$openingKey] ?? 0));
                    $this->input($sheet, "B{$row}");
                }

                foreach ($months as $i => $month) {
                    $c = $this->col(self::FIRST_COLUMN + $i);
                    $p = $this->col(self::FIRST_COLUMN + $i - 1);
                    $cell = "{$c}{$row}";

                    if ($kind === 'v') {
                        $sheet->setCellValue($cell, (float) ($month[$sheetKey][$key] ?? 0));
                        $this->input($sheet, $cell);

                        continue;
                    }

                    $formula = $this->formula($sheetKey, $key, $c, $p, $i, $names, $count);

                    if ($formula !== null) {
                        $sheet->setCellValueExplicit($cell, $formula, DataType::TYPE_FORMULA);
                    }
                }

                $sheet->getStyle("B{$row}:".$this->col($annualStart + $years - 1).$row)->getNumberFormat()->setFormatCode(in_array($key, ['dscr_6m', 'dscr_12m'], true) ? '0.00' : self::NUMBER_FORMAT);

                for ($y = 0; $y < $years; $y++) {
                    $from = $this->col(self::FIRST_COLUMN + $y * 12);
                    $to = $this->col(min(self::FIRST_COLUMN + $y * 12 + 11, self::FIRST_COLUMN + $count - 1));
                    $cell = $this->col($annualStart + $y).$row;

                    if ($annual === 's') {
                        $sheet->setCellValueExplicit($cell, "=SUM({$from}{$row}:{$to}{$row})", DataType::TYPE_FORMULA);
                    } elseif ($annual === 'l') {
                        $sheet->setCellValueExplicit($cell, "={$to}{$row}", DataType::TYPE_FORMULA);
                    }
                }
            }

            for ($i = 0; $i < $count + $years + 1; $i++) {
                $sheet->getColumnDimension($this->col(self::FIRST_COLUMN + $i))->setWidth(14);
            }
        }

        $this->comment($sheets['income'], 'A'.$this->rows['income']['ebitda'], $t('sfp.export.note.ebitda'));
        $this->comment($sheets['balance'], 'A'.$this->rows['balance']['check'], $t('sfp.export.note.balance_check'));
        $this->comment($sheets['cashflow'], 'A'.$this->rows['cashflow']['operating'], $t('sfp.export.note.ocf'));
        $this->comment($sheets['cashflow'], 'A'.$this->rows['cashflow']['closing_cash'], $t('sfp.export.note.closing_cash'));
        $this->comment($sheets['debt'], 'A'.$this->rows['debt']['debt_service'], $t('sfp.export.note.debt_service'));
        $this->comment($sheets['debt'], 'A'.$this->rows['debt']['dscr_6m'], $t('sfp.assess.dscr_6m.note'));
        $this->comment($sheets['debt'], 'A'.$this->rows['debt']['dscr_12m'], $t('sfp.assess.dscr_12m.note'));
        $this->comment($sheets['debt'], 'A'.$this->rows['debt']['net_financial_position'], $t('sfp.assess.pfn_ebitda.note'));
        $this->comment($sheets['debt'], 'A'.$this->rows['debt']['liquidity'], $t('sfp.assess.min_liquidity.note'));
    }

    /**
     * @param  array<string, string>  $names
     */
    private function formula(string $sheet, string $key, string $c, string $p, int $i, array $names, int $count): ?string
    {
        $r = $this->rows;
        $own = fn (string $k): string => "{$c}{$r[$sheet][$k]}";
        $ref = fn (string $s, string $k, string $col): string => "'{$names[$s]}'!{$col}{$r[$s][$k]}";

        return match ($sheet.'.'.$key) {
            'income.gross_margin' => '='.$own('revenue').'-'.$own('cogs'),
            'income.personnel' => "=SUM({$c}{$r['income']['personnel_gross']}:{$c}{$r['income']['personnel_tfr']})",
            'income.ebitda' => '='.$own('gross_margin').'-'.$own('personnel').'-'.$own('opex'),
            'income.ebit' => '='.$own('ebitda').'-'.$own('depreciation'),
            'income.ebt' => '='.$own('ebit').'+'.$own('fx_result').'-'.$own('interest_expense').'+'.$own('interest_income'),
            'income.net_income' => '='.$own('ebt').'-'.$own('taxes'),
            'balance.total_assets' => "=SUM({$c}{$r['balance']['cash']}:{$c}{$r['balance']['fixed_assets_net']})",
            'balance.total_liabilities' => "=SUM({$c}{$r['balance']['overdraft']}:{$c}{$r['balance']['term_debt']})",
            'balance.total_equity' => "=SUM({$c}{$r['balance']['share_capital']}:{$c}{$r['balance']['current_net_income']})",
            'balance.total_liabilities_equity' => '='.$own('total_liabilities').'+'.$own('total_equity'),
            'balance.check' => '=ROUND('.$own('total_assets').'-'.$own('total_liabilities_equity').',2)',
            'cashflow.net_income' => '='.$ref('income', 'net_income', $c),
            'cashflow.depreciation' => '='.$ref('income', 'depreciation', $c),
            'cashflow.provision_change' => '='.$ref('balance', 'provision', $c).'-'.$ref('balance', 'provision', $p),
            'cashflow.interest_addback' => '='.$ref('income', 'interest_expense', $c).'-'.$ref('income', 'interest_income', $c),
            'cashflow.before_working_capital' => "=SUM({$c}{$r['cashflow']['net_income']}:{$c}{$r['cashflow']['interest_addback']})",
            'cashflow.delta_receivables' => '=-('.$ref('balance', 'receivables', $c).'-'.$ref('balance', 'receivables', $p).')',
            'cashflow.delta_inventory' => '=-('.$ref('balance', 'inventory', $c).'-'.$ref('balance', 'inventory', $p).')',
            'cashflow.delta_payables' => '='.$ref('balance', 'payables', $c).'-'.$ref('balance', 'payables', $p),
            'cashflow.delta_vat' => '=('.$ref('balance', 'vat_payable', $c).'-'.$ref('balance', 'vat_credit', $c).')-('.$ref('balance', 'vat_payable', $p).'-'.$ref('balance', 'vat_credit', $p).')',
            'cashflow.delta_taxes' => '='.$ref('balance', 'tax_payable', $c).'-'.$ref('balance', 'tax_payable', $p),
            'cashflow.operating' => '='.$own('before_working_capital')."+SUM({$c}{$r['cashflow']['delta_receivables']}:{$c}{$r['cashflow']['delta_taxes']})",
            'cashflow.capex' => '=-('.$ref('balance', 'fixed_assets_net', $c).'-'.$ref('balance', 'fixed_assets_net', $p).'+'.$ref('income', 'depreciation', $c).')',
            'cashflow.investing' => '='.$own('capex'),
            'cashflow.interest_paid' => '=-'.$own('interest_addback'),
            'cashflow.financing' => "=SUM({$c}{$r['cashflow']['drawdowns']}:{$c}{$r['cashflow']['dividends']})",
            'cashflow.net_cash_flow' => '='.$own('operating').'+'.$own('investing').'+'.$own('financing'),
            'cashflow.opening_cash' => $i === 0
                ? '='.$ref('balance', 'cash', $p).'-'.$ref('balance', 'overdraft', $p)
                : '='.$p.$r['cashflow']['closing_cash'],
            'cashflow.closing_cash' => '='.$own('opening_cash').'+'.$own('net_cash_flow'),
            'debt.debt_service' => '='.$own('principal').'+'.$own('interest'),
            'debt.operating_cash_flow' => '='.$ref('cashflow', 'operating', $c),
            'debt.dscr_6m' => $this->dscrFormula($c, $i, $count, 6),
            'debt.dscr_12m' => $this->dscrFormula($c, $i, $count, 12),
            'debt.net_financial_position' => '='.$ref('balance', 'term_debt', $c).'+'.$ref('balance', 'overdraft', $c).'-'.$ref('balance', 'cash', $c),
            default => null,
        };
    }

    private function dscrFormula(string $c, int $i, int $count, int $window): ?string
    {
        if ($i + $window > $count) {
            return null;
        }

        $end = $this->col(self::FIRST_COLUMN + $i + $window - 1);
        $service = $this->rows['debt']['debt_service'];
        $ocf = $this->rows['debt']['operating_cash_flow'];

        return "=IF(SUM({$c}{$service}:{$end}{$service})>0,SUM({$c}{$ocf}:{$end}{$ocf})/SUM({$c}{$service}:{$end}{$service}),\"\")";
    }

    /**
     * @param  array<string, mixed>  $simulation
     * @param  array<string, mixed>  $plan
     */
    private function assumptionsSheet(Worksheet $sheet, array $simulation, array $plan, callable $t): void
    {
        $sheet->setCellValue('A1', $t('sfp.export.title').' — '.$t('sfp.export.sheet.assumptions'));
        $sheet->getStyle('A1')->getFont()->setBold(true)->setSize(14);
        $this->text($sheet, 'A2', $this->scenarioLabel($simulation, $t));
        $sheet->getColumnDimension('A')->setWidth(60);

        foreach (['B', 'C', 'D', 'E', 'F', 'G', 'H', 'I'] as $column) {
            $sheet->getColumnDimension($column)->setWidth(18);
        }

        $row = 4;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.drivers.title'), $t('sfp.covenant.threshold'), '']);

        foreach ((array) $simulation['drivers']['values'] as $key => $value) {
            $this->text($sheet, "A{$row}", $t("sfp.driver.{$key}"));
            $sheet->setCellValue("B{$row}", (float) $value);
            $this->input($sheet, "B{$row}");
            $row++;
        }

        $row += 1;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.plan.opening'), '']);

        foreach ((array) $simulation['opening'] as $key => $value) {
            $this->text($sheet, "A{$row}", $t("sfp.opening_field.{$key}"));
            $sheet->setCellValue("B{$row}", (float) $value);
            $this->input($sheet, "B{$row}");
            $row++;
        }

        $row += 1;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.hr.title'), $t('sfp.hr.headcount'), $t('sfp.hr.gross_salary'), $t('sfp.hr.start_month'), $t('sfp.hr.end_month')]);

        foreach ((array) ($plan['headcount'] ?? []) as $line) {
            $this->text($sheet, "A{$row}", (string) $line['role']);
            $this->numbers($sheet, $row, [(float) $line['headcount'], (float) $line['gross_annual_salary'], (float) $line['start_month'], $line['end_month'] === null ? null : (float) $line['end_month']]);
            $row++;
        }

        $row += 1;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.capex.title'), $t('sfp.capex.amount'), $t('sfp.capex.month'), $t('sfp.capex.life'), $t('sfp.capex.dep_start')]);

        foreach ((array) ($plan['capex'] ?? []) as $item) {
            $this->text($sheet, "A{$row}", (string) $item['category']);
            $this->numbers($sheet, $row, [(float) $item['amount'], (float) $item['month'], (float) $item['useful_life_months'], (float) $item['depreciation_start_month']]);
            $row++;
        }

        $row += 1;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.debt.title'), $t('sfp.debt.principal'), $t('sfp.debt.start_month'), $t('sfp.debt.duration'), $t('sfp.debt.amortization'), $t('sfp.debt.benchmark'), $t('sfp.debt.fixed_rate'), $t('sfp.debt.spread')]);

        foreach ((array) ($plan['debts'] ?? []) as $debt) {
            $this->text($sheet, "A{$row}", (string) $debt['name']);
            $this->numbers($sheet, $row, [(float) $debt['principal'], (float) $debt['start_month'], (float) $debt['duration_months']]);
            $this->text($sheet, "E{$row}", $t('sfp.amortization.'.$debt['amortization']));
            $this->text($sheet, "F{$row}", $t('sfp.benchmark.'.$debt['benchmark']));
            $this->numbers($sheet, $row, [null, null, null, null, null, (float) $debt['fixed_rate_pct'], (float) $debt['spread_bps']]);
            $row++;
        }

        $row += 1;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.covenant.title'), $t('sfp.covenant.comparator'), $t('sfp.covenant.threshold'), $t('sfp.covenant.margin')]);

        foreach ((array) ($plan['covenants'] ?? []) as $covenant) {
            $this->text($sheet, "A{$row}", $t('sfp.assess.'.$covenant['code'].'.title'));
            $this->text($sheet, "B{$row}", $t('sfp.comparator.'.$covenant['comparator']));
            $this->numbers($sheet, $row, [null, (float) $covenant['threshold'], (float) $covenant['warning_margin']]);
            $row++;
        }
    }

    /**
     * @param  array<string, string>  $names
     * @param  array<string, mixed>  $simulation
     * @param  array<string, mixed>  $comparison
     */
    private function summarySheet(Worksheet $sheet, array $names, array $simulation, array $comparison, int $count, callable $t): void
    {
        $plan = $simulation['plan'];
        $sheet->setCellValue('A1', $t('sfp.export.title'));
        $sheet->getStyle('A1')->getFont()->setBold(true)->setSize(16);
        $sheet->getColumnDimension('A')->setWidth(58);

        foreach (['B', 'C', 'D', 'E', 'F', 'G'] as $column) {
            $sheet->getColumnDimension($column)->setWidth(22);
        }

        $info = [
            [$t('sfp.export.plan'), (string) $plan['name']],
            [$t('sfp.export.scenario'), $this->scenarioLabel($simulation, $t)],
            [$t('sfp.export.jurisdiction'), $t('sfp.jurisdiction.'.$plan['jurisdiction'])],
            [$t('sfp.export.currency'), (string) $plan['currency']],
            [$t('sfp.export.horizon'), (string) $plan['horizon_months']],
            [$t('sfp.export.generated_on'), now()->toDateString()],
        ];
        $row = 3;

        foreach ($info as [$label, $value]) {
            $this->text($sheet, "A{$row}", $label);
            $this->text($sheet, "B{$row}", $value);
            $sheet->getStyle("A{$row}")->getFont()->setBold(true);
            $row++;
        }

        $lastCol = $this->col(self::FIRST_COLUMN + $count - 1);
        $first = $this->col(self::FIRST_COLUMN);
        $live = [
            'ending_cash' => "='{$names['cashflow']}'!{$lastCol}{$this->rows['cashflow']['closing_cash']}",
            'total_revenue' => "=SUM('{$names['income']}'!{$first}{$this->rows['income']['revenue']}:{$lastCol}{$this->rows['income']['revenue']})",
            'total_ebitda' => "=SUM('{$names['income']}'!{$first}{$this->rows['income']['ebitda']}:{$lastCol}{$this->rows['income']['ebitda']})",
            'total_net_income' => "=SUM('{$names['income']}'!{$first}{$this->rows['income']['net_income']}:{$lastCol}{$this->rows['income']['net_income']})",
            'min_dscr_6m' => "=MIN('{$names['debt']}'!{$first}{$this->rows['debt']['dscr_6m']}:{$lastCol}{$this->rows['debt']['dscr_6m']})",
            'min_dscr_12m' => "=MIN('{$names['debt']}'!{$first}{$this->rows['debt']['dscr_12m']}:{$lastCol}{$this->rows['debt']['dscr_12m']})",
        ];

        $row++;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.kpi.title'), '']);

        foreach ((array) $simulation['kpis'] as $key => $value) {
            $this->text($sheet, "A{$row}", $t("sfp.kpi.{$key}"));

            if (isset($live[$key])) {
                $sheet->setCellValueExplicit("B{$row}", $live[$key], DataType::TYPE_FORMULA);
            } elseif ($value !== null) {
                $sheet->setCellValue("B{$row}", (float) $value);
            }

            $sheet->getStyle("B{$row}")->getNumberFormat()->setFormatCode(self::NUMBER_FORMAT);
            $row++;
        }

        $row++;
        $row = $this->tableHeader($sheet, $row, [$t('sfp.export.check'), $t('sfp.export.status'), $t('sfp.export.threshold'), $t('sfp.export.worst_value'), $t('sfp.export.first_breach')]);

        foreach ((array) $simulation['assessments'] as $assessment) {
            $this->text($sheet, "A{$row}", $t('sfp.assess.'.$assessment['code'].'.title'));
            $this->text($sheet, "B{$row}", $t('sfp.msg.status.'.$assessment['status']));
            $sheet->getStyle("B{$row}")->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB(self::STATUS_FILL[$assessment['status']]);
            $sheet->setCellValue("C{$row}", (float) $assessment['threshold']);

            if ($assessment['worst_value'] !== null) {
                $sheet->setCellValue("D{$row}", (float) $assessment['worst_value']);
            }

            $this->text($sheet, "E{$row}", (string) ($assessment['first_breach_period'] ?? ''));
            $note = $t('sfp.assess.'.$assessment['code'].'.note')."\n".$t('sfp.assess.'.$assessment['code'].'.legal');
            $this->comment($sheet, "A{$row}", $note);
            $row++;
        }

        $row++;
        $columns = (array) ($comparison['scenarios'] ?? []);
        $headers = [$t('sfp.scenario.compare_all')];

        foreach ($columns as $scenario) {
            $headers[] = $this->scenarioName($scenario['scenario'], $t);
        }

        $row = $this->tableHeader($sheet, $row, $headers);

        foreach (['ending_cash', 'min_liquidity', 'min_dscr_12m', 'total_ebitda', 'total_net_income', 'ending_equity'] as $kpi) {
            $this->text($sheet, "A{$row}", $t("sfp.kpi.{$kpi}"));

            foreach ($columns as $i => $scenario) {
                $value = $scenario['kpis'][$kpi] ?? null;

                if ($value !== null) {
                    $sheet->setCellValue($this->col(2 + $i)."{$row}", (float) $value);
                }
            }

            $row++;
        }

        $this->text($sheet, "A{$row}", $t('sfp.msg.overall'));

        foreach ($columns as $i => $scenario) {
            $cell = $this->col(2 + $i)."{$row}";
            $this->text($sheet, $cell, $t('sfp.msg.status.'.$scenario['overall']));
            $sheet->getStyle($cell)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB(self::STATUS_FILL[$scenario['overall']]);
        }

        $row += 2;
        $this->text($sheet, "A{$row}", $t('sfp.msg.disclaimer'));
        $sheet->getStyle("A{$row}")->getAlignment()->setWrapText(true);
        $sheet->mergeCells("A{$row}:F{$row}");
        $sheet->getRowDimension($row)->setRowHeight(60);
    }

    /**
     * @param  list<string>  $labels
     */
    private function tableHeader(Worksheet $sheet, int $row, array $labels): int
    {
        foreach ($labels as $i => $label) {
            $this->text($sheet, $this->col(1 + $i).$row, $label);
        }

        $range = 'A'.$row.':'.$this->col(max(1, count($labels))).$row;
        $sheet->getStyle($range)->getFont()->setBold(true);
        $sheet->getStyle($range)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB(self::HEADER_FILL);

        return $row + 1;
    }

    /**
     * Writes numbers from column B on; a null leaves its cell empty.
     *
     * @param  list<float|null>  $values
     */
    private function numbers(Worksheet $sheet, int $row, array $values): void
    {
        foreach ($values as $i => $value) {
            if ($value !== null) {
                $sheet->setCellValue($this->col(2 + $i)."{$row}", $value);
                $this->input($sheet, $this->col(2 + $i)."{$row}");
            }
        }
    }

    private function input(Worksheet $sheet, string $cell): void
    {
        $sheet->getStyle($cell)->getFill()->setFillType(Fill::FILL_SOLID)->getStartColor()->setRGB(self::INPUT_FILL);
        $sheet->getStyle($cell)->getFont()->getColor()->setRGB('1F3A93');
    }

    /** Text is always written as a string cell, so user supplied names are never read as formulas. */
    private function text(Worksheet $sheet, string $cell, string $value): void
    {
        $sheet->setCellValueExplicit($cell, $value, DataType::TYPE_STRING);
    }

    private function comment(Worksheet $sheet, string $cell, string $text): void
    {
        $comment = $sheet->getComment($cell);
        $comment->setAuthor('FatturaFacile');
        $comment->getText()->createTextRun($text);
        $comment->setWidth('320pt');
        $comment->setHeight('120pt');
    }

    private function col(int $index): string
    {
        return Coordinate::stringFromColumnIndex($index);
    }

    private function sheetName(string $name): string
    {
        return mb_substr(str_replace(['[', ']', ':', '*', '?', '/', '\\', "'"], ' ', $name), 0, 31);
    }

    /**
     * @param  array<string, mixed>  $simulation
     */
    private function scenarioLabel(array $simulation, callable $t): string
    {
        return $t('sfp.export.plan').': '.$simulation['plan']['name'].' — '.$this->scenarioName($simulation['scenario'], $t);
    }

    /**
     * @param  array<string, mixed>  $scenario
     */
    private function scenarioName(array $scenario, callable $t): string
    {
        return $scenario['kind'] === 'custom' ? (string) ($scenario['name'] ?? $t('sfp.scenario.custom')) : $t('sfp.scenario.'.$scenario['kind']);
    }
}
