<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Queries;

use Carbon\CarbonImmutable;
use Modules\SolarOm\Application\Handlers\ComplianceHandler;
use Modules\SolarOm\Domain\Services\ComplianceCalendar;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\ComplianceSchedule;
use Modules\SolarOm\Models\DailyMetric;
use Modules\SolarOm\Models\Defect;
use Modules\SolarOm\Models\PlantElement;
use Modules\SolarOm\Models\PlantTwin;

/**
 * The portfolio control room: managed power, the weighted performance ratio, the SLA availability (plants under the guarantee),
 * the lost production, the alerts and the next regulatory deadlines.
 */
final class PortfolioQueries
{
    public function __construct(
        private readonly ComplianceHandler $compliance,
        private readonly ComplianceCalendar $calendar,
    ) {}

    /**
     * @param  array{country?: string|null, plant_type?: string|null, sla_status?: string|null, soiling_alert?: bool|null}  $filters
     * @return array<string, mixed>
     */
    public function overview(array $filters = [], int $days = 30): array
    {
        $today = CarbonImmutable::today();
        $from = $today->subDays($days - 1);
        $this->compliance->refresh(null, $today);

        $plants = PlantTwin::query()->where('is_active', true)->orderBy('code')->get();
        $sums = DailyMetric::query()
            ->whereNull('inverter_id')
            ->where('metric_date', '>=', $from->toDateString())->where('metric_date', '<=', $today->toDateString())
            ->groupBy('plant_id')
            ->selectRaw('plant_id, SUM(actual_ac_energy_kwh) as energy, SUM(h_poa_kwh_m2) as h_poa, SUM(total_sunlight_hours) as sun, SUM(dso_curtailment_hours) as dso, SUM(force_majeure_hours) as fm, SUM(forced_outage_hours) as outage, SUM(lost_production_kwh) as lost_kwh, SUM(lost_production_opportunity_cost) as lost_cost')
            ->toBase()->get()->keyBy('plant_id');
        $soilingAlerts = Campaign::query()->where('campaign_type', 'panel_washing')->where('status', 'proposed')->where('proposal_reason', 'soiling_break_even')->pluck('plant_id')->all();

        $rows = [];
        $totals = ['kwp' => 0.0, 'bess_kwh' => 0.0, 'energy' => 0.0, 'reference' => 0.0, 'contractual' => 0.0, 'available' => 0.0, 'lost_kwh' => 0.0];
        $lostCost = [];

        foreach ($plants as $plant) {
            $sum = $sums->get($plant->id);
            $kwp = (float) $plant->nominal_power_kwp;
            $reference = $sum === null ? 0.0 : $kwp * (float) $sum->h_poa;
            $contractual = $sum === null ? 0.0 : max(0.0, (float) $sum->sun - (float) $sum->dso - (float) $sum->fm);
            $available = max(0.0, $contractual - ($sum === null ? 0.0 : (float) $sum->outage));
            $availability = $contractual > 0.0 ? round($available / $contractual * 100.0, 3) : null;
            $guaranteed = (float) $plant->guaranteed_availability_percent;
            $slaStatus = $availability === null ? 'no_data' : ($availability < $guaranteed ? 'below' : 'ok');
            $soilingAlert = in_array((string) $plant->id, $soilingAlerts, true);

            $row = [
                'id' => (string) $plant->id,
                'code' => $plant->code,
                'name' => $plant->name,
                'country' => $plant->country,
                'plant_type' => $plant->plant_type,
                'nominal_power_kwp' => $kwp,
                'bess_capacity_kwh' => (float) $plant->bess_capacity_kwh,
                'performance_ratio' => $reference > 0.0 ? round((float) $sum->energy / $reference * 100.0, 2) : null,
                'availability_percent' => $availability,
                'guaranteed_availability_percent' => $guaranteed,
                'sla_status' => $slaStatus,
                'lost_production_kwh' => $sum === null ? 0.0 : round((float) $sum->lost_kwh, 1),
                'lost_production_cost' => $sum === null ? 0.0 : round((float) $sum->lost_cost, 2),
                'currency' => $plant->currency,
                'soiling_alert' => $soilingAlert,
            ];

            $totals['kwp'] += $kwp;
            $totals['bess_kwh'] += (float) $plant->bess_capacity_kwh;
            $totals['energy'] += $sum === null ? 0.0 : (float) $sum->energy;
            $totals['reference'] += $reference;
            $totals['contractual'] += $contractual;
            $totals['available'] += $available;
            $totals['lost_kwh'] += $row['lost_production_kwh'];
            $lostCost[$plant->currency] = ($lostCost[$plant->currency] ?? 0.0) + $row['lost_production_cost'];

            if ($this->passes($row, $filters)) {
                $rows[] = $row;
            }
        }

        $deadlines = ComplianceSchedule::query()->whereNull('completed_on')->whereIn('status', ['overdue', 'expiring_soon'])->orderBy('due_date')->limit(8)->get()
            ->map(fn (ComplianceSchedule $schedule): array => [
                'id' => (string) $schedule->id,
                'plant_id' => (string) $schedule->plant_id,
                'plant_code' => $plants->firstWhere('id', $schedule->plant_id)?->code,
                'compliance_type' => $schedule->compliance_type,
                'due_date' => $schedule->due_date->toDateString(),
                'status' => $schedule->status,
                'days_left' => $this->calendar->daysLeft(CarbonImmutable::parse($schedule->due_date), $today),
            ])->all();

        return [
            'window_days' => $days,
            'kpis' => [
                'managed_mwp' => round($totals['kwp'] / 1000.0, 3),
                'bess_mwh' => round($totals['bess_kwh'] / 1000.0, 3),
                'plants' => $plants->count(),
                'weighted_pr' => $totals['reference'] > 0.0 ? round($totals['energy'] / $totals['reference'] * 100.0, 2) : null,
                'availability_percent' => $totals['contractual'] > 0.0 ? round($totals['available'] / $totals['contractual'] * 100.0, 3) : null,
                'plants_below_sla' => collect($rows)->where('sla_status', 'below')->count(),
                'lost_production_kwh' => round($totals['lost_kwh'], 1),
                'lost_production_cost' => array_map(static fn (float $value): float => round($value, 2), $lostCost),
                'active_alerts' => PlantElement::query()->where('status', 'fault')->count() + Defect::query()->where('severity', 'iec_class_3')->whereHas('workOrder', static fn ($query) => $query->whereIn('status', ['open', 'in_progress']))->count(),
                'critical_deadlines' => ComplianceSchedule::query()->whereNull('completed_on')->whereIn('status', ['overdue', 'expiring_soon'])->count(),
                'soiling_alerts' => count($soilingAlerts),
            ],
            'plants' => $rows,
            'deadlines' => $deadlines,
        ];
    }

    /**
     * @param  array<string, mixed>  $row
     * @param  array{country?: string|null, plant_type?: string|null, sla_status?: string|null, soiling_alert?: bool|null}  $filters
     */
    private function passes(array $row, array $filters): bool
    {
        return (empty($filters['country']) || $row['country'] === $filters['country'])
            && (empty($filters['plant_type']) || $row['plant_type'] === $filters['plant_type'])
            && (empty($filters['sla_status']) || $row['sla_status'] === $filters['sla_status'])
            && (! ($filters['soiling_alert'] ?? false) || $row['soiling_alert'] === true);
    }
}
