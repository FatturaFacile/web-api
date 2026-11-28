<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Services;

use Modules\SolarOm\Domain\Services\StringAnomalyDetector;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantTwin;

/**
 * Real-time lost production of a plant: the strings that run below their MPPT siblings and the strings behind a faulty
 * inverter, in kW and in money per hour, so that the O&M crews can be dispatched where the loss is highest.
 */
final class LiveLossService
{
    public function __construct(private readonly StringAnomalyDetector $detector) {}

    /**
     * @return array{anomalies: list<array{string_id: string, code: string, reason: string, deviation_percent: float, lost_kw: float, inverter_code: string|null}>, lost_kw: float, loss_per_hour: float, currency: string}
     */
    public function forPlant(PlantTwin $plant, ?float $irradianceKwM2 = null): array
    {
        $elements = PlantElement::query()->where('plant_id', $plant->id)->get();
        $byId = $elements->keyBy('id');
        $inverterStatus = [];

        foreach ($elements->where('element_kind', 'inverter') as $inverter) {
            $inverterStatus[(string) $inverter->id] = (string) $inverter->status;
        }

        $strings = [];

        foreach ($elements->where('element_kind', 'string') as $string) {
            $mppt = $string->parent_id !== null ? $byId->get($string->parent_id) : null;
            $inverterId = $mppt?->element_kind === 'mppt' ? $mppt->parent_id : ($mppt?->element_kind === 'inverter' ? $mppt->id : null);
            $strings[] = [
                'id' => (string) $string->id,
                'code' => (string) $string->code,
                'mppt_id' => $mppt?->element_kind === 'mppt' ? (string) $mppt->id : null,
                'inverter_id' => $inverterId === null ? null : (string) $inverterId,
                'current' => $string->last_current_a,
                'kwp' => (float) ($string->string_kwp ?? 0.0),
            ];
        }

        $irradiance = $irradianceKwM2 ?? $this->latestIrradiance($plant);
        $anomalies = $this->detector->detect($strings, $inverterStatus, (float) config('solar_om.string_deviation_threshold_pct'), $irradiance);
        $inverterOf = [];

        foreach ($strings as $string) {
            $inverterOf[$string['id']] = $string['inverter_id'] !== null ? ($byId->get($string['inverter_id'])?->code) : null;
        }

        $lostKw = array_sum(array_column($anomalies, 'lost_kw'));

        return [
            'anomalies' => array_map(static fn (array $row): array => $row + ['inverter_code' => $inverterOf[$row['string_id']] ?? null], $anomalies),
            'lost_kw' => round($lostKw, 3),
            'loss_per_hour' => round($lostKw * (float) $plant->energy_tariff, 2),
            'currency' => (string) $plant->currency,
        ];
    }

    private function latestIrradiance(PlantTwin $plant): float
    {
        $peak = DailyMetric::query()->where('plant_id', $plant->id)->whereNull('inverter_id')->whereNotNull('g_poa_wm2')->orderByDesc('metric_date')->value('g_poa_wm2');

        return $peak === null ? 1.0 : max(0.0, (float) $peak / 1000.0);
    }
}
