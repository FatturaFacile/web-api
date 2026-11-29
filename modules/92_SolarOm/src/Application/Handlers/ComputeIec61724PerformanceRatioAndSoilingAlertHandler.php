<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SolarOm\Application\Commands\ComputeIec61724PerformanceRatioAndSoilingAlertCommand;
use Modules\SolarOm\Application\Services\LiveLossService;
use Modules\SolarOm\Application\Services\SoilingStatusService;
use Modules\SolarOm\Domain\Services\Iec61724Calculator;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantTwin;

/**
 * Derives, for every daily record of a plant in the range: the budget and temperature corrected energy, the IEC 61724-1 and
 * temperature corrected performance ratios, the contractual availability (without DSO curtailment and force majeure), the lost
 * production and its opportunity cost; then the soiling curve since the last washing (proposing a washing campaign once the
 * accumulated loss pays for it), the SLA bonus / penalty of the range and the real-time string anomalies.
 */
final class ComputeIec61724PerformanceRatioAndSoilingAlertHandler
{
    public function __construct(
        private readonly Iec61724Calculator $calculator,
        private readonly SoilingStatusService $soilingStatus,
        private readonly LiveLossService $liveLoss,
    ) {}

    /**
     * @return array<string, mixed>
     *
     * @throws SolarOmException plant_not_found
     */
    public function handle(ComputeIec61724PerformanceRatioAndSoilingAlertCommand $command): array
    {
        $plant = PlantTwin::query()->find($command->plantId) ?? throw SolarOmException::because('plant_not_found', [], 404);
        $to = $command->to ?? CarbonImmutable::today();
        $from = $command->from ?? $to->subDays((int) config('solar_om.soiling_window_days'));

        return DB::transaction(function () use ($plant, $from, $to, $command): array {
            $period = $this->derive($plant, $from, $to);
            $soiling = $this->soilingAlert($plant, $to, $command->userId);

            return [
                'plant_id' => (string) $plant->id,
                'from' => $from->toDateString(),
                'to' => $to->toDateString(),
                'days' => $period['days'],
                'performance_ratio' => $period['pr'],
                'temperature_corrected_pr' => $period['pr_corr'],
                'availability' => $period['availability'],
                'sla' => $period['sla'],
                'lost_production_kwh' => $period['lost_kwh'],
                'lost_production_opportunity_cost' => $period['lost_cost'],
                'soiling' => $soiling,
                'live_loss' => $this->liveLoss->forPlant($plant),
            ];
        });
    }

