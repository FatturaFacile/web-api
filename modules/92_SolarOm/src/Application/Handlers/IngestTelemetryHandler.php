<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\SolarOm\Application\Commands\ComputeIec61724PerformanceRatioAndSoilingAlertCommand;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantTwin;

/**
 * Stores the SCADA daily aggregates of a plant (one record per day, idempotent by date) and the latest string currents, then
 * recomputes the IEC 61724-1 figures of the days received.
 */
final class IngestTelemetryHandler
{
    private const array RawFields = [
        'h_poa_kwh_m2', 'g_poa_wm2', 'module_temp_c', 'ambient_temp_c', 'actual_ac_energy_kwh', 'self_consumed_kwh', 'grid_injected_kwh',
        'bess_charged_kwh', 'bess_discharged_kwh', 'bess_soh_percent', 'total_sunlight_hours', 'forced_outage_hours', 'dso_curtailment_hours', 'force_majeure_hours',
    ];

    public function __construct(private readonly ComputeIec61724PerformanceRatioAndSoilingAlertHandler $compute) {}

    /**
     * @param  list<array<string, mixed>>  $days
     * @param  list<array{code: string, current_a: float|int|string|null}>  $strings
     * @return array<string, mixed>
     *
     * @throws SolarOmException plant_not_found
     */
    public function handle(string $plantId, array $days, array $strings, ?string $userId): array
    {
        $plant = PlantTwin::query()->find($plantId) ?? throw SolarOmException::because('plant_not_found', [], 404);

        return DB::transaction(function () use ($plant, $days, $strings, $userId): array {
            $dates = [];

            foreach ($days as $day) {
                $date = CarbonImmutable::parse((string) $day['metric_date']);
                $values = array_intersect_key($day, array_flip(self::RawFields));
                $row = DailyMetric::query()->where('plant_id', $plant->id)->whereNull('inverter_id')->whereDate('metric_date', $date->toDateString())->first()
                    ?? new DailyMetric(['plant_id' => $plant->id, 'metric_date' => $date->toDateString(), 'created_by' => $userId]);
                $row->fill($values + ['source' => (string) ($day['source'] ?? 'scada'), 'updated_by' => $userId])->save();
                $dates[] = $date;
            }

            foreach ($strings as $reading) {
                PlantElement::query()->where('plant_id', $plant->id)->where('element_kind', 'string')->where('code', $reading['code'])
                    ->update(['last_current_a' => $reading['current_a'], 'last_reading_at' => now()]);
            }

            $from = $dates === [] ? null : min($dates);
            $to = $dates === [] ? null : max($dates);

            return $this->compute->handle(new ComputeIec61724PerformanceRatioAndSoilingAlertCommand((string) $plant->id, $from, $to, $userId)) + ['ingested_days' => count($days), 'updated_strings' => count($strings)];
        });
    }
}
