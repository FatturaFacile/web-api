<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use Barryvdh\DomPDF\Facade\Pdf;

/**
 * Board pack (.pdf): cover summary, statutory compliance scorecard (Art. 2086 c.c. / CCII or Art. 716a, 725, 725a, 725b CO) with the
 * remediation guidance, scenario comparison, annual three statement summaries, the covenant traffic light matrix and the governance
 * notes. Every text is a seeded dictionary key rendered in the requested locale.
 */
final class BoardPackPdfExporter
{
    private const array COLORS = ['green' => '#c6efce', 'amber' => '#ffeb9c', 'red' => '#ffc7cd'];

    private const array KPI_ROWS = ['ending_cash', 'min_liquidity', 'peak_overdraft', 'total_revenue', 'total_ebitda', 'total_net_income', 'ending_equity', 'min_dscr_6m', 'min_dscr_12m', 'max_pfn_ebitda'];

    private const array INCOME_ROWS = ['revenue', 'gross_margin', 'personnel', 'ebitda', 'depreciation', 'ebit', 'net_income'];

    private const array BALANCE_ROWS = ['cash', 'receivables', 'inventory', 'fixed_assets_net', 'total_assets', 'overdraft', 'term_debt', 'total_liabilities', 'total_equity'];

    private const array CASHFLOW_ROWS = ['operating', 'investing', 'financing', 'net_cash_flow', 'closing_cash'];

    /**
     * @param  array<string, mixed>  $simulation
     * @param  array<string, mixed>  $comparison
     * @return string the binary content of the PDF
     */
    public function build(array $simulation, array $comparison, string $locale): string
    {
        $t = static fn (string $key, array $params = []): string => StrategicPlanningTexts::get($key, $locale, $params);
        $plan = $simulation['plan'];

        $html = '<html><head><meta charset="utf-8"><style>'
            .'body{font-family:DejaVu Sans,sans-serif;font-size:9px;color:#1f2933}h1{font-size:20px;margin:0 0 4px}h2{font-size:13px;margin:16px 0 6px;border-bottom:1px solid #9aa5b1;padding-bottom:2px}'
            .'table{border-collapse:collapse;width:100%;margin-bottom:8px}th,td{border:1px solid #cbd2d9;padding:3px 5px;text-align:left}th{background:#e4e7eb}td.n{text-align:right}'
            .'.chip{padding:1px 6px;border-radius:3px;font-weight:bold}.note{color:#52606d;font-size:8px}.break{page-break-before:always}'
            .'</style></head><body>';

        $html .= '<h1>'.$this->e($t('sfp.export.board_pack')).'</h1>';
        $html .= '<table><tr><th>'.$this->e($t('sfp.export.plan')).'</th><td>'.$this->e((string) $plan['name']).'</td><th>'.$this->e($t('sfp.export.scenario')).'</th><td>'.$this->e($this->scenarioName($simulation['scenario'], $t)).'</td></tr>'
            .'<tr><th>'.$this->e($t('sfp.export.jurisdiction')).'</th><td>'.$this->e($t('sfp.jurisdiction.'.$plan['jurisdiction'])).'</td><th>'.$this->e($t('sfp.export.currency')).'</th><td>'.$this->e((string) $plan['currency']).'</td></tr>'
            .'<tr><th>'.$this->e($t('sfp.export.horizon')).'</th><td>'.$this->e((string) $plan['horizon_months']).'</td><th>'.$this->e($t('sfp.export.generated_on')).'</th><td>'.$this->e(now()->toDateString()).'</td></tr></table>';

        $html .= '<h2>'.$this->e($t('sfp.msg.overall')).': '.$this->chip($simulation['overall'], $t).'</h2>';
        $html .= '<h2>'.$this->e($t('sfp.kpi.title')).'</h2><table>';

        foreach (self::KPI_ROWS as $kpi) {
            $html .= '<tr><td>'.$this->e($t("sfp.kpi.{$kpi}")).'</td><td class="n">'.$this->number($simulation['kpis'][$kpi] ?? null).'</td></tr>';
        }

        $html .= '</table>';
        $html .= $this->scorecard($simulation, $t);
        $html .= '<div class="break"></div><h2>'.$this->e($t('sfp.export.scenario_comparison')).'</h2>'.$this->comparison($comparison, $t);
        $html .= '<h2>'.$this->e($t('sfp.export.annual_summary')).'</h2>'.$this->annual($simulation, $t);
        $html .= '<div class="break"></div><h2>'.$this->e($t('sfp.export.covenant_matrix')).'</h2>'.$this->matrix($comparison, $t);
        $html .= '<h2>'.$this->e($t('sfp.msg.legal_basis')).'</h2>'.$this->legalNotes($simulation, $t);
        $html .= '<p class="note">'.$this->e($t('sfp.msg.disclaimer')).'</p></body></html>';

        return Pdf::loadHTML($html)->setPaper('a4', 'landscape')->output();
    }