    /**
     * @return array{days: int, pr: float|null, pr_corr: float|null, availability: float|null, sla: array{kind: string, points: float, amount: float}, lost_kwh: float, lost_cost: float}
     */
    private function derive(PlantTwin $plant, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $gamma = ModuleSerial::query()->where('plant_id', $plant->id)->avg('temperature_coeff_pmax');
        $gamma = $gamma === null ? (float) config('solar_om.default_gamma_pct_per_c') : (float) $gamma;
        $kwp = (float) $plant->nominal_power_kwp;
        $tariff = (float) $plant->energy_tariff;
        $rows = DailyMetric::query()->where('plant_id', $plant->id)->whereNull('inverter_id')
            ->whereDate('metric_date', '>=', $from->toDateString())->whereDate('metric_date', '<=', $to->toDateString())
            ->orderBy('metric_date')->get();

        $energy = 0.0;
        $reference = 0.0;
        $correctedReference = 0.0;
        $contractual = 0.0;
        $available = 0.0;
        $budget = 0.0;
        $lostKwh = 0.0;
        $lostCost = 0.0;

        foreach ($rows as $row) {
            $h = (float) $row->h_poa_kwh_m2;
            $factor = $this->calculator->temperatureFactor($row->module_temp_c, $gamma);
            $expected = $this->calculator->expectedEnergy($kwp, $h, (float) $plant->design_pr_percent);
            $corrected = $expected * $factor;
            $sunlight = (float) $row->total_sunlight_hours;
            $availability = $this->calculator->availability($sunlight, (float) $row->forced_outage_hours, (float) $row->dso_curtailment_hours, (float) $row->force_majeure_hours);
            $lost = $this->calculator->lostProduction($corrected, (float) $row->actual_ac_energy_kwh, $sunlight, (float) $row->dso_curtailment_hours, (float) $row->force_majeure_hours);

            $row->fill([
                'expected_energy_kwh' => round($expected, 3),
                'temperature_corrected_expected_energy_kwh' => round($corrected, 3),
                'performance_ratio_pr' => $this->round($this->calculator->performanceRatio((float) $row->actual_ac_energy_kwh, $kwp, $h), 3),
                'temperature_corrected_pr' => $this->round($this->calculator->correctedPerformanceRatio((float) $row->actual_ac_energy_kwh, $kwp, $h, $factor), 3),
                'available_hours' => $availability['available_hours'],
                'contractual_availability_percent' => $availability['availability_percent'],
                'lost_production_kwh' => round($lost, 3),
                'lost_production_opportunity_cost' => round($lost * $tariff, 2),
                'grid_injected_kwh' => $row->grid_injected_kwh ?? ($row->self_consumed_kwh !== null ? round(max(0.0, (float) $row->actual_ac_energy_kwh - $row->self_consumed_kwh), 3) : null),
            ])->save();

            $energy += (float) $row->actual_ac_energy_kwh;
            $reference += $this->calculator->referenceEnergy($kwp, $h);
            $correctedReference += $this->calculator->referenceEnergy($kwp, $h) * $factor;
            $contractual += $availability['contractual_hours'];
            $available += $availability['available_hours'];
            $budget += $corrected;
            $lostKwh += $lost;
            $lostCost += $lost * $tariff;
        }

        $achieved = $contractual > 0.0 ? round($available / $contractual * 100.0, 3) : null;

        return [
            'days' => $rows->count(),
            'pr' => $reference > 0.0 ? round($energy / $reference * 100.0, 3) : null,
            'pr_corr' => $correctedReference > 0.0 ? round($energy / $correctedReference * 100.0, 3) : null,
            'availability' => $achieved,
            'sla' => $this->calculator->settleSla($achieved, (float) $plant->guaranteed_availability_percent, $budget, $tariff, (float) $plant->sla_penalty_multiplier, (float) $plant->sla_bonus_multiplier, $plant->sla_bonus_threshold_percent),
            'lost_kwh' => round($lostKwh, 3),
            'lost_cost' => round($lostCost, 2),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function soilingAlert(PlantTwin $plant, CarbonImmutable $to, ?string $userId): array
    {
        $status = $this->soilingStatus->status($plant, $to);
        $analysis = $status['analysis'];
        $baseline = $analysis['baseline_pr'];

        foreach ($status['rows'] as $row) {
            $row->update(['soiling_loss_index_percent' => $baseline !== null && $baseline > 0.0 ? round(max(0.0, ($baseline - (float) $row->temperature_corrected_pr) / $baseline * 100.0), 3) : 0.0]);
        }

        $proposal = null;

        if ($analysis['break_even'] && ! Campaign::query()->where('plant_id', $plant->id)->where('campaign_type', 'panel_washing')->whereIn('status', ['proposed', 'scheduled'])->exists()) {
            $proposal = Campaign::query()->create([
                'plant_id' => $plant->id,
                'code' => 'WSH-'.$to->format('Ymd').'-'.Str::upper(Str::random(4)),
                'campaign_type' => 'panel_washing',
                'cleaning_method' => 'ro_water_rotating_brushes',
                'status' => 'proposed',
                'proposal_reason' => 'soiling_break_even',
                'cost' => $analysis['washing_cost'],
                'currency' => $plant->currency,
                'notes' => null,
                'created_by' => $userId,
            ]);
        }

        unset($analysis['curve']);

        return $analysis + ['proposed_campaign_id' => $proposal?->id];
    }

    private function round(?float $value, int $precision): ?float
    {
        return $value === null ? null : round($value, $precision);
    }
}
