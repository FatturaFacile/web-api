<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services;

use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Models\EsgReportingPeriod;
use Modules\Sustainability\Support\Decimal;
use Modules\Sustainability\Support\GhgCategory;

/**
 * The carbon footprint read model of the ESG cockpit: totals in kgCO2e and tCO2e, the Scope 1/2/3 split, Scope 2 dual
 * reporting (location-based against market-based), the GHG category table, the intensity KPIs (per revenue and per FTE),
 * the verification coverage and the trend over the reporting periods. Sums are exact decimal strings.
 */
final readonly class CarbonFootprintService
{
    private const int TrendPeriods = 8;

    public function __construct(private InventoryService $inventory, private GhgCalculationService $ghg) {}

    /**
     * @return array<string, mixed>
     */
    public function report(EsgReportingPeriod $period): array
    {
        $base = $this->inventory->report($period);
        $rows = $this->recordsOf($period);

        $location = '0';
        $market = '0';
        $categories = [];
        $verified = 0;

        foreach ($rows as $row) {
            $kg = (string) $row->co2e_kg;
            $key = (string) $row->category;
            $bucket = $categories[$key] ?? ['scope' => (int) $row->scope, 'kg' => '0', 'records' => 0, 'verified' => 0];
            $bucket['kg'] = Decimal::add($bucket['kg'], $kg);
            $bucket['records']++;

            if ($row->is_verified) {
                $bucket['verified']++;
                $verified++;
            }

            $categories[$key] = $bucket;

            if ((int) $row->scope === 2) {
                $location = Decimal::add($location, $kg);
                $market = Decimal::add($market, (string) ($row->market_based_co2e_kg ?? $kg));
            }
        }

        $total = Decimal::of($base['totals']['total_kg']);
        $records = count($rows);

        return [
            'period' => [
                ...$base['period'],
                'year' => $period->year,
                'standard' => $period->standard,
                'legal_entity_id' => $period->legal_entity_id,
                'currency' => $period->currency,
            ],
            'totals' => [
                ...$base['totals'],
                'scope_1_tco2e' => $this->tonnes($base['totals']['scope_1_kg']),
                'scope_2_location_kg' => Decimal::round($location, 4),
                'scope_2_market_kg' => Decimal::round($market, 4),
                'scope_2_location_tco2e' => $this->tonnes($location),
                'scope_2_market_tco2e' => $this->tonnes($market),
                'scope_3_tco2e' => $this->tonnes($base['totals']['scope_3_kg']),
            ],
            'scopes' => array_map(static fn (array $scope): array => [...$scope, 'code' => GhgCategory::scopeCodeOf((int) $scope['scope'])], $base['scopes']),
            'scope2' => [
                'location_based_kg' => Decimal::round($location, 4),
                'market_based_kg' => Decimal::round($market, 4),
                'delta_kg' => Decimal::round(Decimal::sub($market, $location), 4),
                'delta_percent' => Decimal::isPositive($location) ? Decimal::round(Decimal::div(Decimal::mul(Decimal::sub($market, $location), '100'), $location), 2) : null,
            ],
            'categories' => $this->categoryRows($categories, $total),
            'intensity' => $this->intensity($period, $total),
            'verification' => [
                'records' => $records,
                'verified_records' => $verified,
                'verified_share_percent' => $records > 0 ? Decimal::round(Decimal::div(Decimal::mul((string) $verified, '100'), (string) $records), 2) : '0.00',
            ],
            'data_quality' => $base['data_quality'],
            'previous' => $base['previous'],
            'trend' => $this->trend($period),
        ];
    }

    /**
     * @return list<EsgActivityRecord>
     */
    private function recordsOf(EsgReportingPeriod $period): array
    {
        return EsgActivityRecord::query()
            ->where('tenant_id', $period->tenant_id)
            ->whereDate('activity_date', '>=', $period->starts_on->toDateString())
            ->whereDate('activity_date', '<=', $period->ends_on->toDateString())
            ->select(['scope', 'category', 'co2e_kg', 'market_based_co2e_kg', 'is_verified'])
            ->get()
            ->all();
    }

    /**
     * @param  array<string, array{scope: int, kg: string, records: int, verified: int}>  $categories
     * @return list<array<string, mixed>>
     */
    private function categoryRows(array $categories, string $total): array
    {
        $rows = [];

        foreach ($categories as $category => $bucket) {
            $rows[] = [
                'category' => $category,
                'ghg_category' => GhgCategory::codeOf($category),
                'scope' => $bucket['scope'],
                'scope_code' => GhgCategory::scopeCodeOf($bucket['scope']),
                'co2e_kg' => Decimal::round($bucket['kg'], 4),
                'tco2e' => $this->tonnes($bucket['kg']),
                'share_percent' => Decimal::isPositive($total) ? Decimal::round(Decimal::div(Decimal::mul($bucket['kg'], '100'), $total), 2) : '0.00',
                'records' => $bucket['records'],
                'verified_records' => $bucket['verified'],
            ];
        }

        usort($rows, static fn (array $left, array $right): int => Decimal::compare($right['co2e_kg'], $left['co2e_kg']));

        return $rows;
    }

    /**
     * Intensity per unit of revenue and per million of revenue (in the currency of the period) and per FTE.
     *
     * @return array<string, mixed>
     */
    private function intensity(EsgReportingPeriod $period, string $totalKg): array
    {
        return [
            'currency' => $period->currency,
            ...$this->ghg->intensity($totalKg, $period->revenue, $period->employees_fte),
            'total_tco2e' => $this->tonnes($totalKg),
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function trend(EsgReportingPeriod $period): array
    {
        $periods = EsgReportingPeriod::query()
            ->where('tenant_id', $period->tenant_id)
            ->orderByDesc('starts_on')
            ->limit(self::TrendPeriods)
            ->get()
            ->reverse();

        $series = [];

        foreach ($periods as $item) {
            $totals = $this->inventory->totalsFor($item);
            $series[] = [
                'period_id' => $item->id,
                'name' => $item->name,
                'year' => $item->year ?? (int) $item->starts_on->format('Y'),
                'scope_1_kg' => $totals['scope_1_kg'],
                'scope_2_kg' => $totals['scope_2_kg'],
                'scope_3_kg' => $totals['scope_3_kg'],
                'total_kg' => $totals['total_kg'],
                'total_tco2e' => $totals['total_tco2e'],
            ];
        }

        return $series;
    }

    private function tonnes(string $kg): string
    {
        return Decimal::round(Decimal::div($kg, '1000'), 3);
    }
}