    /**
     * @param  array<string, mixed>  $simulation
     */
    private function scorecard(array $simulation, callable $t): string
    {
        $governance = $simulation['governance'];
        $html = '<h2>'.$this->e($t('sfp.msg.governance.'.$governance['code'])).' '.$this->chip($governance['status'], $t).'</h2>';
        $html .= '<table><tr><th>'.$this->e($t('sfp.export.check')).'</th><th>'.$this->e($t('sfp.export.status')).'</th><th>'.$this->e($t('sfp.export.worst_value')).'</th><th>'.$this->e($t('sfp.export.first_breach')).'</th><th>'.$this->e($t('sfp.msg.remediation')).'</th></tr>';

        foreach ($simulation['assessments'] as $assessment) {
            if ($assessment['group'] !== 'governance') {
                continue;
            }

            $code = $assessment['code'];
            $remedy = $assessment['status'] === 'green' ? '' : $t("sfp.assess.{$code}.remedy_{$assessment['status']}");
            $html .= '<tr><td>'.$this->e($t("sfp.assess.{$code}.title")).'</td><td>'.$this->chip($assessment['status'], $t).'</td><td class="n">'.$this->number($assessment['worst_value']).'</td>'
                .'<td>'.$this->e((string) ($assessment['first_breach_period'] ?? $assessment['first_warning_period'] ?? '')).'</td><td>'.$this->e($remedy).'</td></tr>';
        }

        return $html.'</table>';
    }

    /**
     * @param  array<string, mixed>  $comparison
     */
    private function comparison(array $comparison, callable $t): string
    {
        $scenarios = (array) $comparison['scenarios'];
        $html = '<table><tr><th></th>';

        foreach ($scenarios as $scenario) {
            $html .= '<th>'.$this->e($this->scenarioName($scenario['scenario'], $t)).'</th>';
        }

        $html .= '</tr>';

        foreach (['ending_cash', 'min_liquidity', 'min_dscr_12m', 'total_revenue', 'total_ebitda', 'total_net_income', 'ending_equity'] as $kpi) {
            $html .= '<tr><td>'.$this->e($t("sfp.kpi.{$kpi}")).'</td>';

            foreach ($scenarios as $scenario) {
                $html .= '<td class="n">'.$this->number($scenario['kpis'][$kpi] ?? null).'</td>';
            }

            $html .= '</tr>';
        }

        $html .= '<tr><td><b>'.$this->e($t('sfp.msg.overall')).'</b></td>';

        foreach ($scenarios as $scenario) {
            $html .= '<td>'.$this->chip($scenario['overall'], $t).'</td>';
        }

        return $html.'</tr></table>';
    }

    /**
     * @param  array<string, mixed>  $simulation
     */
    private function annual(array $simulation, callable $t): string
    {
        $years = (array) $simulation['annual'];
        $html = '<table><tr><th>'.$this->e($t('sfp.view.line')).'</th>';

        foreach ($years as $year) {
            $html .= '<th>'.$this->e((string) $year['label']).'</th>';
        }

        $html .= '</tr>';

        foreach ([['income', self::INCOME_ROWS], ['balance', self::BALANCE_ROWS], ['cashflow', self::CASHFLOW_ROWS]] as [$section, $rows]) {
            $html .= '<tr><th colspan="'.(count($years) + 1).'">'.$this->e($t('sfp.stmt.'.$section)).'</th></tr>';

            foreach ($rows as $row) {
                $html .= '<tr><td>'.$this->e($t("sfp.line.{$section}.{$row}")).'</td>';

                foreach ($years as $year) {
                    $html .= '<td class="n">'.$this->number($year[$section][$row] ?? null).'</td>';
                }

                $html .= '</tr>';
            }
        }

        return $html.'</table>';
    }

    /**
     * @param  array<string, mixed>  $comparison
     */
    private function matrix(array $comparison, callable $t): string
    {
        $scenarios = (array) $comparison['scenarios'];

        if ($scenarios === []) {
            return '';
        }

        $html = '<table><tr><th>'.$this->e($t('sfp.export.check')).'</th>';

        foreach ($scenarios as $scenario) {
            $html .= '<th>'.$this->e($this->scenarioName($scenario['scenario'], $t)).'</th>';
        }

        $html .= '</tr>';

        foreach ($scenarios[0]['assessments'] as $index => $assessment) {
            $html .= '<tr><td>'.$this->e($t('sfp.assess.'.$assessment['code'].'.title')).'</td>';

            foreach ($scenarios as $scenario) {
                $cell = $scenario['assessments'][$index] ?? null;
                $html .= '<td>'.($cell === null ? '' : $this->chip($cell['status'], $t).($cell['first_breach_month'] !== null ? ' M'.$cell['first_breach_month'] : '')).'</td>';
            }

            $html .= '</tr>';
        }

        return $html.'</table>';
    }

    /**
     * @param  array<string, mixed>  $simulation
     */
    private function legalNotes(array $simulation, callable $t): string
    {
        $html = '<table>';

        foreach ($simulation['assessments'] as $assessment) {
            $code = $assessment['code'];
            $html .= '<tr><td>'.$this->e($t("sfp.assess.{$code}.title")).'</td><td>'.$this->e($t("sfp.assess.{$code}.legal")).'</td><td class="note">'.$this->e($t("sfp.assess.{$code}.note")).'</td></tr>';
        }

        return $html.'</table>';
    }

    private function chip(string $status, callable $t): string
    {
        return '<span class="chip" style="background:'.self::COLORS[$status].'">'.$this->e($t('sfp.msg.status.'.$status)).'</span>';
    }

    private function number(float|int|null $value): string
    {
        return $value === null ? '—' : number_format((float) $value, 2, '.', "'");
    }

    private function e(string $text): string
    {
        return htmlspecialchars($text, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
    }

    /**
     * @param  array<string, mixed>  $scenario
     */
    private function scenarioName(array $scenario, callable $t): string
    {
        return $scenario['kind'] === 'custom' ? (string) ($scenario['name'] ?? $t('sfp.scenario.custom')) : $t('sfp.scenario.'.$scenario['kind']);
    }
}
