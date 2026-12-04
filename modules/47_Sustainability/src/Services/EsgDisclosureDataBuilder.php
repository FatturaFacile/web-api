<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use App\Models\Tenant;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgReductionTarget;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Models\EsgSocialGovernanceSnapshot;
use Modules\Sustainability\Support\Decimal;
use Modules\Sustainability\Support\DisclosureCatalog;

/**
 * Collects the figures a disclosure report is rendered from: the carbon footprint, the latest social and governance
 * snapshot, the reduction targets and the factor sources behind the emissions. The result is a plain array (the payload
 * snapshot stored with every generated report), so a filing can be reproduced and verified later.
 */
final readonly class EsgDisclosureDataBuilder
{
    public function __construct(private CarbonFootprintService $footprint) {}

    /**
     * @return array<string, mixed>
     */
    public function build(EsgReportingPeriod $period, string $standard): array
    {
        $footprint = $this->footprint->report($period);
        $social = EsgSocialGovernanceSnapshot::query()
            ->where('tenant_id', $period->tenant_id)
            ->where('reporting_period_id', $period->id)
            ->orderByDesc('snapshot_date')
            ->orderByDesc('created_at')
            ->first();
        $tenant = Tenant::query()->find($period->tenant_id);

        return [
            'standard' => $standard,
            'company' => $tenant === null ? '' : (string) ($tenant->legal_name ?: $tenant->name),
            'period' => $footprint['period'],
            'footprint' => $footprint,
            'social' => $social === null ? null : $this->socialOf($social),
            'targets' => $this->targets($period),
            'factor_sources' => $this->factorSources($period),
            'metrics' => $this->metrics($footprint, $social, $period),
        ];
    }

    /**
     * The value of every metric of the catalog; null when the ERP holds no data for it.
     *
     * @param  array<string, mixed>  $footprint
     * @return array<string, string|int|null>
     */
    private function metrics(array $footprint, ?EsgSocialGovernanceSnapshot $social, EsgReportingPeriod $period): array
    {
        $totals = $footprint['totals'];
        $hasEmissions = $footprint['verification']['records'] > 0;
        $emission = static fn (string $value): ?string => $hasEmissions ? $value : null;
        $headcount = $social?->headcount ?? 0;
        $share = static fn (int $count): ?string => $headcount > 0 ? Decimal::round(Decimal::div(Decimal::mul((string) $count, '100'), (string) $headcount), 2) : null;

        $targets = $this->targets($period);

        return [
            'scope1_tco2e' => $emission($totals['scope_1_tco2e']),
            'scope2_location_tco2e' => $emission($totals['scope_2_location_tco2e']),
            'scope2_market_tco2e' => $emission($totals['scope_2_market_tco2e']),
            'scope3_tco2e' => $emission($totals['scope_3_tco2e']),
            'total_tco2e' => $emission($totals['total_tco2e']),
            'intensity_per_million_revenue' => $footprint['intensity']['tco2e_per_million_revenue'],
            'intensity_per_fte' => $footprint['intensity']['tco2e_per_fte'],
            'verified_share_percent' => $hasEmissions ? $footprint['verification']['verified_share_percent'] : null,
            'estimated_share_percent' => $hasEmissions ? $footprint['data_quality']['estimated_share_percent'] : null,
            'reduction_targets' => $targets === [] ? null : implode('; ', array_column($targets, 'label')),
            'headcount' => $social === null ? null : $social->headcount,
            'fte' => $social?->fte,
            'female_share_percent' => $social === null ? null : $share($social->female_count),
            'male_share_percent' => $social === null ? null : $share($social->male_count),
            'gender_pay_gap_unadjusted' => $social?->gender_pay_gap_unadjusted_percent,
            'gender_pay_gap_adjusted' => $social?->gender_pay_gap_adjusted_percent,
            'turnover_rate' => $social?->turnover_rate_percent,
            'training_hours_per_employee' => $social?->training_hours_per_employee,
            'ltifr' => $social?->ltifr,
            'severity_rate' => $social?->severity_rate,
            'recordable_injuries' => $social === null ? null : $social->recordable_injuries,
            'model_231_score' => $social?->model_231_compliance_score,
            'whistleblowing_status' => $social === null || $social->whistleblowing_audit_status === 'not_available' ? null : $social->whistleblowing_audit_status,
            'board_female_percent' => $social?->board_female_percent,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function socialOf(EsgSocialGovernanceSnapshot $snapshot): array
    {
        return [
            'snapshot_date' => $snapshot->snapshot_date->toDateString(),
            'headcount' => $snapshot->headcount,
            'fte' => $snapshot->fte,
            'female_count' => $snapshot->female_count,
            'male_count' => $snapshot->male_count,
            'other_gender_count' => $snapshot->other_gender_count,
            'is_manual_override' => $snapshot->is_manual_override,
        ];
    }

    /**
     * @return list<array{label: string, scope: string, baseline_year: int, target_year: int, reduction_percent: string}>
     */
    private function targets(EsgReportingPeriod $period): array
    {
        return EsgReductionTarget::query()
            ->where('tenant_id', $period->tenant_id)
            ->whereIn('status', ['active', 'achieved', 'missed'])
            ->orderBy('target_year')
            ->get()
            ->map(static fn (EsgReductionTarget $target): array => [
                'label' => "{$target->name}: -{$target->reduction_percent}% ({$target->scope}, {$target->baseline_year}-{$target->target_year})",
                'scope' => (string) $target->scope,
                'baseline_year' => (int) $target->baseline_year,
                'target_year' => (int) $target->target_year,
                'reduction_percent' => (string) $target->reduction_percent,
            ])
            ->all();
    }

    /**
     * The emission factors behind the footprint: the audit appendix of the report.
     *
     * @return list<array{factor_code: string, factor_version: int, factor_source: string, records: int}>
     */
    private function factorSources(EsgReportingPeriod $period): array
    {
        return EsgActivityRecord::query()
            ->where('tenant_id', $period->tenant_id)
            ->whereDate('activity_date', '>=', $period->starts_on->toDateString())
            ->whereDate('activity_date', '<=', $period->ends_on->toDateString())
            ->selectRaw('factor_code, factor_version, factor_source, count(*) as records')
            ->groupBy('factor_code', 'factor_version', 'factor_source')
            ->orderBy('factor_code')
            ->get()
            ->map(static fn (EsgActivityRecord $row): array => [
                'factor_code' => (string) $row->factor_code,
                'factor_version' => (int) $row->factor_version,
                'factor_source' => (string) $row->factor_source,
                'records' => (int) $row->getAttribute('records'),
            ])
            ->all();
    }

    /**
     * Metrics of a section with their values, for the renderers.
     *
     * @param  array<string, mixed>  $payload
     * @return list<array{code: string, title: string, rows: list<array{metric: string, value: string|int|null, unit: string}>}>
     */
    public static function sectionsOf(array $payload): array
    {
        $sections = [];

        foreach (DisclosureCatalog::sections((string) $payload['standard']) as $section) {
            $rows = [];
            foreach ($section['metrics'] as $metric) {
                $rows[] = ['metric' => $metric, 'value' => $payload['metrics'][$metric] ?? null, 'unit' => DisclosureCatalog::MetricUnits[$metric]];
            }
            $sections[] = ['code' => $section['code'], 'title' => $section['title'], 'rows' => $rows];
        }

        return $sections;
    }
}
