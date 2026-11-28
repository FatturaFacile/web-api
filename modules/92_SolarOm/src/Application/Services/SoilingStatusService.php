<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Collection;
use Modules\SolarOm\Domain\Services\SoilingAnalyzer;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\PlantTwin;

/**
 * The soiling curve of a plant since its last washing and the economic break-even against the cost of a washing. Read-only.
 */
final class SoilingStatusService
{
    public function __construct(private readonly SoilingAnalyzer $analyzer) {}

    /**
     * @return array{rows: Collection<int, DailyMetric>, analysis: array<string, mixed>, since: string, last_washing: string|null}
     */
    public function status(PlantTwin $plant, CarbonImmutable $to): array
    {
        $lastWash = Campaign::query()->where('plant_id', $plant->id)->where('campaign_type', 'panel_washing')->whereIn('status', ['executed', 'certified'])->max('executed_on');
        $windowStart = $to->subDays((int) config('solar_om.soiling_window_days'));
        $washed = $lastWash === null ? null : CarbonImmutable::parse((string) $lastWash);
        $since = $washed !== null && $washed->greaterThan($windowStart) ? $washed->addDay() : $windowStart;
        $rows = DailyMetric::query()->where('plant_id', $plant->id)->whereNull('inverter_id')->whereNotNull('temperature_corrected_pr')
            ->where('h_poa_kwh_m2', '>=', (float) config('solar_om.min_comparable_irradiation'))
            ->whereDate('metric_date', '>=', $since->toDateString())->whereDate('metric_date', '<=', $to->toDateString())
            ->orderBy('metric_date')->get();

        $series = $rows->map(static fn (DailyMetric $row): array => ['date' => $row->metric_date->toDateString(), 'pr_corr' => (float) $row->temperature_corrected_pr, 'h_poa' => (float) $row->h_poa_kwh_m2])->values()->all();
        $analysis = $this->analyzer->analyse($series, (float) $plant->nominal_power_kwp, (float) $plant->energy_tariff, (float) $plant->washing_cost_per_kwp * (float) $plant->nominal_power_kwp);

        return [
            'rows' => $rows,
            'analysis' => $analysis + ['currency' => (string) $plant->currency, 'curve' => $series],
            'since' => $since->toDateString(),
            'last_washing' => $washed?->toDateString(),
        ];
    }
}
