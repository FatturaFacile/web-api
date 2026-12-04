<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Barryvdh\DomPDF\Facade\Pdf;
use Carbon\CarbonImmutable;
use Modules\Sustainability\Support\EsgTexts;
use Modules\Sustainability\Support\GhgCategory;

/**
 * Renders the structured executive and audit report of a disclosure package: the cover, the emission summary with Scope 2
 * dual reporting, the GHG category table, the disclosures of the selected standard, the social and governance metrics, the
 * audit appendix (factor sources, verification coverage) and the signature block.
 */
final class EsgPdfRenderer
{
    /**
     * @param  array<string, mixed>  $payload  see EsgDisclosureDataBuilder::build()
     * @return string the binary PDF
     */
    public function pdf(array $payload, string $locale, CarbonImmutable $generatedAt): string
    {
        return Pdf::loadHTML($this->html($payload, $locale, $generatedAt))->setPaper('a4', 'portrait')->output();
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    public function html(array $payload, string $locale, CarbonImmutable $generatedAt): string
    {
        $t = static fn (string $key, array $params = []): string => e(EsgTexts::get($key, $locale, $params));
        $period = $payload['period'];
        $footprint = $payload['footprint'];
        $totals = $footprint['totals'];
        $standard = (string) $payload['standard'];

        $html = '<html><head><meta charset="utf-8"><style>'.$this->css().'</style></head><body>';
        $html .= '<h1>'.$t('esgApi.report.title.'.$standard).'</h1>';
        $html .= '<p class="sub">'.$t('esgApi.report.subtitle', ['year' => $period['year'] ?? substr((string) $period['starts_on'], 0, 4)]).'</p>';
        $html .= '<table class="kv">'
            .'<tr><th>'.$t('esgApi.report.company').'</th><td>'.e((string) $payload['company']).'</td></tr>'
            .'<tr><th>'.$t('esgApi.report.period').'</th><td>'.e((string) $period['name']).' ('.e((string) $period['starts_on']).' – '.e((string) $period['ends_on']).')</td></tr>'
            .'<tr><th>'.$t('esgApi.report.status').'</th><td>'.$t('esgApi.status.'.$period['status']).'</td></tr>'
            .'<tr><th>'.$t('esgApi.report.currency').'</th><td>'.e((string) $period['currency']).'</td></tr>'
            .'<tr><th>'.$t('esgApi.report.generated_at').'</th><td>'.e($generatedAt->format('Y-m-d H:i')).'</td></tr>'
            .'</table>';

        $html .= '<h2>'.$t('esgApi.report.section.summary').'</h2><table><thead><tr><th>'.$t('esgApi.report.col.scope').'</th><th class="n">'.$t('esgApi.report.col.tco2e').'</th></tr></thead><tbody>'
            .'<tr><td>'.$t('esgApi.scope.Scope1_Direct').'</td><td class="n">'.$this->number($totals['scope_1_tco2e']).'</td></tr>'
            .'<tr><td>'.$t('esgApi.scope.Scope2_IndirectEnergy').' – '.$t('esgApi.report.location_based').'</td><td class="n">'.$this->number($totals['scope_2_location_tco2e']).'</td></tr>'
            .'<tr><td>'.$t('esgApi.scope.Scope2_IndirectEnergy').' – '.$t('esgApi.report.market_based').'</td><td class="n">'.$this->number($totals['scope_2_market_tco2e']).'</td></tr>'
            .'<tr><td>'.$t('esgApi.scope.Scope3_ValueChain').'</td><td class="n">'.$this->number($totals['scope_3_tco2e']).'</td></tr>'
            .'<tr class="total"><td>'.$t('esgApi.report.total').'</td><td class="n">'.$this->number($totals['total_tco2e']).'</td></tr>'
            .'</tbody></table><p class="note">'.$t('esgApi.report.scope2_note').'</p>';

        $html .= '<h2>'.$t('esgApi.report.section.categories').'</h2><table><thead><tr><th>'.$t('esgApi.report.col.scope').'</th><th>'.$t('esgApi.report.col.category').'</th><th class="n">'.$t('esgApi.report.col.tco2e').'</th><th class="n">'.$t('esgApi.report.col.share').'</th><th class="n">'.$t('esgApi.report.col.records').'</th></tr></thead><tbody>';
        foreach ($footprint['categories'] as $row) {
            $html .= '<tr><td>'.$t('esgApi.scope.'.GhgCategory::scopeCodeOf((int) $row['scope'])).'</td><td>'.$t('esgApi.ghg.'.$row['ghg_category']).'</td><td class="n">'.$this->number($row['tco2e']).'</td><td class="n">'.$this->number($row['share_percent']).' %</td><td class="n">'.(int) $row['records'].'</td></tr>';
        }
        $html .= '</tbody></table>';

        $html .= '<h2>'.$t('esgApi.report.section.disclosures').'</h2><p class="note">'.$t('esgApi.report.coverage_note').'</p>';
        foreach (EsgDisclosureDataBuilder::sectionsOf($payload) as $section) {
            $html .= '<h3>'.e($section['code']).' – '.$t($section['title']).'</h3><table><thead><tr><th>'.$t('esgApi.report.col.metric').'</th><th class="n">'.$t('esgApi.report.col.value').'</th><th>'.$t('esgApi.report.col.unit').'</th></tr></thead><tbody>';
            foreach ($section['rows'] as $row) {
                $html .= '<tr><td>'.$t('esgApi.metric.'.$row['metric']).'</td><td class="n">'.$this->metricValue($row['metric'], $row['value'], $locale).'</td><td>'.$t('esgApi.unit.'.$row['unit']).'</td></tr>';
            }
            $html .= '</tbody></table>';
        }

        $html .= '<h2>'.$t('esgApi.report.section.audit').'</h2><p class="note">'.$t('esgApi.report.audit_intro', ['verified' => $footprint['verification']['verified_records'], 'records' => $footprint['verification']['records']]).'</p>'
            .'<table><thead><tr><th>'.$t('esgApi.report.col.factor').'</th><th class="n">'.$t('esgApi.report.col.version').'</th><th>'.$t('esgApi.report.col.source').'</th><th class="n">'.$t('esgApi.report.col.records').'</th></tr></thead><tbody>';
        foreach ($payload['factor_sources'] as $source) {
            $html .= '<tr><td>'.e($source['factor_code']).'</td><td class="n">'.(int) $source['factor_version'].'</td><td>'.e($source['factor_source']).'</td><td class="n">'.(int) $source['records'].'</td></tr>';
        }
        $html .= '</tbody></table><p class="note">'.$t('esgApi.report.checksum_note').'</p>';

        $html .= '<table class="sign"><tr><td>'.$t('esgApi.report.signature.preparer').'<div class="line"></div></td><td>'.$t('esgApi.report.signature.approver').'<div class="line"></div></td></tr></table>';

        return $html.'</body></html>';
    }

    private function metricValue(string $metric, string|int|null $value, string $locale): string
    {
        if ($value === null) {
            return e(EsgTexts::get('esgApi.report.not_available', $locale));
        }

        if ($metric === 'whistleblowing_status') {
            return e(EsgTexts::get('esgApi.sg.whistleblowing.'.$value, $locale));
        }

        return is_numeric($value) ? $this->number((string) $value) : e((string) $value);
    }

    private function number(string $value): string
    {
        $decimals = str_contains($value, '.') ? min(3, strlen(substr($value, (int) strrpos($value, '.') + 1))) : 0;

        return number_format((float) $value, $decimals, '.', "'");
    }

    private function css(): string
    {
        return 'body{font-family:DejaVu Sans,sans-serif;font-size:10px;color:#1f2933}h1{font-size:20px;margin:0 0 4px}h2{font-size:14px;margin:18px 0 6px;border-bottom:1px solid #1f6f50}h3{font-size:11px;margin:10px 0 4px}'
            .'.sub{color:#52606d;margin:0 0 12px}table{width:100%;border-collapse:collapse;margin-bottom:6px}th,td{border:1px solid #cbd2d9;padding:3px 5px;text-align:left}th{background:#e4f1ea}'
            .'.n{text-align:right}.total td{font-weight:bold;background:#f5f7fa}.kv th{width:25%}.note{color:#52606d;font-size:9px}.sign td{border:0;padding-top:36px;width:50%}.line{border-top:1px solid #1f2933;margin-top:28px}';
    }
}
