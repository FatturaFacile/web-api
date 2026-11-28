<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Services;

use Carbon\CarbonImmutable;
use Modules\SolarOm\Domain\Services\Iec61724Calculator;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\PlantTwin;

/**
 * The contractual availability of a period and the resulting SLA liquidated damages or performance bonus. Reads the stored
 * daily records, so it can be used to simulate a period before it is invoiced.
 */
final class SlaSettlementService
{
    public function __construct(private readonly Iec61724Calculator $calculator) {}

    /**
     * @return array{from: string, to: string, days: int, contractual_hours: float, available_hours: float, dso_curtailment_hours: float, force_majeure_hours: float, availability_percent: float|null, guaranteed_percent: float, kind: string, points: float, amount: float, currency: string, budget_energy_kwh: float}
     */
    public function forPeriod(PlantTwin $plant, CarbonImmutable $from, CarbonImmutable $to): array
    {
        $rows = DailyMetric::query()->where('plant_id', $plant->id)->whereNull('inverter_id')
            ->whereDate('metric_date', '>=', $from->toDateString())->whereDate('metric_date', '<=', $to->toDateString())->get();

        $contractual = 0.0;
        $available = 0.0;
        $dso = 0.0;
        $majeure = 0.0;
        $budget = 0.0;

        foreach ($rows as $row) {
            $figures = $this->calculator->availability((float) $row->total_sunlight_hours, (float) $row->forced_outage_hours, (float) $row->dso_curtailment_hours, (float) $row->force_majeure_hours);
            $contractual += $figures['contractual_hours'];
            $available += $figures['available_hours'];
            $dso += (float) $row->dso_curtailment_hours;
            $majeure += (float) $row->force_majeure_hours;
            $budget += (float) ($row->temperature_corrected_expected_energy_kwh ?? $row->expected_energy_kwh ?? 0.0);
        }

        $achieved = $contractual > 0.0 ? round($available / $contractual * 100.0, 3) : null;
        $settlement = $this->calculator->settleSla($achieved, (float) $plant->guaranteed_availability_percent, $budget, (float) $plant->energy_tariff, (float) $plant->sla_penalty_multiplier, (float) $plant->sla_bonus_multiplier, $plant->sla_bonus_threshold_percent);

        return [
            'from' => $from->toDateString(),
            'to' => $to->toDateString(),
            'days' => $rows->count(),
            'contractual_hours' => round($contractual, 2),
            'available_hours' => round($available, 2),
            'dso_curtailment_hours' => round($dso, 2),
            'force_majeure_hours' => round($majeure, 2),
            'availability_percent' => $achieved,
            'guaranteed_percent' => (float) $plant->guaranteed_availability_percent,
            'kind' => $settlement['kind'],
            'points' => $settlement['points'],
            'amount' => $settlement['amount'],
            'currency' => (string) $plant->currency,
            'budget_energy_kwh' => round($budget, 3),
        ];
    }
}
